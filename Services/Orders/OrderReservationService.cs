using InventoryDispatch.API.Data;
using InventoryDispatch.API.Models.Inventory;
using InventoryDispatch.API.Models.Orders;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Services.Orders
{
    public class OrderReservationService
    {
        private readonly ApplicationDbContext _context;

        public OrderReservationService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ReserveOrderAsync(int orderId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders
                    .Include(x => x.OrderItems)
                    .FirstOrDefaultAsync(x =>
                        x.Id == orderId &&
                        x.Status != "DELETED");

                if (order == null)
                {
                    throw new InvalidOperationException(
                        "Order does not exist or is deleted.");
                }

                if (order.Status == "RESERVED")
                {
                    throw new InvalidOperationException(
                        "Order is already reserved.");
                }

                if (order.OrderItems == null ||
                    order.OrderItems.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Order must contain at least one item.");
                }

                foreach (var orderItem in order.OrderItems)
                {
                    if (orderItem.Quantity <= 0)
                    {
                        throw new InvalidOperationException(
                            "Order item quantity must be greater than zero.");
                    }

                    // =====================================================
                    // CHECK EXISTING ORDER ITEM RESERVATION (IDEMPOTENCY / RECONCILIATION)
                    // =====================================================

                    var existingOrderItemReservation =
                        await _context.OrderItemReservations
                            .FirstOrDefaultAsync(x =>
                                x.OrderItemId == orderItem.Id &&
                                x.Status);

                    if (existingOrderItemReservation != null)
                    {
                        // Inspect whether existing reservation is valid and corresponds to current order item details
                        if (existingOrderItemReservation.ReservedQuantity != orderItem.Quantity ||
                            existingOrderItemReservation.ChannelId != order.ChannelId ||
                            existingOrderItemReservation.WarehouseId != order.WarehouseId ||
                            existingOrderItemReservation.SkuId != orderItem.SkuId)
                        {
                            throw new InvalidOperationException(
                                $"Existing reservation for OrderItem {orderItem.Id} is inconsistent with order item quantity, channel, warehouse, or SKU.");
                        }

                        // Valid existing reservation already fully represents this order item reservation.
                        // Do NOT create duplicate reservation, do NOT increment channel reservation again.
                        continue;
                    }

                    // =====================================================
                    // GET PHYSICAL INVENTORY
                    // =====================================================

                    var inventory =
                        await _context.Inventories
                            .FirstOrDefaultAsync(x =>
                                x.SkuId == orderItem.SkuId &&
                                x.WarehouseId == order.WarehouseId &&
                                x.Status);

                    if (inventory == null)
                    {
                        throw new InvalidOperationException(
                            $"Inventory record does not exist for SKU {orderItem.SkuId} in Warehouse {order.WarehouseId}.");
                    }

                    // =====================================================
                    // CALCULATE EXISTING ORDER RESERVATIONS
                    // =====================================================

                    var totalAlreadyReserved =
                        await _context.OrderItemReservations
                            .Where(x =>
                                x.SkuId == orderItem.SkuId &&
                                x.WarehouseId == order.WarehouseId &&
                                x.Status)
                            .SumAsync(x => x.ReservedQuantity);

                    // =====================================================
                    // CALCULATE AVAILABLE STOCK
                    // =====================================================

                    var availableStock =
                        inventory.CurrentStock -
                        totalAlreadyReserved;

                    if (availableStock < 0)
                    {
                        availableStock = 0;
                    }

                    // =====================================================
                    // CHECK REQUESTED QUANTITY
                    // =====================================================

                    if (orderItem.Quantity > availableStock)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient available stock for SKU {orderItem.SkuId}. Available stock: {availableStock}, requested quantity: {orderItem.Quantity}.");
                    }

                    // =====================================================
                    // CHECK CHANNEL RESERVATION RECORD
                    // =====================================================

                    var channelReservation =
                        await _context.PackagingChannelReservations
                            .FirstOrDefaultAsync(x =>
                                x.SkuId == orderItem.SkuId &&
                                x.WarehouseId == order.WarehouseId &&
                                x.ChannelId == order.ChannelId &&
                                x.Status);

                    if (channelReservation == null)
                    {
                        throw new InvalidOperationException(
                            $"Channel reservation record does not exist for SKU {orderItem.SkuId}, Warehouse {order.WarehouseId}, Channel {order.ChannelId}.");
                    }

                    // =====================================================
                    // CREATE ORDER ITEM RESERVATION
                    // =====================================================

                    var now = DateTime.UtcNow;

                    var orderItemReservation =
                        new OrderItemReservation
                        {
                            OrderItemId = orderItem.Id,
                            SkuId = orderItem.SkuId,
                            WarehouseId = order.WarehouseId,
                            ChannelId = order.ChannelId,
                            ReservedQuantity = orderItem.Quantity,
                            Status = true,
                            CreatedAt = now,
                            UpdatedAt = now
                        };

                    _context.OrderItemReservations.Add(
                        orderItemReservation);

                    // =====================================================
                    // UPDATE CHANNEL RESERVATION
                    // =====================================================

                    channelReservation.ReservedQuantity +=
                        orderItem.Quantity;

                    channelReservation.UpdatedAt = now;
                }

                // =========================================================
                // UPDATE ORDER STATUS
                // =========================================================

                order.Status = "RESERVED";
                order.UpdatedAt = DateTime.UtcNow;

                // =========================================================
                // SAVE ALL CHANGES ATOMICALLY
                // =========================================================

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
