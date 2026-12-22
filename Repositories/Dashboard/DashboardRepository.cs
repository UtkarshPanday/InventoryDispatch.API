using InventoryDispatch.API.Data;
using InventoryDispatch.API.DTOs.Dashboard;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Dashboard
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserContextService _userContext;

        public DashboardRepository(
            ApplicationDbContext context,
            IUserContextService userContext)
        {
            _context = context;
            _userContext = userContext;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var inventoryQuery = _context.Inventories
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                {
                    return new DashboardSummaryDto
                    {
                        TotalProducts = 0,
                        TotalCategories = 0,
                        TotalCurrentStock = 0,
                        TotalReservedStock = 0,
                        TotalAvailableStock = 0,
                        LowStockItems = 0,
                        OutOfStockItems = 0
                    };
                }

                inventoryQuery = inventoryQuery
                    .Where(x =>
                        x.WarehouseId ==
                        _userContext.WarehouseId.Value);
            }

            var totalCurrentStock = await inventoryQuery
                .SumAsync(x => x.CurrentStock);

            var inventorySkuIds = await inventoryQuery
                .Select(x => x.SkuId)
                .ToListAsync();

            var reservationQuery =
                _context.PackagingChannelReservations
                    .Where(x =>
                        x.Status &&
                        inventorySkuIds.Contains(x.SkuId));

            if (!_userContext.IsAdmin)
            {
                reservationQuery = reservationQuery
                    .Where(x =>
                        x.WarehouseId ==
                        _userContext.WarehouseId!.Value);
            }

            var totalReservedStock = await reservationQuery
                .SumAsync(x => x.ReservedQuantity);

            var totalAvailableStock =
                totalCurrentStock - totalReservedStock;

            var lowStockItems = await inventoryQuery
                .CountAsync(x =>
                    x.CurrentStock > 0 &&
                    x.CurrentStock <= x.MinimumStock);

            var outOfStockItems = await inventoryQuery
                .CountAsync(x =>
                    x.CurrentStock == 0);

            var productIds = await _context.ProductSkus
                .Where(x => inventorySkuIds.Contains(x.Id))
                .Select(x => x.ProductId)
                .Distinct()
                .ToListAsync();

            var totalProducts = productIds.Count;

            var totalCategories = await _context.Products
                .Where(x => productIds.Contains(x.Id))
                .Select(x => x.CategoryId)
                .Distinct()
                .CountAsync();

            return new DashboardSummaryDto
            {
                TotalProducts = totalProducts,
                TotalCategories = totalCategories,
                TotalCurrentStock = totalCurrentStock,
                TotalReservedStock = totalReservedStock,
                TotalAvailableStock = totalAvailableStock,
                LowStockItems = lowStockItems,
                OutOfStockItems = outOfStockItems
            };
        }

        public async Task<List<InventoryGridDto>> GetInventoryGridAsync()
        {
            var inventoryQuery = _context.Inventories
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                {
                    return new List<InventoryGridDto>();
                }

                inventoryQuery = inventoryQuery
                    .Where(x =>
                        x.WarehouseId ==
                        _userContext.WarehouseId.Value);
            }

            var inventoryData = await (
                from inventory in inventoryQuery

                join sku in _context.ProductSkus
                    on inventory.SkuId equals sku.Id

                join product in _context.Products
                    on sku.ProductId equals product.Id

                select new
                {
                    Inventory = inventory,
                    Sku = sku,
                    Product = product
                })
                .OrderBy(x => x.Product.ProductName)
                .ThenBy(x => x.Sku.PackingSize)
                .ToListAsync();

            var skuIds = inventoryData
                .Select(x => x.Inventory.SkuId)
                .ToList();

            var reservationQuery =
                _context.PackagingChannelReservations
                    .Where(x =>
                        x.Status &&
                        skuIds.Contains(x.SkuId));

            if (!_userContext.IsAdmin)
            {
                reservationQuery = reservationQuery
                    .Where(x =>
                        x.WarehouseId ==
                        _userContext.WarehouseId!.Value);
            }

            var reservations = await reservationQuery
                .Select(x => new
                {
                    x.SkuId,
                    x.ChannelId,
                    x.ReservedQuantity
                })
                .ToListAsync();

            var data = inventoryData
                .Select(x =>
                {
                    var skuReservations = reservations
                        .Where(r =>
                            r.SkuId ==
                            x.Inventory.SkuId);

                    var websiteReserved = skuReservations
                        .Where(r => r.ChannelId == 2)
                        .Sum(r => r.ReservedQuantity);

                    var bighatReserved = skuReservations
                        .Where(r => r.ChannelId == 3)
                        .Sum(r => r.ReservedQuantity);

                    var agriBegriReserved = skuReservations
                        .Where(r => r.ChannelId == 4)
                        .Sum(r => r.ReservedQuantity);

                    var essentialBioScienceReserved =
                        skuReservations
                            .Where(r => r.ChannelId == 5)
                            .Sum(r => r.ReservedQuantity);

                    var totalReserved =
                        websiteReserved +
                        bighatReserved +
                        agriBegriReserved +
                        essentialBioScienceReserved;

                    var availableStock =
                        x.Inventory.CurrentStock -
                        totalReserved;

                    string status;

                    if (x.Inventory.CurrentStock == 0)
                    {
                        status = "Out Of Stock";
                    }
                    else if (
                        x.Inventory.CurrentStock <=
                        x.Inventory.MinimumStock)
                    {
                        status = "Low Stock";
                    }
                    else
                    {
                        status = "Available";
                    }

                    return new InventoryGridDto
                    {
                        ProductId =
                            x.Product.Id,

                        ProductName =
                            x.Product.ProductName,

                        SkuCode =
                            x.Sku.SkuCode,

                        Packing =
                            x.Sku.PackingSize +
                            " " +
                            x.Sku.PackingUnit,

                        CurrentStock =
                            x.Inventory.CurrentStock,

                        WebsiteReserved =
                            websiteReserved,

                        BighatReserved =
                            bighatReserved,

                        AgriBegriReserved =
                            agriBegriReserved,

                        EssentialBioScienceReserved =
                            essentialBioScienceReserved,

                        TotalReservedStock =
                            totalReserved,

                        AvailableStock =
                            availableStock,

                        Status =
                            status
                    };
                })
                .ToList();

            return data;
        }

        public async Task<List<LowStockDto>> GetLowStockItemsAsync()
        {
            var inventoryQuery = _context.Inventories
                .Where(x => x.Status);

            if (!_userContext.IsAdmin)
            {
                if (!_userContext.WarehouseId.HasValue)
                {
                    return new List<LowStockDto>();
                }

                inventoryQuery = inventoryQuery
                    .Where(x =>
                        x.WarehouseId ==
                        _userContext.WarehouseId.Value);
            }

            var data = await (
                from inventory in inventoryQuery

                join sku in _context.ProductSkus
                    on inventory.SkuId equals sku.Id

                join product in _context.Products
                    on sku.ProductId equals product.Id

                where inventory.CurrentStock <= inventory.MinimumStock

                select new LowStockDto
                {
                    ProductId =
                        product.Id,

                    ProductName =
                        product.ProductName,

                    SkuId =
                        sku.Id,

                    SkuCode =
                        sku.SkuCode,

                    Packing =
                        sku.PackingSize +
                        " " +
                        sku.PackingUnit,

                    CurrentStock =
                        inventory.CurrentStock,

                    MinimumStock =
                        inventory.MinimumStock,

                    ReorderLevel =
                        inventory.ReorderLevel,

                    Status =
                        inventory.CurrentStock == 0
                            ? "Out Of Stock"
                            : "Low Stock"
                })
                .OrderBy(x => x.Status)
                .ThenBy(x => x.ProductName)
                .ThenBy(x => x.Packing)
                .ToListAsync();

            return data;
        }
    }
}