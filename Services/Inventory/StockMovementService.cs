// Which file would you like to paste this into?
using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Services.Inventory
{
    public class StockMovementService : IStockMovementService
    {
        private readonly IStockMovementRepository _stockMovementRepository;

        public StockMovementService(IStockMovementRepository stockMovementRepository)
        {
            _stockMovementRepository = stockMovementRepository;
        }

        public async Task<List<StockMovement>> GetAllAsync()
        {
            return await _stockMovementRepository.GetAllAsync();
        }

        public async Task<StockMovement?> GetByIdAsync(int id)
        {
            return await _stockMovementRepository.GetByIdAsync(id);
        }

        public async Task<StockMovement> CreateAsync(StockMovement stockMovement)
        {
            return await _stockMovementRepository.CreateAsync(stockMovement);
        }

        public async Task<StockMovement?> UpdateAsync(StockMovement stockMovement)
        {
            return await _stockMovementRepository.UpdateAsync(stockMovement);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _stockMovementRepository.DeleteAsync(id);
        }
    }
}