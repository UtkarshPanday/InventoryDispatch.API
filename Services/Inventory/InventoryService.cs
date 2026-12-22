using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.DTOs.Inventory;
using InventoryDispatch.API.Interfaces.Inventories;
using InventoryDispatch.API.Interfaces.Inventory;

using InventoryModel = InventoryDispatch.API.Models.Inventory.Inventory;

namespace InventoryDispatch.API.Services.Inventory
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryService(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public async Task<List<InventoryModel>> GetAllAsync()
        {
            return await _inventoryRepository.GetAllAsync();
        }

        public async Task<InventoryModel?> GetByIdAsync(int id)
        {
            return await _inventoryRepository.GetByIdAsync(id);
        }

        public async Task<InventoryModel> CreateAsync(InventoryModel inventory)
        {
            return await _inventoryRepository.CreateAsync(inventory);
        }

        public async Task<InventoryModel?> UpdateAsync(InventoryModel inventory)
        {
            return await _inventoryRepository.UpdateAsync(inventory);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _inventoryRepository.DeleteAsync(id);
        }

        public async Task<bool> StockInAsync(StockInDto dto)
        {
            return await _inventoryRepository.StockInAsync(dto);
        }

        public async Task<bool> StockOutAsync(StockOutDto dto)
        {
            return await _inventoryRepository.StockOutAsync(dto);
        }
    }
}