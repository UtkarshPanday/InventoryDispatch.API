using InventoryDispatch.API.Data;
using InventoryDispatch.API.DTOs.Packaging;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Packaging;
using InventoryDispatch.API.Models.Inventory;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Packaging
{
    public class PackagingChannelReservationRepository
        : IPackagingChannelReservationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public PackagingChannelReservationRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        public async Task<List<PackagingChannelReservationDto>> GetAllAsync()
        {
            var query = _context.PackagingChannelReservations
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<PackagingChannelReservationDto>();

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .OrderBy(x => x.Id)
                .Select(x => new PackagingChannelReservationDto
                {
                    Id = x.Id,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    ReservedQuantity = x.ReservedQuantity,
                    Status = x.Status
                })
                .ToListAsync();
        }

        public async Task<PackagingChannelReservationDto?> GetByIdAsync(
            int id)
        {
            var query = _context.PackagingChannelReservations
                .Where(x =>
                    x.Id == id &&
                    x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .Select(x => new PackagingChannelReservationDto
                {
                    Id = x.Id,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    ReservedQuantity = x.ReservedQuantity,
                    Status = x.Status
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PackagingChannelReservationDto> CreateAsync(
            PackagingChannelReservationDto dto)
        {
            if (dto.ReservedQuantity <= 0)
            {
                throw new InvalidOperationException(
                    "Reserved quantity must be greater than zero.");
            }

            int warehouseId;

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
                {
                    throw new UnauthorizedAccessException(
                        "User is not assigned to a warehouse.");
                }

                warehouseId =
                    _userContext.WarehouseId.Value;
            }

            var validWarehouse =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == warehouseId &&
                    x.Status);

            if (!validWarehouse)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            var validSku =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == dto.SkuId &&
                    x.Status);

            if (!validSku)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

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

            var existing =
                await _context.PackagingChannelReservations
                    .FirstOrDefaultAsync(x =>
                        x.SkuId == dto.SkuId &&
                        x.WarehouseId == warehouseId &&
                        x.ChannelId == dto.ChannelId &&
                        x.Status);

            if (existing != null)
            {
                throw new InvalidOperationException(
                    "Reservation already exists for this SKU, warehouse and channel.");
            }

            var now = DateTime.UtcNow;

            var reservation =
                new PackagingChannelReservation
                {
                    SkuId = dto.SkuId,
                    WarehouseId = warehouseId,
                    ChannelId = dto.ChannelId,
                    ReservedQuantity = dto.ReservedQuantity,
                    Status = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };

            _context.PackagingChannelReservations.Add(reservation);

            await _context.SaveChangesAsync();

            return new PackagingChannelReservationDto
            {
                Id = reservation.Id,
                SkuId = reservation.SkuId,
                WarehouseId = reservation.WarehouseId,
                ChannelId = reservation.ChannelId,
                ReservedQuantity = reservation.ReservedQuantity,
                Status = reservation.Status
            };
        }

        public async Task<bool> UpdateAsync(
            int id,
            PackagingChannelReservationDto dto)
        {
            if (dto.ReservedQuantity <= 0)
            {
                throw new InvalidOperationException(
                    "Reserved quantity must be greater than zero.");
            }

            var existing =
                await _context.PackagingChannelReservations
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.Status);

            if (existing == null)
                return false;

            int warehouseId;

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

            var validWarehouse =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == warehouseId &&
                    x.Status);

            if (!validWarehouse)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            var validSku =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == dto.SkuId &&
                    x.Status);

            if (!validSku)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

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

            var duplicate =
                await _context.PackagingChannelReservations
                    .AnyAsync(x =>
                        x.Id != id &&
                        x.SkuId == dto.SkuId &&
                        x.WarehouseId == warehouseId &&
                        x.ChannelId == dto.ChannelId &&
                        x.Status);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Reservation already exists for this SKU, warehouse and channel.");
            }

            existing.SkuId = dto.SkuId;
            existing.WarehouseId = warehouseId;
            existing.ChannelId = dto.ChannelId;
            existing.ReservedQuantity = dto.ReservedQuantity;
            existing.Status = true;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var reservation =
                await _context.PackagingChannelReservations
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.Status);

            if (reservation == null)
                return false;

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                if (reservation.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return false;
            }

            reservation.Status = false;
            reservation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}