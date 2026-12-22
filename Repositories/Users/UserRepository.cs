using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Users;
using InventoryDispatch.API.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<User> CreateAsync(User user)
        { 
            if (string.IsNullOrWhiteSpace(user.EmployeeId))
            {
                throw new InvalidOperationException(
                    "Employee ID is required.");
            }

            var employeeIdExists =
                await _context.Users.AnyAsync(x =>
                    x.EmployeeId == user.EmployeeId);

            if (employeeIdExists)
            {
                throw new InvalidOperationException(
                    "Employee ID already exists.");
            }

            var roleExists =
                await _context.Roles.AnyAsync(x =>
                    x.Id == user.RoleId &&
                    x.Status);

            if (!roleExists)
            {
                throw new InvalidOperationException(
                    "Selected role does not exist or is inactive.");
            }

            if (user.WarehouseId.HasValue)
            {
                var warehouseExists =
                    await _context.Warehouses.AnyAsync(x =>
                        x.Id == user.WarehouseId.Value &&
                        x.Status);

                if (!warehouseExists)
                {
                    throw new InvalidOperationException(
                        "Selected warehouse does not exist or is inactive.");
                }
            }

            user.CreatedAt = DateTime.UtcNow;

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User?> UpdateAsync(User user)
        {
            var existing =
                await _context.Users.FindAsync(user.Id);

            if (existing == null)
                return null;

            if (string.IsNullOrWhiteSpace(user.EmployeeId))
            {
                throw new InvalidOperationException(
                    "Employee ID is required.");
            }

            var employeeIdExists =
                await _context.Users.AnyAsync(x =>
                    x.EmployeeId == user.EmployeeId &&
                    x.Id != user.Id);

            if (employeeIdExists)
            {
                throw new InvalidOperationException(
                    "Employee ID already exists.");
            }

            var roleExists =
                await _context.Roles.AnyAsync(x =>
                    x.Id == user.RoleId &&
                    x.Status);

            if (!roleExists)
            {
                throw new InvalidOperationException(
                    "Selected role does not exist or is inactive.");
            }

            if (user.WarehouseId.HasValue)
            {
                var warehouseExists =
                    await _context.Warehouses.AnyAsync(x =>
                        x.Id == user.WarehouseId.Value &&
                        x.Status);

                if (!warehouseExists)
                {
                    throw new InvalidOperationException(
                        "Selected warehouse does not exist or is inactive.");
                }
            }

            existing.RoleId = user.RoleId;
            existing.EmployeeId = user.EmployeeId;
            existing.FullName = user.FullName;
            existing.Password = user.Password;
            existing.Status = user.Status;
            existing.WarehouseId = user.WarehouseId;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user =
                await _context.Users.FindAsync(id);

            if (user == null)
                return false;

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();
              
            return true;
        }

        public async Task<User?> GetByEmployeeIdAsync(
            string employeeId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u =>
                    u.EmployeeId == employeeId);
        }
    }
}