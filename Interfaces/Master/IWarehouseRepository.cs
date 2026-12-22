using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Interfaces.Master
{
    public interface IWarehouseRepository
    {
        Task<List<Warehouse>> GetAllAsync();

        Task<Warehouse?> GetByIdAsync(int id);

        Task<Warehouse> CreateAsync(Warehouse warehouse);

        Task<Warehouse?> UpdateAsync(Warehouse warehouse);

        Task<bool> DeleteAsync(int id);

        Task<bool> ExistsByCodeAsync(string code, int? excludeId = null);
    }
}