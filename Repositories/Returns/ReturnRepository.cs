using InventoryDispatch.API.Data;
using InventoryDispatch.API.DTOs.Returns;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Returns;
using InventoryDispatch.API.Models.Inventory;
using InventoryDispatch.API.Models.Returns;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Returns
{
    public class ReturnRepository : IReturnRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public ReturnRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        public async Task<List<ReturnDto>> GetAllAsync()
        {
            var query = _context.Returns
                .Include(x => x.ProductSku)
                    .ThenInclude(x => x!.Product)
                .Include(x => x.Warehouse)
                .Include(x => x.Channel)
                .Include(x => x.ReturnReason)
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return new List<ReturnDto>();

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new ReturnDto
                {
                    Id = x.Id,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    Quantity = x.Quantity,
                    ReturnReasonId = x.ReturnReasonId,
                    CustomerName = x.CustomerName,
                    OrderReference = x.OrderReference,
                    Remarks = x.Remarks,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    Status = x.Status
                })
                .ToListAsync();
        }

        public async Task<ReturnDto?> GetByIdAsync(int id)
        {
            var query = _context.Returns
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
                .Select(x => new ReturnDto
                {
                    Id = x.Id,
                    SkuId = x.SkuId,
                    WarehouseId = x.WarehouseId,
                    ChannelId = x.ChannelId,
                    Quantity = x.Quantity,
                    ReturnReasonId = x.ReturnReasonId,
                    CustomerName = x.CustomerName,
                    OrderReference = x.OrderReference,
                    Remarks = x.Remarks,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    Status = x.Status
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ReturnDto> CreateAsync(ReturnDto dto)
        {
            if (dto.Quantity <= 0)
            {
                throw new InvalidOperationException(
                    "Return quantity must be greater than zero.");
            }

            int warehouseId;

            // Admin must provide warehouse explicitly.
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

            // Validate warehouse.
            var validWarehouse =
                await _context.Warehouses.AnyAsync(x =>
                    x.Id == warehouseId &&
                    x.Status);

            if (!validWarehouse)
            {
                throw new InvalidOperationException(
                    "Selected warehouse does not exist or is inactive.");
            }

            // Validate channel belongs to warehouse.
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

            // Validate SKU.
            var validSku =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == dto.SkuId &&
                    x.Status);

            if (!validSku)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            // Validate return reason.
            var validReason =
                await _context.ReturnReasons.AnyAsync(x =>
                    x.Id == dto.ReturnReasonId &&
                    x.Status);

            if (!validReason)
            {
                throw new InvalidOperationException(
                    "Selected return reason does not exist or is inactive.");
            }

            // Find inventory for SKU + Warehouse.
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
                    "Inventory record does not exist for the selected SKU and warehouse.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var now = DateTime.UtcNow;

                // Return increases physical stock.
                inventory.CurrentStock += dto.Quantity;
                inventory.LastStockUpdate = now;
                inventory.UpdatedAt = now;

                // First create return record.
                var returnEntity = new Return
                {
                    SkuId = dto.SkuId,
                    WarehouseId = warehouseId,
                    ChannelId = dto.ChannelId,
                    Quantity = dto.Quantity,
                    ReturnReasonId = dto.ReturnReasonId,
                    CustomerName = dto.CustomerName,
                    OrderReference = dto.OrderReference,
                    Remarks = dto.Remarks,
                    CreatedAt = now,
                    UpdatedAt = now,
                    Status = true
                };

                _context.Returns.Add(returnEntity);

                await _context.SaveChangesAsync();

                // Create stock movement after Return ID is generated.
                var stockMovement = new StockMovement
                {
                    SkuId = dto.SkuId,
                    WarehouseId = warehouseId,
                    ChannelId = dto.ChannelId,
                    MovementType = "RETURN",
                    Quantity = dto.Quantity,
                    Source = "RETURN",
                    ReferenceNo = $"RETURN-{returnEntity.Id}",
                    Remarks = dto.Remarks,
                    CreatedAt = now,
                    UpdatedAt = now,
                    Status = true
                };

                _context.StockMovements.Add(stockMovement);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ReturnDto
                {
                    Id = returnEntity.Id,
                    SkuId = returnEntity.SkuId,
                    WarehouseId = returnEntity.WarehouseId,
                    ChannelId = returnEntity.ChannelId,
                    Quantity = returnEntity.Quantity,
                    ReturnReasonId = returnEntity.ReturnReasonId,
                    CustomerName = returnEntity.CustomerName,
                    OrderReference = returnEntity.OrderReference,
                    Remarks = returnEntity.Remarks,
                    CreatedAt = returnEntity.CreatedAt,
                    UpdatedAt = returnEntity.UpdatedAt,
                    Status = returnEntity.Status
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(
            int id,
            ReturnDto dto)
        {
            if (dto.Quantity <= 0)
            {
                throw new InvalidOperationException(
                    "Return quantity must be greater than zero.");
            }

            var query = _context.Returns
                .Where(x =>
                    x.Id == id &&
                    x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            var existing =
                await query.FirstOrDefaultAsync();

            if (existing == null)
                return false;

            int warehouseId = existing.WarehouseId;

            // Non-admin cannot move return to another warehouse.
            if (!_userContext.IsAdmin)
            {
                warehouseId =
                    _userContext.WarehouseId!.Value;
            }
            else
            {
                if (dto.WarehouseId <= 0)
                {
                    throw new InvalidOperationException(
                        "WarehouseId is required for Admin.");
                }

                warehouseId = dto.WarehouseId;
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

            var validSku =
                await _context.ProductSkus.AnyAsync(x =>
                    x.Id == dto.SkuId &&
                    x.Status);

            if (!validSku)
            {
                throw new InvalidOperationException(
                    "Selected SKU does not exist or is inactive.");
            }

            var validReason =
                await _context.ReturnReasons.AnyAsync(x =>
                    x.Id == dto.ReturnReasonId &&
                    x.Status);

            if (!validReason)
            {
                throw new InvalidOperationException(
                    "Selected return reason does not exist or is inactive.");
            }

            var oldInventory =
                await _context.Inventories
                    .Where(x =>
                        x.SkuId == existing.SkuId &&
                        x.WarehouseId == existing.WarehouseId &&
                        x.Status)
                    .FirstOrDefaultAsync();

            if (oldInventory == null)
            {
                throw new InvalidOperationException(
                    "Original inventory record does not exist.");
            }

            var newInventory =
                await _context.Inventories
                    .Where(x =>
                        x.SkuId == dto.SkuId &&
                        x.WarehouseId == warehouseId &&
                        x.Status)
                    .FirstOrDefaultAsync();

            if (newInventory == null)
            {
                throw new InvalidOperationException(
                    "New inventory record does not exist.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var now = DateTime.UtcNow;

                // Remove old return quantity from old inventory.
                oldInventory.CurrentStock -= existing.Quantity;

                if (oldInventory.CurrentStock < 0)
                {
                    throw new InvalidOperationException(
                        "Inventory stock cannot become negative.");
                }

                oldInventory.LastStockUpdate = now;
                oldInventory.UpdatedAt = now;

                // Add new return quantity to new inventory.
                newInventory.CurrentStock += dto.Quantity;
                newInventory.LastStockUpdate = now;
                newInventory.UpdatedAt = now;

                existing.SkuId = dto.SkuId;
                existing.WarehouseId = warehouseId;
                existing.ChannelId = dto.ChannelId;
                existing.Quantity = dto.Quantity;
                existing.ReturnReasonId = dto.ReturnReasonId;
                existing.CustomerName = dto.CustomerName;
                existing.OrderReference = dto.OrderReference;
                existing.Remarks = dto.Remarks;
                existing.UpdatedAt = now;

                // Update corresponding stock movement.
                var stockMovement =
                    await _context.StockMovements
                        .Where(x =>
                            x.ReferenceNo ==
                            $"RETURN-{existing.Id}" &&
                            x.Status)
                        .FirstOrDefaultAsync();

                if (stockMovement != null)
                {
                    stockMovement.SkuId = dto.SkuId;
                    stockMovement.WarehouseId = warehouseId;
                    stockMovement.ChannelId = dto.ChannelId;
                    stockMovement.MovementType = "RETURN";
                    stockMovement.Quantity = dto.Quantity;
                    stockMovement.Source = "RETURN";
                    stockMovement.Remarks = dto.Remarks;
                    stockMovement.UpdatedAt = now;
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

        public async Task<bool> DeleteAsync(int id)
        {
            var query = _context.Returns
                .Where(x =>
                    x.Id == id &&
                    x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                    return false;

                query = query.Where(x =>
                    x.WarehouseId ==
                    _userContext.WarehouseId.Value);
            }

            var existing =
                await query.FirstOrDefaultAsync();

            if (existing == null)
                return false;

            var inventory =
                await _context.Inventories
                    .Where(x =>
                        x.SkuId == existing.SkuId &&
                        x.WarehouseId == existing.WarehouseId &&
                        x.Status)
                    .FirstOrDefaultAsync();

            if (inventory == null)
                return false;

            if (inventory.CurrentStock < existing.Quantity)
            {
                throw new InvalidOperationException(
                    "Return cannot be deleted because inventory stock is insufficient.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var now = DateTime.UtcNow;

                // Reverse the stock that was added by this return.
                inventory.CurrentStock -= existing.Quantity;
                inventory.LastStockUpdate = now;
                inventory.UpdatedAt = now;

                // Soft delete return for traceability.
                existing.Status = false;
                existing.UpdatedAt = now;

                // Soft delete corresponding stock movement.
                var stockMovement =
                    await _context.StockMovements
                        .Where(x =>
                            x.ReferenceNo ==
                            $"RETURN-{existing.Id}" &&
                            x.Status)
                        .FirstOrDefaultAsync();

                if (stockMovement != null)
                {
                    stockMovement.Status = false;
                    stockMovement.UpdatedAt = now;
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
    }
}