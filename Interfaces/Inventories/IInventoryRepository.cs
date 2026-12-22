using InventoryDispatch.API.DTOs.Inventory;
using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryModel = InventoryDispatch.API.Models.Inventory.Inventory;


namespace InventoryDispatch.API.Interfaces.Inventories
{
    public interface IInventoryRepository
    {
        Task<List<InventoryModel>> GetAllAsync();

        Task<InventoryModel?> GetByIdAsync(int id);

        Task<InventoryModel> CreateAsync(InventoryModel inventory);

        Task<InventoryModel?> UpdateAsync(InventoryModel inventory);

        Task<bool> DeleteAsync(int id);

        Task<bool> StockInAsync(StockInDto dto);

        Task<bool> StockOutAsync(StockOutDto dto);
    }
}