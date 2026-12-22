using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Services.Inventory
{
    public class PackagingInventoryService : IPackagingInventoryService
    {
        private readonly IPackagingInventoryRepository _packagingInventoryRepository;

        public PackagingInventoryService(IPackagingInventoryRepository packagingInventoryRepository)
        {
            _packagingInventoryRepository = packagingInventoryRepository;
        }

        public async Task<List<PackagingInventory>> GetAllAsync()
        {
            return await _packagingInventoryRepository.GetAllAsync();
        }

        public async Task<PackagingInventory?> GetByIdAsync(int id)
        {
            return await _packagingInventoryRepository.GetByIdAsync(id);
        }

        public async Task<PackagingInventory> CreateAsync(PackagingInventory packagingInventory)
        {
            return await _packagingInventoryRepository.CreateAsync(packagingInventory);
        }

        public async Task<PackagingInventory?> UpdateAsync(PackagingInventory packagingInventory)
        {
            return await _packagingInventoryRepository.UpdateAsync(packagingInventory);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _packagingInventoryRepository.DeleteAsync(id);
        }
    }
}