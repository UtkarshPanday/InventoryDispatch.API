using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Master;
using InventoryDispatch.API.Models.Master;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Master
{
    public class ChannelRepository : IChannelRepository
    {
        private readonly ApplicationDbContext _context;

        public ChannelRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Channel>> GetAllAsync()
        {
            return await _context.Channels
                .Where(x => x.Status)
                .Include(x => x.Warehouse)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<Channel?> GetByIdAsync(int id)
        {
            return await _context.Channels
                .Include(x => x.Warehouse)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Status);
        }

        public async Task<Channel> CreateAsync(Channel channel)
        {
            var exists = await _context.Channels
                .AnyAsync(x => x.Code == channel.Code);

            if (exists)
                throw new InvalidOperationException(
                    "Channel code already exists.");

            channel.CreatedAt = DateTime.UtcNow;
            channel.UpdatedAt = DateTime.UtcNow;

            _context.Channels.Add(channel);

            await _context.SaveChangesAsync();

            return channel;
        }

        public async Task<Channel?> UpdateAsync(Channel channel)
        {
            var existing = await _context.Channels
                .FindAsync(channel.Id);

            if (existing == null)
                return null;

            var duplicate = await _context.Channels
                .AnyAsync(x =>
                    x.Code == channel.Code &&
                    x.Id != channel.Id);

            if (duplicate)
                throw new InvalidOperationException(
                    "Channel code already exists.");

            existing.WarehouseId = channel.WarehouseId;
            existing.Name = channel.Name;
            existing.Code = channel.Code;
            existing.Status = channel.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var channel = await _context.Channels
                .FindAsync(id);

            if (channel == null)
                return false;

            _context.Channels.Remove(channel);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsByCodeAsync(
            string code,
            int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return await _context.Channels
                    .AnyAsync(x =>
                        x.Code == code &&
                        x.Id != excludeId.Value);
            }

            return await _context.Channels
                .AnyAsync(x => x.Code == code);
        }
    }
}