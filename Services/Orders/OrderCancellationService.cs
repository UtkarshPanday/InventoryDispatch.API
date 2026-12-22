using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Orders;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Services.Orders
{
    public class OrderCancellationService
        : IOrderCancellationService
    {
        private readonly ApplicationDbContext _context;

        public OrderCancellationService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CancelOrderAsync(int orderId)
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
            // CHECK ORDER STATUS
            // =====================================================

            if (order.Status == "CANCELLED")
            {
                throw new InvalidOperationException(
                    "Order is already cancelled.");
            }

            if (order.Status == "DISPATCHED")
            {
                throw new InvalidOperationException(
                    "Dispatched order cannot be cancelled.");
            }

            if (order.Status == "COMPLETED")
            {
                throw new InvalidOperationException(
                    "Completed order cannot be cancelled.");
            }

            // =====================================================
            // ORDER MUST HAVE ITEMS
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
                    // FIND ACTIVE ORDER ITEM RESERVATION
                    // =================================================

                    var orderItemReservation =
                        await _context.OrderItemReservations
                            .FirstOrDefaultAsync(x =>
                                x.OrderItemId == orderItem.Id &&
                                x.Status);

                    // =================================================
                    // IF RESERVATION EXISTS, RELEASE IT
                    // =================================================

                    if (orderItemReservation != null)
                    {
                        // =============================================
                        // GET CHANNEL RESERVATION
                        // =============================================

                        var channelReservation =
                            await _context
                                .PackagingChannelReservations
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

                        // =============================================
                        // CHECK RESERVED QUANTITY
                        // =============================================

                        if (channelReservation.ReservedQuantity <
                            orderItemReservation.ReservedQuantity)
                        {
                            throw new InvalidOperationException(
                                $"Channel reserved quantity is insufficient to release reservation for SKU {orderItem.SkuId}.");
                        }

                        // =============================================
                        // RELEASE CHANNEL RESERVATION
                        // =============================================

                        channelReservation.ReservedQuantity -=
                            orderItemReservation.ReservedQuantity;

                        channelReservation.UpdatedAt =
                            DateTime.UtcNow;

                        // =============================================
                        // DEACTIVATE ORDER ITEM RESERVATION
                        // =============================================

                        orderItemReservation.Status = false;

                        orderItemReservation.UpdatedAt =
                            DateTime.UtcNow;
                    }
                }

                // =====================================================
                // UPDATE ORDER STATUS
                // =====================================================

                order.Status = "CANCELLED";
                order.UpdatedAt = DateTime.UtcNow;

                // =====================================================
                // SAVE CHANGES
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