using InventoryDispatch.API.Data;
using InventoryDispatch.API.DTOs.Orders;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Orders;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Orders
{
    public class OrderItemReservationRepository
        : IOrderItemReservationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public OrderItemReservationRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        public async Task<List<OrderItemReservationDto>> GetAllAsync()
        {
            var query = _context.OrderItemReservations.AsQueryable();

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<OrderItemReservationDto>();

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .OrderByDescending(x => x.Id)
                .Select(x => new OrderItemReservationDto
                {
                    Id = x.Id,
                    OrderItemId = x.OrderItemId,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    ReservedQuantity = x.ReservedQuantity,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<OrderItemReservationDto?> GetByIdAsync(
            int id)
        {
            var query = _context.OrderItemReservations
                .Where(x => x.Id == id);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .Select(x => new OrderItemReservationDto
                {
                    Id = x.Id,
                    OrderItemId = x.OrderItemId,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    ReservedQuantity = x.ReservedQuantity,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .FirstOrDefaultAsync();
        }
    }
}