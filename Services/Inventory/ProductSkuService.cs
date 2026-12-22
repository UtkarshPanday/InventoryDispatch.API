using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Services.Inventory
{
    public class ProductSkuService : IProductSkuService
    {
        private readonly IProductSkuRepository _productSkuRepository;

        public ProductSkuService(IProductSkuRepository productSkuRepository)
        {
            _productSkuRepository = productSkuRepository;
        }

        public async Task<List<ProductSku>> GetAllAsync()
        {
            return await _productSkuRepository.GetAllAsync();
        }

        public async Task<ProductSku?> GetByIdAsync(int id)
        {
            return await _productSkuRepository.GetByIdAsync(id);
        }

        public async Task<ProductSku> CreateAsync(ProductSku productSku)
        {
            return await _productSkuRepository.CreateAsync(productSku);
        }

        public async Task<ProductSku?> UpdateAsync(ProductSku productSku)
        {
            return await _productSkuRepository.UpdateAsync(productSku);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _productSkuRepository.DeleteAsync(id);
        }

        public async Task<string> GenerateNextSkuCodeAsync()
        {
            return await _productSkuRepository.GenerateNextSkuCodeAsync();
        }
    }
}
