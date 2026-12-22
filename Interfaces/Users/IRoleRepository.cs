using InventoryDispatch.API.Models.Users;

namespace InventoryDispatch.API.Interfaces.Users
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllAsync();

        Task<Role?> GetByIdAsync(int id);

        Task<Role> CreateAsync(Role role);

        Task<Role?> UpdateAsync(Role role);

        Task<bool> DeleteAsync(int id);
    }
}