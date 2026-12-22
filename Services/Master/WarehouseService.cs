using InventoryDispatch.API.Interfaces.Master;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Services.Master
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _warehouseRepository;

        public WarehouseService(
            IWarehouseRepository warehouseRepository)
        {
            _warehouseRepository = warehouseRepository;
        }

        public async Task<List<Warehouse>> GetAllAsync()
        {
            return await _warehouseRepository.GetAllAsync();
        }

        public async Task<Warehouse?> GetByIdAsync(int id)
        {
            return await _warehouseRepository.GetByIdAsync(id);
        }

        public async Task<Warehouse> CreateAsync(Warehouse warehouse)
        {
            return await _warehouseRepository.CreateAsync(warehouse);
        }

        public async Task<Warehouse?> UpdateAsync(
            Warehouse warehouse)
        {
            return await _warehouseRepository.UpdateAsync(warehouse);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _warehouseRepository.DeleteAsync(id);
        }
    }
}