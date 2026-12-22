using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryDispatch.API.Data;
using InventoryDispatch.API.DTOs.Inventory;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Inventory
{
    public class ChannelSkuMappingRepository : IChannelSkuMappingRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public ChannelSkuMappingRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        private void EnsureAdmin()
        {
            if (!_userContext.IsAdmin)
            {
                throw new UnauthorizedAccessException(
                    "Only Admin can manage channel SKU mappings.");
            }
        }

        public async Task<List<ChannelSkuMappingDto>> GetAllAsync()
        {
            var query = _context.ChannelSkuMappings
                .Include(x => x.ProductSku)
                    .ThenInclude(s => s!.Product)
                .Include(x => x.Warehouse)
                .Include(x => x.Channel)
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<ChannelSkuMappingDto>();

                query = query.Where(x =>
                    x.WarehouseId == _userContext.WarehouseId.Value);
            }

            return await query
                .OrderByDescending(x => x.Id)
                .Select(x => new ChannelSkuMappingDto
                {
                    Id = x.Id,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    ProductName = x.ProductSku != null && x.ProductSku.Product != null
                        ? x.ProductSku.Product.ProductName
                        : string.Empty,
                    SkuCode = x.ProductSku != null ? x.ProductSku.SkuCode : string.Empty,
                    Packing = x.ProductSku != null
                        ? $"{x.ProductSku.PackingSize} {x.ProductSku.PackingUnit}".Trim()
                        : string.Empty,
                    PackingSize = x.ProductSku != null ? x.ProductSku.PackingSize : 0,
                    PackingUnit = x.ProductSku != null ? x.ProductSku.PackingUnit : string.Empty,
                    ReferenceId = x.ProductSku != null ? x.ProductSku.ReferenceId : string.Empty,
                    Barcode = x.ProductSku != null ? x.ProductSku.Barcode : null,
                    WarehouseName = x.Warehouse != null ? x.Warehouse.Name : string.Empty,
                    ChannelName = x.Channel != null ? x.Channel.Name : string.Empty,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<ChannelSkuMappingDto?> GetByIdAsync(int id)
        {
            var query = _context.ChannelSkuMappings
                .Include(x => x.ProductSku)
                    .ThenInclude(s => s!.Product)
                .Include(x => x.Warehouse)
                .Include(x => x.Channel)
                .Where(x => x.Id == id && x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                query = query.Where(x =>
                    x.WarehouseId == _userContext.WarehouseId.Value);
            }

            return await query
                .Select(x => new ChannelSkuMappingDto
                {
                    Id = x.Id,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    ProductName = x.ProductSku != null && x.ProductSku.Product != null
                        ? x.ProductSku.Product.ProductName
                        : string.Empty,
                    SkuCode = x.ProductSku != null ? x.ProductSku.SkuCode : string.Empty,
                    Packing = x.ProductSku != null
                        ? $"{x.ProductSku.PackingSize} {x.ProductSku.PackingUnit}".Trim()
                        : string.Empty,
                    PackingSize = x.ProductSku != null ? x.ProductSku.PackingSize : 0,
                    PackingUnit = x.ProductSku != null ? x.ProductSku.PackingUnit : string.Empty,
                    ReferenceId = x.ProductSku != null ? x.ProductSku.ReferenceId : string.Empty,
                    Barcode = x.ProductSku != null ? x.ProductSku.Barcode : null,
                    WarehouseName = x.Warehouse != null ? x.Warehouse.Name : string.Empty,
                    ChannelName = x.Channel != null ? x.Channel.Name : string.Empty,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ChannelSkuMappingDto> CreateAsync(ChannelSkuMappingDto dto)
        {
            EnsureAdmin();

            var validSku = await _context.ProductSkus
                .AnyAsync(x => x.Id == dto.SkuId && x.Status);
            if (!validSku)
            {
                throw new InvalidOperationException("Selected SKU does not exist or is inactive.");
            }

            var validWarehouse = await _context.Warehouses
                .AnyAsync(x => x.Id == dto.WarehouseId && x.Status);
            if (!validWarehouse)
            {
                throw new InvalidOperationException("Selected warehouse does not exist or is inactive.");
            }

            var channel = await _context.Channels
                .FirstOrDefaultAsync(x => x.Id == dto.ChannelId && x.Status);
            if (channel == null)
            {
                throw new InvalidOperationException("Selected channel does not exist or is inactive.");
            }

            if (channel.WarehouseId != dto.WarehouseId)
            {
                throw new InvalidOperationException("Selected channel does not belong to the selected warehouse.");
            }

            var existingActive = await _context.ChannelSkuMappings
                .FirstOrDefaultAsync(x =>
                    x.SkuId == dto.SkuId &&
                    x.WarehouseId == dto.WarehouseId &&
                    x.ChannelId == dto.ChannelId &&
                    x.Status);

            if (existingActive != null)
            {
                throw new InvalidOperationException("Mapping already exists for this SKU, warehouse and channel.");
            }

            var now = DateTime.UtcNow;

            var existingInactive = await _context.ChannelSkuMappings
                .FirstOrDefaultAsync(x =>
                    x.SkuId == dto.SkuId &&
                    x.WarehouseId == dto.WarehouseId &&
                    x.ChannelId == dto.ChannelId &&
                    !x.Status);

            ChannelSkuMapping mapping;

            if (existingInactive != null)
            {
                existingInactive.Status = true;
                existingInactive.UpdatedAt = now;
                mapping = existingInactive;
            }
            else
            {
                mapping = new ChannelSkuMapping
                {
                    SkuId = dto.SkuId,
                    WarehouseId = dto.WarehouseId,
                    ChannelId = dto.ChannelId,
                    Status = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                _context.ChannelSkuMappings.Add(mapping);
            }

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(mapping.Id))!;
        }

        public async Task<bool> UpdateAsync(int id, ChannelSkuMappingDto dto)
        {
            EnsureAdmin();

            var existing = await _context.ChannelSkuMappings
                .FirstOrDefaultAsync(x => x.Id == id && x.Status);

            if (existing == null)
                return false;

            var validSku = await _context.ProductSkus
                .AnyAsync(x => x.Id == dto.SkuId && x.Status);
            if (!validSku)
            {
                throw new InvalidOperationException("Selected SKU does not exist or is inactive.");
            }

            var validWarehouse = await _context.Warehouses
                .AnyAsync(x => x.Id == dto.WarehouseId && x.Status);
            if (!validWarehouse)
            {
                throw new InvalidOperationException("Selected warehouse does not exist or is inactive.");
            }

            var channel = await _context.Channels
                .FirstOrDefaultAsync(x => x.Id == dto.ChannelId && x.Status);
            if (channel == null)
            {
                throw new InvalidOperationException("Selected channel does not exist or is inactive.");
            }

            if (channel.WarehouseId != dto.WarehouseId)
            {
                throw new InvalidOperationException("Selected channel does not belong to the selected warehouse.");
            }

            var duplicate = await _context.ChannelSkuMappings
                .AnyAsync(x =>
                    x.Id != id &&
                    x.SkuId == dto.SkuId &&
                    x.WarehouseId == dto.WarehouseId &&
                    x.ChannelId == dto.ChannelId &&
                    x.Status);

            if (duplicate)
            {
                throw new InvalidOperationException("Mapping already exists for this SKU, warehouse and channel.");
            }

            existing.SkuId = dto.SkuId;
            existing.WarehouseId = dto.WarehouseId;
            existing.ChannelId = dto.ChannelId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            EnsureAdmin();

            var existing = await _context.ChannelSkuMappings
                .FirstOrDefaultAsync(x => x.Id == id && x.Status);

            if (existing == null)
                return false;

            existing.Status = false;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
