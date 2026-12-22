using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Returns;
using InventoryDispatch.API.Models.Returns;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Returns
{
    public class ReturnReasonRepository : IReturnReasonRepository
    {
        private readonly ApplicationDbContext _context;

        public ReturnReasonRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReturnReason>> GetAllAsync()
        {
            return await _context.ReturnReasons
                .Where(x => x.Status)
                .OrderBy(x => x.ReasonName)
                .ToListAsync();
        }

        public async Task<ReturnReason?> GetByIdAsync(int id)
        {
            return await _context.ReturnReasons
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ReturnReason> CreateAsync(
            ReturnReason returnReason)
        {
            returnReason.CreatedAt = DateTime.UtcNow;
            returnReason.UpdatedAt = DateTime.UtcNow;
            returnReason.Status = true;

            _context.ReturnReasons.Add(returnReason);

            await _context.SaveChangesAsync();

            return returnReason;
        }

        public async Task<ReturnReason?> UpdateAsync(
            ReturnReason returnReason)
        {
            var existing =
                await _context.ReturnReasons
                    .FirstOrDefaultAsync(x =>
                        x.Id == returnReason.Id);

            if (existing is null)
                return null;

            existing.ReasonName =
                returnReason.ReasonName;

            existing.Status =
                returnReason.Status;

            existing.UpdatedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing =
                await _context.ReturnReasons
                    .FirstOrDefaultAsync(x =>
                        x.Id == id);

            if (existing is null)
                return false;

            // Soft delete.
            // Existing history remains safe.
            existing.Status = false;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}