using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Orders;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Services.Orders
{
    public class OrderCompletionService
        : IOrderCompletionService
    {
        private readonly ApplicationDbContext _context;

        public OrderCompletionService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CompleteOrderAsync(int orderId)
        {
            // =====================================================
            // GET ORDER
            // =====================================================

            var order = await _context.Orders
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
            // DISPATCHED → COMPLETED
            // =====================================================

            if (order.Status == "COMPLETED")
            {
                throw new InvalidOperationException(
                    "Order is already completed.");
            }

            if (order.Status != "DISPATCHED")
            {
                throw new InvalidOperationException(
                    $"Order cannot be completed because its current status is '{order.Status}'. Order must be DISPATCHED.");
            }

            // =====================================================
            // UPDATE ORDER STATUS
            // =====================================================

            order.Status = "COMPLETED";
            order.UpdatedAt = DateTime.UtcNow;

            // =====================================================
            // SAVE CHANGES
            // =====================================================

            await _context.SaveChangesAsync();
        }
    }
}