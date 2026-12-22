using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Orders;
using InventoryDispatch.API.Models.Inventory;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Services.Orders
{
    public class OrderDispatchService : IOrderDispatchService
    {
        private readonly ApplicationDbContext _context;

        public OrderDispatchService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DispatchOrderAsync(int orderId)
        {
            // =====================================================
            // GET ORDER WITH ITEMS
            // =====================================================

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

            // =====================================================
            // ORDER STATUS CHECK
            // PROCESSING → DISPATCHED
            // =====================================================

            if (order.Status != "PROCESSING")
            {
                throw new InvalidOperationException(
                    $"Order cannot be dispatched because its current status is '{order.Status}'. Order must be PROCESSING.");
            }

            // =====================================================
            // ORDER ITEMS CHECK
            // =====================================================

            if (order.OrderItems == null ||
                order.OrderItems.Count == 0)
            {
                throw new InvalidOperationException(
                    "Order must contain at least one item.");
            }

            // =====================================================
            // START DATABASE TRANSACTION
            // =====================================================

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var orderItem in order.OrderItems)
                {
                    // =================================================
                    // VALIDATE QUANTITY
                    // =================================================

                    if (orderItem.Quantity <= 0)
                    {
                        throw new InvalidOperationException(
                            $"Invalid quantity for OrderItem {orderItem.Id}.");
                    }

                    // =================================================
                    // GET ORDER ITEM RESERVATION
                    // =================================================

                    var orderItemReservation =
                        await _context.OrderItemReservations
                            .FirstOrDefaultAsync(x =>
                                x.OrderItemId == orderItem.Id &&
                                x.Status);

                    if (orderItemReservation == null)
                    {
                        throw new InvalidOperationException(
                            $"Active reservation does not exist for OrderItem {orderItem.Id}.");
                    }

                    // =================================================
                    // GET PHYSICAL INVENTORY
                    // =================================================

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

                    // =================================================
                    // CHECK PHYSICAL STOCK
                    // =================================================

                    if (inventory.CurrentStock <
                        orderItem.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient physical stock for SKU {orderItem.SkuId}. Current stock: {inventory.CurrentStock}, required quantity: {orderItem.Quantity}.");
                    }

                    // =================================================
                    // GET CHANNEL RESERVATION
                    // =================================================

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

                    // =================================================
                    // CHECK CHANNEL RESERVED QUANTITY
                    // =================================================

                    if (channelReservation.ReservedQuantity <
                        orderItem.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Channel reserved quantity is insufficient for SKU {orderItem.SkuId}. Reserved quantity: {channelReservation.ReservedQuantity}, required quantity: {orderItem.Quantity}.");
                    }

                    // =================================================
                    // REDUCE PHYSICAL INVENTORY
                    // =====================================================

                    inventory.CurrentStock -=
                        orderItem.Quantity;

                    // =================================================
                    // REDUCE CHANNEL RESERVATION
                    // =================================================

                    channelReservation.ReservedQuantity -=
                        orderItem.Quantity;

                    channelReservation.UpdatedAt =
                        DateTime.UtcNow;

                    // =================================================
                    // RELEASE ORDER ITEM RESERVATION
                    // =================================================

                    orderItemReservation.Status = false;

                    orderItemReservation.UpdatedAt =
                        DateTime.UtcNow;

                    // =================================================
                    // CREATE STOCK MOVEMENT
                    // =================================================

                    var now = DateTime.UtcNow;

                    var stockMovement =
                        new StockMovement
                        {
                            SkuId = orderItem.SkuId,
                            MovementType = "STOCK_OUT",
                            Quantity = orderItem.Quantity,
                            Source = "ORDER_DISPATCH",
                            Reason = "Order dispatched.",
                            ReferenceNo = order.OrderNumber,
                            Remarks =
                                $"Stock dispatched for Order {order.OrderNumber}.",
                            CreatedAt = now,
                            UpdatedAt = now,
                            Status = true,
                            WarehouseId = order.WarehouseId,
                            ChannelId = order.ChannelId
                        };

                    _context.StockMovements.Add(
                        stockMovement);
                }

                // =====================================================
                // UPDATE ORDER STATUS
                // PROCESSING → DISPATCHED
                // =====================================================

                order.Status = "DISPATCHED";
                order.UpdatedAt = DateTime.UtcNow;

                // =====================================================
                // SAVE ALL CHANGES
                // =====================================================

                await _context.SaveChangesAsync();

                // =====================================================
                // COMMIT TRANSACTION
                // =====================================================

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