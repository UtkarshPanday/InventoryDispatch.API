using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Interfaces.Inventory
{
    public interface IPackagingInventoryRepository
    {
        Task<List<PackagingInventory>> GetAllAsync();

        Task<PackagingInventory?> GetByIdAsync(int id);

        Task<PackagingInventory> CreateAsync(PackagingInventory packagingInventory);

        Task<PackagingInventory?> UpdateAsync(PackagingInventory packagingInventory);

        Task<bool> DeleteAsync(int id);
    }
}