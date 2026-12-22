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
    public class StockMovementRepository : IStockMovementRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public StockMovementRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        public async Task<List<StockMovement>> GetAllAsync()
        {
            var query = _context.StockMovements
                .Include(x => x.Warehouse)
                .Include(x => x.Channel)
                .Where(x => x.Status);

            // Non-admin user ko sirf apne warehouse ke
            // stock movements milenge.
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<StockMovement>();

                query = query.Where(x =>
                    x.WarehouseId == _userContext.WarehouseId.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<StockMovement?> GetByIdAsync(int id)
        {
            var query = _context.StockMovements
                .Include(x => x.Warehouse)
                .Include(x => x.Channel)
                .Where(x =>
                    x.Id == id &&
                    x.Status);

            // Non-admin user sirf apne warehouse ka
            // movement dekh sakta hai.
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                query = query.Where(x =>
                    x.WarehouseId == _userContext.WarehouseId.Value);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<StockMovement> CreateAsync(
            StockMovement stockMovement)
        {
            int warehouseId;

            // Admin request se warehouse select karega.
            if (_userContext.IsAdmin)
            {
                if (!stockMovement.WarehouseId.HasValue)
                {
                    throw new InvalidOperationException(
                        "WarehouseId is required for Admin.");
                }

                warehouseId =
                    stockMovement.WarehouseId.Value;
            }
            else
            {
                // Non-admin ke liye warehouse JWT se aayega.
                if (!_userContext.WarehouseId.HasValue)
                {
                    throw new UnauthorizedAccessException(
                        "User is not assigned to a warehouse.");
                }

                warehouseId =
                    _userContext.WarehouseId.Value;

                // Request me jo warehouse diya ho,
                // usko trust nahi karna.
                stockMovement.WarehouseId = warehouseId;
            }

            // Warehouse exist aur active hai ya nahi.
            var validWarehouse =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == warehouseId &&
                    x.Status);

            if (!validWarehouse)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // Agar ChannelId diya gaya hai,
            // to channel selected warehouse ka hi hona chahiye.
            if (stockMovement.ChannelId.HasValue)
            {
                var validChannel =
                    await _context.Channels.AnyAsync(x =>
                        x.Id == stockMovement.ChannelId.Value &&
                        x.WarehouseId == warehouseId &&
                        x.Status);

                if (!validChannel)
                {
                    throw new InvalidOperationException(
                        "Selected channel does not belong to the selected warehouse.");
                }
            }

            // SKU exist aur active hai ya nahi.
            var validSku =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == stockMovement.SkuId &&
                    x.Status);

            if (!validSku)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            stockMovement.CreatedAt = DateTime.UtcNow;
            stockMovement.UpdatedAt = DateTime.UtcNow;

            _context.StockMovements.Add(stockMovement);

            await _context.SaveChangesAsync();

            return stockMovement;
        }

        public async Task<StockMovement?> UpdateAsync(
            StockMovement stockMovement)
        {
            var existing =
                await _context.StockMovements
                    .FindAsync(stockMovement.Id);

            if (existing == null)
                return null;

            int warehouseId;

            // Non-admin sirf apne warehouse ka movement
            // update kar sakta hai.
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return null;

                if (existing.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return null;

                warehouseId =
                    _userContext.WarehouseId.Value;

                // Non-admin request me doosra warehouse diya ho
                // to JWT wala warehouse hi use hoga.
                stockMovement.WarehouseId = warehouseId;
            }
            else
            {
                if (!stockMovement.WarehouseId.HasValue)
                {
                    throw new InvalidOperationException(
                        "WarehouseId is required for Admin.");
                }

                warehouseId =
                    stockMovement.WarehouseId.Value;
            }

            // Warehouse validation.
            var validWarehouse =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == warehouseId &&
                    x.Status);

            if (!validWarehouse)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // Channel validation.
            if (stockMovement.ChannelId.HasValue)
            {
                var validChannel =
                    await _context.Channels.AnyAsync(x =>
                        x.Id == stockMovement.ChannelId.Value &&
                        x.WarehouseId == warehouseId &&
                        x.Status);

                if (!validChannel)
                {
                    throw new InvalidOperationException(
                        "Selected channel does not belong to the selected warehouse.");
                }
            }

            // SKU validation.
            var validSku =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == stockMovement.SkuId &&
                    x.Status);

            if (!validSku)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            existing.SkuId = stockMovement.SkuId;
            existing.WarehouseId = warehouseId;
            existing.ChannelId = stockMovement.ChannelId;
            existing.MovementType = stockMovement.MovementType;
            existing.Quantity = stockMovement.Quantity;
            existing.Source = stockMovement.Source;
            existing.Reason = stockMovement.Reason;
            existing.ReferenceNo = stockMovement.ReferenceNo;
            existing.Remarks = stockMovement.Remarks;
            existing.Status = stockMovement.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movement =
                await _context.StockMovements
                    .FindAsync(id);

            if (movement == null)
                return false;

            // Non-admin doosre warehouse ka movement
            // delete nahi kar sakta.
            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                if (movement.WarehouseId !=
                    _userContext.WarehouseId.Value)
                    return false;
            }

            _context.StockMovements.Remove(movement);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}