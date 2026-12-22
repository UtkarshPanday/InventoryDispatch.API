using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Interfaces.Inventory
{
    public interface IProductSkuRepository
    {
        Task<List<ProductSku>> GetAllAsync();

        Task<ProductSku?> GetByIdAsync(int id);

        Task<ProductSku> CreateAsync(ProductSku productSku);

        Task<ProductSku?> UpdateAsync(ProductSku productSku);

        Task<bool> DeleteAsync(int id);

        Task<string> GenerateNextSkuCodeAsync();
    }
}
