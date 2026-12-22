using InventoryDispatch.API.Data;
using InventoryDispatch.API.DTOs.Inventory;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Inventories;
using InventoryDispatch.API.Models.Inventory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using InventoryModel = InventoryDispatch.API.Models.Inventory.Inventory;

namespace InventoryDispatch.API.Repositories.Inventory
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public InventoryRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<List<InventoryModel>> GetAllAsync()
        {
            var query = _context.Inventories
                .Include(x => x.ProductSku)
                    .ThenInclude(ps => ps.Product)
                .Include(x => x.Warehouse)
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<InventoryModel>();

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            var inventories = await query
                .OrderBy(x => x.Id)
                .ToListAsync();

            if (inventories.Count == 0)
                return inventories;

            var skuIds = inventories.Select(x => x.SkuId).Distinct().ToList();
            var warehouseIds = inventories
                .Where(x => x.WarehouseId.HasValue)
                .Select(x => x.WarehouseId!.Value)
                .Distinct()
                .ToList();

            var reservations = await _context.PackagingChannelReservations
                .Where(x =>
                    x.Status &&
                    skuIds.Contains(x.SkuId) &&
                    warehouseIds.Contains(x.WarehouseId))
                .Select(x => new
                {
                    x.SkuId,
                    x.WarehouseId,
                    x.ChannelId,
                    x.ReservedQuantity
                })
                .ToListAsync();

            foreach (var item in inventories)
            {
                var itemReservations = reservations
                    .Where(r =>
                        r.SkuId == item.SkuId &&
                        r.WarehouseId == item.WarehouseId);

                item.WebsiteReserved = itemReservations
                    .Where(r => r.ChannelId == 2)
                    .Sum(r => r.ReservedQuantity);

                item.ThirdpartyReserved = itemReservations
                    .Where(r => r.ChannelId != 2)
                    .Sum(r => r.ReservedQuantity);
            }

            return inventories;
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<InventoryModel?> GetByIdAsync(int id)
        {
            var query = _context.Inventories
                .Include(x => x.ProductSku)
                    .ThenInclude(ps => ps.Product)
                .Include(x => x.Warehouse)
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

            var inventory = await query.FirstOrDefaultAsync();
            if (inventory == null)
                return null;

            if (inventory.WarehouseId.HasValue)
            {
                var reservations = await _context.PackagingChannelReservations
                    .Where(x =>
                        x.Status &&
                        x.SkuId == inventory.SkuId &&
                        x.WarehouseId == inventory.WarehouseId.Value)
                    .Select(x => new
                    {
                        x.ChannelId,
                        x.ReservedQuantity
                    })
                    .ToListAsync();

                inventory.WebsiteReserved = reservations
                    .Where(r => r.ChannelId == 2)
                    .Sum(r => r.ReservedQuantity);

                inventory.ThirdpartyReserved = reservations
                    .Where(r => r.ChannelId != 2)
                    .Sum(r => r.ReservedQuantity);
            }

            return inventory;
        }

        // =====================================================
        // CREATE
        // =====================================================

        public async Task<InventoryModel> CreateAsync(
            InventoryModel inventory)
        {
            // Non-admin warehouse comes from JWT
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                {
                    throw new UnauthorizedAccessException(
                        "User is not assigned to a warehouse.");
                }

                inventory.WarehouseId =
                    _userContext.WarehouseId.Value;
            }

            // Validate SKU
            var skuExists =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == inventory.SkuId &&
                    x.Status);

            if (!skuExists)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            // Warehouse required
            if (!inventory.WarehouseId.HasValue)
            {
                throw new InvalidOperationException(
                    "WarehouseId is required.");
            }

            // Validate warehouse
            var warehouseExists =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == inventory.WarehouseId.Value &&
                    x.Status);

            if (!warehouseExists)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // Basic quantity validation
            if (inventory.CurrentStock < 0)
            {
                throw new InvalidOperationException(
                    "Current stock cannot be negative.");
            }

            if (inventory.WebsiteReserved < 0)
            {
                throw new InvalidOperationException(
                    "Website reserved quantity cannot be negative.");
            }

            if (inventory.ThirdpartyReserved < 0)
            {
                throw new InvalidOperationException(
                    "Thirdparty reserved quantity cannot be negative.");
            }

            if (inventory.MinimumStock < 0)
            {
                throw new InvalidOperationException(
                    "Minimum stock cannot be negative.");
            }

            if (inventory.ReorderLevel < 0)
            {
                throw new InvalidOperationException(
                    "Reorder level cannot be negative.");
            }

            // Check duplicate SKU + Warehouse
            var existing =
                await _context.Inventories
                    .FirstOrDefaultAsync(x =>
                        x.SkuId == inventory.SkuId &&
                        x.WarehouseId ==
                            inventory.WarehouseId &&
                        x.Status);

            if (existing != null)
            {
                throw new InvalidOperationException(
                    "Inventory already exists for this SKU and warehouse.");
            }

            inventory.CreatedAt =
                DateTime.UtcNow;

            inventory.UpdatedAt =
                DateTime.UtcNow;

            _context.Inventories.Add(inventory);

            await _context.SaveChangesAsync();

            return inventory;
        }

        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<InventoryModel?> UpdateAsync(
            InventoryModel inventory)
        {
            var existing =
                await _context.Inventories
                    .FirstOrDefaultAsync(x =>
                        x.Id == inventory.Id &&
                        x.Status);

            if (existing == null)
                return null;

            // Non-admin can update only own warehouse
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                if (existing.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return null;
            }

            // Validate SKU
            var skuExists =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == inventory.SkuId &&
                    x.Status);

            if (!skuExists)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            // Warehouse required
            if (!inventory.WarehouseId.HasValue)
            {
                throw new InvalidOperationException(
                    "WarehouseId is required.");
            }

            // Inventory warehouse cannot be changed
            if (inventory.WarehouseId.Value !=
                existing.WarehouseId)
            {
                throw new InvalidOperationException(
                    "Inventory warehouse cannot be changed.");
            }

            // Inventory SKU cannot be changed
            if (inventory.SkuId !=
                existing.SkuId)
            {
                throw new InvalidOperationException(
                    "Inventory SKU cannot be changed.");
            }

            // Basic configuration validation
            if (inventory.MinimumStock < 0)
            {
                throw new InvalidOperationException(
                    "Minimum stock cannot be negative.");
            }

            if (inventory.ReorderLevel < 0)
            {
                throw new InvalidOperationException(
                    "Reorder level cannot be negative.");
            }

            // =================================================
            // IMPORTANT
            // =================================================
            //
            // These fields are intentionally NOT updated here:
            //
            // CurrentStock
            // WebsiteReserved
            // ThirdpartyReserved
            // LastStockUpdate
            //
            // Stock changes must happen through the proper
            // Stock In / Stock Out / Return / Order flows.
            // =================================================

            existing.MinimumStock =
                inventory.MinimumStock;

            existing.ReorderLevel =
                inventory.ReorderLevel;

            existing.Status =
                inventory.Status;

            existing.UpdatedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        // =====================================================
        // DELETE
        // =====================================================

        public async Task<bool> DeleteAsync(int id)
        {
            var inventory =
                await _context.Inventories
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        x.Status);

            if (inventory == null)
                return false;

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                if (inventory.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return false;
            }

            inventory.Status = false;

            inventory.UpdatedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        // =====================================================
        // STOCK IN
        // =====================================================

        public async Task<bool> StockInAsync(
            StockInDto dto)
        {
            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync();

            try
            {
                if (dto.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        "Stock-in quantity must be greater than zero.");
                }

                int warehouseId;

                if (_userContext.IsAdmin)
                {
                    if (!dto.WarehouseId.HasValue || dto.WarehouseId.Value <= 0)
                    {
                        throw new InvalidOperationException(
                            "WarehouseId is required for Admin.");
                    }

                    warehouseId = dto.WarehouseId.Value;
                }
                else
                {
                    if (!_userContext.WarehouseId.HasValue)
                    {
                        throw new UnauthorizedAccessException(
                            "User is not assigned to a warehouse.");
                    }

                    if (dto.WarehouseId.HasValue && dto.WarehouseId.Value != _userContext.WarehouseId.Value)
                    {
                        throw new InvalidOperationException(
                            $"User is not authorized for Warehouse {dto.WarehouseId.Value} or the warehouse does not exist.");
                    }

                    warehouseId = _userContext.WarehouseId.Value;
                }

                // Validate warehouse exists and is active
                var validWarehouse =
                    await _context.Warehouses.AnyAsync(x =>
                        x.Id == warehouseId &&
                        x.Status);

                if (!validWarehouse)
                {
                    throw new InvalidOperationException(
                        $"Selected warehouse ID {warehouseId} does not exist or is inactive.");
                }

                // Validate SKU exists and is active
                var validSku =
                    await _context.ProductSkus.AnyAsync(x =>
                        x.Id == dto.SkuId &&
                        x.Status);

                if (!validSku)
                {
                    throw new InvalidOperationException(
                        $"Selected SKU ID {dto.SkuId} does not exist or is inactive.");
                }

                // Validate channel if provided
                if (dto.ChannelId.HasValue)
                {
                    var validChannel =
                        await _context.Channels.AnyAsync(x =>
                            x.Id == dto.ChannelId.Value &&
                            x.WarehouseId == warehouseId &&
                            x.Status);

                    if (!validChannel)
                    {
                        throw new InvalidOperationException(
                            $"Selected channel ID {dto.ChannelId.Value} does not belong to warehouse {warehouseId} or is inactive.");
                    }
                }

                // Find inventory
                var inventory =
                    await _context.Inventories
                        .Where(x =>
                            x.SkuId == dto.SkuId &&
                            x.WarehouseId == warehouseId &&
                            x.Status)
                        .FirstOrDefaultAsync();

                if (inventory == null)
                {
                    throw new InvalidOperationException(
                        $"Inventory record does not exist for SKU ID {dto.SkuId} in Warehouse ID {warehouseId}.");
                }

                // Add stock
                inventory.CurrentStock +=
                    dto.Quantity;

                inventory.LastStockUpdate =
                    DateTime.UtcNow;

                inventory.UpdatedAt =
                    DateTime.UtcNow;

                // Create movement
                var stockMovement =
                    new StockMovement
                    {
                        SkuId = dto.SkuId,
                        WarehouseId = warehouseId,
                        ChannelId = dto.ChannelId,
                        MovementType = "STOCK_IN",
                        Quantity = dto.Quantity,
                        Source = dto.Source,
                        Reason = dto.Reason,
                        ReferenceNo = dto.ReferenceNo,
                        Remarks = dto.Remarks,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Status = true
                    };

                _context.StockMovements.Add(
                    stockMovement);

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

        // =====================================================
        // STOCK OUT
        // =====================================================

        public async Task<bool> StockOutAsync(
            StockOutDto dto)
        {
            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync();

            try
            {
                if (dto.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        "Stock-out quantity must be greater than zero.");
                }

                int warehouseId;

                if (_userContext.IsAdmin)
                {
                    if (!dto.WarehouseId.HasValue || dto.WarehouseId.Value <= 0)
                    {
                        throw new InvalidOperationException(
                            "WarehouseId is required for Admin.");
                    }

                    warehouseId = dto.WarehouseId.Value;
                }
                else
                {
                    if (!_userContext.WarehouseId.HasValue)
                    {
                        throw new UnauthorizedAccessException(
                            "User is not assigned to a warehouse.");
                    }

                    if (dto.WarehouseId.HasValue && dto.WarehouseId.Value != _userContext.WarehouseId.Value)
                    {
                        throw new InvalidOperationException(
                            $"User is not authorized for Warehouse {dto.WarehouseId.Value} or the warehouse does not exist.");
                    }

                    warehouseId = _userContext.WarehouseId.Value;
                }

                // Validate warehouse exists and is active
                var validWarehouse =
                    await _context.Warehouses.AnyAsync(x =>
                        x.Id == warehouseId &&
                        x.Status);

                if (!validWarehouse)
                {
                    throw new InvalidOperationException(
                        $"Selected warehouse ID {warehouseId} does not exist or is inactive.");
                }

                // Validate SKU exists and is active
                var validSku =
                    await _context.ProductSkus.AnyAsync(x =>
                        x.Id == dto.SkuId &&
                        x.Status);

                if (!validSku)
                {
                    throw new InvalidOperationException(
                        $"Selected SKU ID {dto.SkuId} does not exist or is inactive.");
                }

                // Validate channel if provided
                if (dto.ChannelId.HasValue)
                {
                    var validChannel =
                        await _context.Channels.AnyAsync(x =>
                            x.Id == dto.ChannelId.Value &&
                            x.WarehouseId == warehouseId &&
                            x.Status);

                    if (!validChannel)
                    {
                        throw new InvalidOperationException(
                            $"Selected channel ID {dto.ChannelId.Value} does not belong to warehouse {warehouseId} or is inactive.");
                    }
                }

                // Find inventory
                var inventory =
                    await _context.Inventories
                        .Where(x =>
                            x.SkuId == dto.SkuId &&
                            x.WarehouseId == warehouseId &&
                            x.Status)
                        .FirstOrDefaultAsync();

                if (inventory == null)
                    return false;

                // Calculate total active channel reservations for this SKU and warehouse
                var totalReservedStock = await _context.PackagingChannelReservations
                    .Where(x =>
                        x.Status &&
                        x.SkuId == dto.SkuId &&
                        x.WarehouseId == warehouseId)
                    .SumAsync(x => (int?)x.ReservedQuantity) ?? 0;

                var availableStock = inventory.CurrentStock - totalReservedStock;

                // Prevent Stock Out from consuming reserved stock or creating negative available stock
                if (availableStock < dto.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Stock-out failed. Insufficient available stock for SKU {dto.SkuId}. Physical stock: {inventory.CurrentStock}, Reserved stock: {totalReservedStock}, Available stock: {availableStock}, Requested stock-out: {dto.Quantity}.");
                }

                // Remove stock
                inventory.CurrentStock -=
                    dto.Quantity;

                inventory.LastStockUpdate =
                    DateTime.UtcNow;

                inventory.UpdatedAt =
                    DateTime.UtcNow;

                // Create movement
                var stockMovement =
                    new StockMovement
                    {
                        SkuId = dto.SkuId,
                        WarehouseId = warehouseId,
                        ChannelId = dto.ChannelId,
                        MovementType = "STOCK_OUT",
                        Quantity = dto.Quantity,
                        Source = dto.Source,
                        Reason = dto.Reason,
                        ReferenceNo = dto.ReferenceNo,
                        Remarks = dto.Remarks,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Status = true
                    };

                _context.StockMovements.Add(
                    stockMovement);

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
    }
}