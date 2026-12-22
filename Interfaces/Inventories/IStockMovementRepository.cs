using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Interfaces.Inventory
{
    public interface IStockMovementRepository
    {
        Task<List<StockMovement>> GetAllAsync();

        Task<StockMovement?> GetByIdAsync(int id);

        Task<StockMovement> CreateAsync(StockMovement stockMovement);

        Task<StockMovement?> UpdateAsync(StockMovement stockMovement);

        Task<bool> DeleteAsync(int id);
    }
}