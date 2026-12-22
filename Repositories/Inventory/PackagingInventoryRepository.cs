using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Inventory
{
    public class PackagingInventoryRepository
        : IPackagingInventoryRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public PackagingInventoryRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<List<PackagingInventory>> GetAllAsync()
        {
            var query = _context.PackagingInventories
                .Include(x => x.ProductSku)
                    .ThenInclude(x => x.Product)
                .Include(x => x.Warehouse)
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<PackagingInventory>();

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<PackagingInventory?> GetByIdAsync(
            int id)
        {
            var query = _context.PackagingInventories
                .Include(x => x.ProductSku)
                    .ThenInclude(x => x.Product)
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

            return await query.FirstOrDefaultAsync();
        }

        // =====================================================
        // CREATE
        // =====================================================

        public async Task<PackagingInventory> CreateAsync(
            PackagingInventory packagingInventory)
        {
            // -------------------------------------------------
            // Warehouse selection
            // -------------------------------------------------

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                {
                    throw new UnauthorizedAccessException(
                        "User is not assigned to a warehouse.");
                }

                packagingInventory.WarehouseId =
                    _userContext.WarehouseId.Value;
            }

            // -------------------------------------------------
            // SKU validation
            // -------------------------------------------------

            var skuExists =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == packagingInventory.SkuId &&
                    x.Status);

            if (!skuExists)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            // -------------------------------------------------
            // Warehouse validation
            // -------------------------------------------------

            var warehouseExists =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == packagingInventory.WarehouseId &&
                    x.Status);

            if (!warehouseExists)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // -------------------------------------------------
            // Stock validation
            // -------------------------------------------------

            if (packagingInventory.BottleStock < 0)
            {
                throw new InvalidOperationException(
                    "Bottle stock cannot be negative.");
            }

            if (packagingInventory.BottleReserved < 0)
            {
                throw new InvalidOperationException(
                    "Bottle reserved quantity cannot be negative.");
            }

            if (packagingInventory.LabelStock < 0)
            {
                throw new InvalidOperationException(
                    "Label stock cannot be negative.");
            }

            if (packagingInventory.LabelReserved < 0)
            {
                throw new InvalidOperationException(
                    "Label reserved quantity cannot be negative.");
            }

            if (packagingInventory.BottleReserved >
                packagingInventory.BottleStock)
            {
                throw new InvalidOperationException(
                    "Bottle reserved quantity cannot be greater than bottle stock.");
            }

            if (packagingInventory.LabelReserved >
                packagingInventory.LabelStock)
            {
                throw new InvalidOperationException(
                    "Label reserved quantity cannot be greater than label stock.");
            }

            // -------------------------------------------------
            // Check for existing record (Active or Inactive)
            // -------------------------------------------------

            var existing =
                await _context.PackagingInventories
                    .FirstOrDefaultAsync(x =>
                        x.SkuId ==
                        packagingInventory.SkuId &&
                        x.WarehouseId ==
                        packagingInventory.WarehouseId);

            if (existing != null)
            {
                if (existing.Status)
                {
                    throw new InvalidOperationException(
                        "Packaging inventory already exists for this SKU and warehouse.");
                }

                // ---------------------------------------------
                // REACTIVATE INACTIVE RECORD
                // ---------------------------------------------
                // If a soft-deleted row exists, we reuse it to
                // satisfy the SKU + Warehouse unique constraint.

                existing.BottleStock = packagingInventory.BottleStock;
                existing.BottleReserved = packagingInventory.BottleReserved;
                existing.LabelStock = packagingInventory.LabelStock;
                existing.LabelReserved = packagingInventory.LabelReserved;

                existing.Status = true;
                existing.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return existing;
            }

            // -------------------------------------------------
            // NEW RECORD CREATION
            // -------------------------------------------------

            packagingInventory.CreatedAt =
                DateTime.UtcNow;

            packagingInventory.UpdatedAt =
                DateTime.UtcNow;

            packagingInventory.Status = true;

            _context.PackagingInventories.Add(
                packagingInventory);

            await _context.SaveChangesAsync();

            return packagingInventory;
        }

        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<PackagingInventory?> UpdateAsync(
            PackagingInventory packagingInventory)
        {
            var existing =
                await _context.PackagingInventories
                    .FindAsync(packagingInventory.Id);

            if (existing == null)
                return null;

            // -------------------------------------------------
            // Warehouse isolation
            // -------------------------------------------------

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                if (existing.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return null;

                packagingInventory.WarehouseId =
                    _userContext.WarehouseId.Value;
            }

            // -------------------------------------------------
            // SKU validation
            // -------------------------------------------------

            var skuExists =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == packagingInventory.SkuId &&
                    x.Status);

            if (!skuExists)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            // -------------------------------------------------
            // Warehouse validation
            // -------------------------------------------------

            var warehouseExists =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == packagingInventory.WarehouseId &&
                    x.Status);

            if (!warehouseExists)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // -------------------------------------------------
            // Stock validation
            // -------------------------------------------------

            if (packagingInventory.BottleStock < 0)
            {
                throw new InvalidOperationException(
                    "Bottle stock cannot be negative.");
            }

            if (packagingInventory.BottleReserved < 0)
            {
                throw new InvalidOperationException(
                    "Bottle reserved quantity cannot be negative.");
            }

            if (packagingInventory.LabelStock < 0)
            {
                throw new InvalidOperationException(
                    "Label stock cannot be negative.");
            }

            if (packagingInventory.LabelReserved < 0)
            {
                throw new InvalidOperationException(
                    "Label reserved quantity cannot be negative.");
            }

            if (packagingInventory.BottleReserved >
                packagingInventory.BottleStock)
            {
                throw new InvalidOperationException(
                    "Bottle reserved quantity cannot be greater than bottle stock.");
            }

            if (packagingInventory.LabelReserved >
                packagingInventory.LabelStock)
            {
                throw new InvalidOperationException(
                    "Label reserved quantity cannot be greater than label stock.");
            }

            // -------------------------------------------------
            // Duplicate SKU + Warehouse
            // -------------------------------------------------

            var duplicate =
                await _context.PackagingInventories
                    .AnyAsync(x =>
                        x.Id != packagingInventory.Id &&
                        x.SkuId ==
                        packagingInventory.SkuId &&
                        x.WarehouseId ==
                        packagingInventory.WarehouseId &&
                        x.Status);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Packaging inventory already exists for this SKU and warehouse.");
            }

            // -------------------------------------------------
            // Update
            // -------------------------------------------------

            existing.SkuId =
                packagingInventory.SkuId;

            existing.WarehouseId =
                packagingInventory.WarehouseId;

            existing.BottleStock =
                packagingInventory.BottleStock;

            existing.BottleReserved =
                packagingInventory.BottleReserved;

            existing.LabelStock =
                packagingInventory.LabelStock;

            existing.LabelReserved =
                packagingInventory.LabelReserved;

            existing.Status =
                packagingInventory.Status;

            existing.UpdatedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        // =====================================================
        // SOFT DELETE
        // =====================================================

        public async Task<bool> DeleteAsync(int id)
        {
            var packagingInventory =
                await _context.PackagingInventories
                    .FindAsync(id);

            if (packagingInventory == null)
                return false;

            if (!packagingInventory.Status)
                return false;

            // -------------------------------------------------
            // Warehouse isolation
            // -------------------------------------------------

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                if (packagingInventory.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return false;
            }

            // -------------------------------------------------
            // Soft delete
            // -------------------------------------------------

            packagingInventory.Status = false;

            packagingInventory.UpdatedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}