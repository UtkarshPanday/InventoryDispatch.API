using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Users;
using InventoryDispatch.API.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Users
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllAsync()
        {
            return await _context.Roles
                .Where(x => x.Status)
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.Status);
        }

        public async Task<Role> CreateAsync(Role role)
        {
            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                throw new InvalidOperationException(
                    "Role name is required.");
            }

            var roleNameExists =
                await _context.Roles.AnyAsync(x =>
                    x.RoleName == role.RoleName.Trim());

            if (roleNameExists)
            {
                throw new InvalidOperationException(
                    "Role name already exists.");
            }

            role.CreatedAt = DateTime.UtcNow;
            role.RoleName = role.RoleName.Trim();

            _context.Roles.Add(role);

            await _context.SaveChangesAsync();

            return role;
        }

        public async Task<Role?> UpdateAsync(Role role)
        {
            var existing =
                await _context.Roles.FindAsync(role.Id);

            if (existing == null)
                return null;

            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                throw new InvalidOperationException(
                    "Role name is required.");
            }

            var roleNameExists =
                await _context.Roles.AnyAsync(x =>
                    x.Id != role.Id &&
                    x.RoleName == role.RoleName.Trim());

            if (roleNameExists)
            {
                throw new InvalidOperationException(
                    "Role name already exists.");
            }

            existing.RoleName =
                role.RoleName.Trim();

            existing.Description =
                role.Description;

            existing.Status =
                role.Status;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var role =
                await _context.Roles.FindAsync(id);

            if (role == null)
                return false;

            if (!role.Status)
                return false;

            role.Status = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}