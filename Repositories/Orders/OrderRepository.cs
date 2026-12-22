using InventoryDispatch.API.Data;
using InventoryDispatch.API.DTOs.Orders;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Orders;
using InventoryDispatch.API.Models.Orders;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Orders
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public OrderRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        // =========================================================
        // GET ALL ORDERS
        // =========================================================

        public async Task<List<OrderDto>> GetAllAsync()
        {
            var query = _context.Orders
                .Include(x => x.OrderItems)
                .Where(x => x.Status != "DELETED");

            // Admin can see all warehouses.
            // Non-admin users can see only their assigned warehouse.
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<OrderDto>();

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .OrderByDescending(x => x.Id)
                .Select(x => new OrderDto
                {
                    Id = x.Id,
                    OrderNumber = x.OrderNumber,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    CustomerName = x.CustomerName,
                    CustomerPhone = x.CustomerPhone,
                    CustomerEmail = x.CustomerEmail,
                    OrderDate = x.OrderDate,
                    Status = x.Status,
                    ExternalOrderReference = x.ExternalOrderReference,
                    Remarks = x.Remarks,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,

                    OrderItems = x.OrderItems
                        .Select(item => new OrderItemDto
                        {
                            Id = item.Id,
                            OrderId = item.OrderId,
                            SkuId = item.SkuId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        // =========================================================
        // GET ORDER BY ID
        // =========================================================

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var query = _context.Orders
                .Include(x => x.OrderItems)
                .Where(x =>
                    x.Id == id &&
                    x.Status != "DELETED");

            // Admin can access all warehouses.
            // Non-admin users can access only their warehouse.
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .Select(x => new OrderDto
                {
                    Id = x.Id,
                    OrderNumber = x.OrderNumber,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    CustomerName = x.CustomerName,
                    CustomerPhone = x.CustomerPhone,
                    CustomerEmail = x.CustomerEmail,
                    OrderDate = x.OrderDate,
                    Status = x.Status,
                    ExternalOrderReference = x.ExternalOrderReference,
                    Remarks = x.Remarks,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,

                    OrderItems = x.OrderItems
                        .Select(item => new OrderItemDto
                        {
                            Id = item.Id,
                            OrderId = item.OrderId,
                            SkuId = item.SkuId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        // =========================================================
        // CREATE ORDER
        // =========================================================

        public async Task<OrderDto> CreateAsync(OrderDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.OrderNumber))
            {
                throw new InvalidOperationException(
                    "Order number is required.");
            }

            if (dto.OrderItems == null ||
                dto.OrderItems.Count == 0)
            {
                throw new InvalidOperationException(
                    "Order must contain at least one item.");
            }

            if (dto.OrderItems.Any(x => x.Quantity <= 0))
            {
                throw new InvalidOperationException(
                    "Order item quantity must be greater than zero.");
            }

            if (dto.OrderItems.Any(x => x.UnitPrice < 0))
            {
                throw new InvalidOperationException(
                    "Order item unit price cannot be negative.");
            }

            int warehouseId;

            // Admin must explicitly provide warehouse.
            if (_userContext.IsAdmin)
            {
                if (dto.WarehouseId <= 0)
                {
                    throw new InvalidOperationException(
                        "WarehouseId is required for Admin.");
                }

                warehouseId = dto.WarehouseId;
            }
            else
            {
                // Non-admin warehouse comes from JWT.
                if (!_userContext.WarehouseId.HasValue)
                {
                    throw new UnauthorizedAccessException(
                        "User is not assigned to a warehouse.");
                }

                warehouseId =
                    _userContext.WarehouseId.Value;
            }

            // =====================================================
            // VALIDATE WAREHOUSE
            // =====================================================

            var validWarehouse =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == warehouseId &&
                    x.Status);

            if (!validWarehouse)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // =====================================================
            // VALIDATE CHANNEL
            // =====================================================

            var validChannel =
                await _context.Channels.AnyAsync(x =>
                    x.Id == dto.ChannelId &&
                    x.WarehouseId == warehouseId &&
                    x.Status);

            if (!validChannel)
            {
                throw new InvalidOperationException(
                    "Selected channel does not belong to the selected warehouse.");
            }

            // =====================================================
            // VALIDATE ORDER NUMBER
            // =====================================================

            var orderNumberExists =
                await _context.Orders.AnyAsync(x =>
                    x.OrderNumber == dto.OrderNumber);

            if (orderNumberExists)
            {
                throw new InvalidOperationException(
                    "Order number already exists.");
            }

            // =====================================================
            // VALIDATE ALL SKUs
            // =====================================================

            var skuIds = dto.OrderItems
                .Select(x => x.SkuId)
                .Distinct()
                .ToList();

            var validSkuIds =
                await _context.ProductSkus
                    .Where(x =>
                        skuIds.Contains(x.Id) &&
                        x.Status)
                    .Select(x => x.Id)
                    .ToListAsync();

            if (validSkuIds.Count != skuIds.Count)
            {
                throw new InvalidOperationException(
                    "One or more selected SKUs do not exist or are inactive.");
            }

            // =====================================================
            // CREATE ORDER + ITEMS IN ONE TRANSACTION
            // =====================================================

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var now = DateTime.UtcNow;

                var order = new Order
                {
                    OrderNumber = dto.OrderNumber.Trim(),
                    WarehouseId = warehouseId,
                    ChannelId = dto.ChannelId,
                    CustomerName = dto.CustomerName,
                    CustomerPhone = dto.CustomerPhone,
                    CustomerEmail = dto.CustomerEmail,
                    OrderDate = dto.OrderDate == default
                        ? now
                        : (dto.OrderDate.Kind == DateTimeKind.Unspecified
                            ? DateTime.SpecifyKind(dto.OrderDate, DateTimeKind.Utc)
                            : dto.OrderDate.ToUniversalTime()),
                    Status = "PENDING",
                    ExternalOrderReference =
                        dto.ExternalOrderReference,
                    Remarks = dto.Remarks,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                foreach (var itemDto in dto.OrderItems)
                {
                    order.OrderItems.Add(
                        new OrderItem
                        {
                            SkuId = itemDto.SkuId,
                            Quantity = itemDto.Quantity,
                            UnitPrice = itemDto.UnitPrice,
                            CreatedAt = now
                        });
                }

                _context.Orders.Add(order);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new OrderDto
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    WarehouseId = order.WarehouseId,
                    ChannelId = order.ChannelId,
                    CustomerName = order.CustomerName,
                    CustomerPhone = order.CustomerPhone,
                    CustomerEmail = order.CustomerEmail,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    ExternalOrderReference =
                        order.ExternalOrderReference,
                    Remarks = order.Remarks,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,

                    OrderItems = order.OrderItems
                        .Select(item => new OrderItemDto
                        {
                            Id = item.Id,
                            OrderId = item.OrderId,
                            SkuId = item.SkuId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice
                        })
                        .ToList()
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // UPDATE ORDER
        // =========================================================

        public async Task<bool> UpdateAsync(
            int id,
            OrderDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.OrderNumber))
            {
                throw new InvalidOperationException(
                    "Order number is required.");
            }

            if (dto.OrderItems == null ||
                dto.OrderItems.Count == 0)
            {
                throw new InvalidOperationException(
                    "Order must contain at least one item.");
            }

            if (dto.OrderItems.Any(x => x.Quantity <= 0))
            {
                throw new InvalidOperationException(
                    "Order item quantity must be greater than zero.");
            }

            if (dto.OrderItems.Any(x => x.UnitPrice < 0))
            {
                throw new InvalidOperationException(
                    "Order item unit price cannot be negative.");
            }

            var existing =
                await _context.Orders
                    .Include(x => x.OrderItems)
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.Status != "DELETED");

            if (existing == null)
                return false;

            int warehouseId;

            // =====================================================
            // WAREHOUSE ACCESS
            // =====================================================

            if (_userContext.IsAdmin)
            {
                if (dto.WarehouseId <= 0)
                {
                    throw new InvalidOperationException(
                        "WarehouseId is required for Admin.");
                }

                warehouseId = dto.WarehouseId;
            }
            else
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                if (existing.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return false;

                warehouseId =
                    _userContext.WarehouseId.Value;
            }

            // =====================================================
            // VALIDATE WAREHOUSE
            // =====================================================

            var validWarehouse =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == warehouseId &&
                    x.Status);

            if (!validWarehouse)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // =====================================================
            // VALIDATE CHANNEL
            // =====================================================

            var validChannel =
                await _context.Channels.AnyAsync(x =>
                    x.Id == dto.ChannelId &&
                    x.WarehouseId == warehouseId &&
                    x.Status);

            if (!validChannel)
            {
                throw new InvalidOperationException(
                    "Selected channel does not belong to the selected warehouse.");
            }

            // =====================================================
            // VALIDATE ORDER NUMBER
            // =====================================================

            var duplicateOrderNumber =
                await _context.Orders.AnyAsync(x =>
                    x.Id != id &&
                    x.OrderNumber == dto.OrderNumber &&
                    x.Status != "DELETED");

            if (duplicateOrderNumber)
            {
                throw new InvalidOperationException(
                    "Order number already exists.");
            }

            // =====================================================
            // VALIDATE ALL SKUs
            // =====================================================

            var skuIds = dto.OrderItems
                .Select(x => x.SkuId)
                .Distinct()
                .ToList();

            var validSkuIds =
                await _context.ProductSkus
                    .Where(x =>
                        skuIds.Contains(x.Id) &&
                        x.Status)
                    .Select(x => x.Id)
                    .ToListAsync();

            if (validSkuIds.Count != skuIds.Count)
            {
                throw new InvalidOperationException(
                    "One or more selected SKUs do not exist or are inactive.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var now = DateTime.UtcNow;

                existing.OrderNumber =
                    dto.OrderNumber.Trim();

                existing.WarehouseId =
                    warehouseId;

                existing.ChannelId =
                    dto.ChannelId;

                existing.CustomerName =
                    dto.CustomerName;

                existing.CustomerPhone =
                    dto.CustomerPhone;

                existing.CustomerEmail =
                    dto.CustomerEmail;

                existing.OrderDate =
                    dto.OrderDate == default
                        ? existing.OrderDate
                        : (dto.OrderDate.Kind == DateTimeKind.Unspecified
                            ? DateTime.SpecifyKind(dto.OrderDate, DateTimeKind.Utc)
                            : dto.OrderDate.ToUniversalTime());

                existing.ExternalOrderReference =
                    dto.ExternalOrderReference;

                existing.Remarks =
                    dto.Remarks;

                existing.UpdatedAt = now;

                // =================================================
                // REPLACE ORDER ITEMS
                // =================================================

                _context.OrderItems.RemoveRange(
                    existing.OrderItems);

                existing.OrderItems.Clear();

                foreach (var itemDto in dto.OrderItems)
                {
                    existing.OrderItems.Add(
                        new OrderItem
                        {
                            OrderId = existing.Id,
                            SkuId = itemDto.SkuId,
                            Quantity = itemDto.Quantity,
                            UnitPrice = itemDto.UnitPrice,
                            CreatedAt = now
                        });
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // DELETE ORDER
        // =========================================================

        public async Task<bool> DeleteAsync(int id)
        {
            var order =
                await _context.Orders
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.Status != "DELETED");

            if (order == null)
                return false;

            // Non-admin users can delete only
            // orders belonging to their warehouse.
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                if (order.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return false;
            }

            // Soft delete.
            // Order history remains in database.
            order.Status = "DELETED";
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}