using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Orders;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Services.Orders
{
    public class OrderProcessingService
        : IOrderProcessingService
    {
        private readonly ApplicationDbContext _context;

        public OrderProcessingService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ProcessOrderAsync(int orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(x =>
                    x.Id == orderId &&
                    x.Status != "DELETED");

            if (order == null)
            {
                throw new InvalidOperationException(
                    "Order does not exist or is deleted.");
            }

            if (order.Status == "PROCESSING")
            {
                throw new InvalidOperationException(
                    "Order is already in processing.");
            }

            if (order.Status != "RESERVED")
            {
                throw new InvalidOperationException(
                    $"Order cannot be moved to PROCESSING because its current status is '{order.Status}'. Order must be RESERVED.");
            }

            order.Status = "PROCESSING";
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}