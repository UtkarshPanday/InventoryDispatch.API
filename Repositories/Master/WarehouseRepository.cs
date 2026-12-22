using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Master;
using InventoryDispatch.API.Models.Master;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Master
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly ApplicationDbContext _context;

        public WarehouseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Warehouse>> GetAllAsync()
        {
            return await _context.Warehouses
                .Where(x => x.Status)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<Warehouse?> GetByIdAsync(int id)
        {
            return await _context.Warehouses
                .FirstOrDefaultAsync(x => x.Id == id && x.Status);
        }

        public async Task<Warehouse> CreateAsync(Warehouse warehouse)
        {
            var exists = await _context.Warehouses
                .AnyAsync(x => x.Code == warehouse.Code);

            if (exists)
                throw new InvalidOperationException(
                    "Warehouse code already exists.");

            warehouse.CreatedAt = DateTime.UtcNow;
            warehouse.UpdatedAt = DateTime.UtcNow;

            _context.Warehouses.Add(warehouse);

            await _context.SaveChangesAsync();

            return warehouse;
        }

        public async Task<Warehouse?> UpdateAsync(Warehouse warehouse)
        {
            var existing = await _context.Warehouses
                .FindAsync(warehouse.Id);

            if (existing == null)
                return null;

            var duplicate = await _context.Warehouses
                .AnyAsync(x =>
                    x.Code == warehouse.Code &&
                    x.Id != warehouse.Id);

            if (duplicate)
                throw new InvalidOperationException(
                    "Warehouse code already exists.");

            existing.Name = warehouse.Name;
            existing.Code = warehouse.Code;
            existing.Status = warehouse.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var warehouse = await _context.Warehouses
                .FindAsync(id);

            if (warehouse == null)
                return false;

            _context.Warehouses.Remove(warehouse);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsByCodeAsync(
            string code,
            int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return await _context.Warehouses
                    .AnyAsync(x =>
                        x.Code == code &&
                        x.Id != excludeId.Value);
            }

            return await _context.Warehouses
                .AnyAsync(x => x.Code == code);
        }
    }
}