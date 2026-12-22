using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Interfaces.Products
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<Product> CreateAsync(Product product);

        Task<Product?> UpdateAsync(Product product);

        Task<bool> DeleteAsync(int id);

        Task<string> GenerateNextProductCodeAsync();
    }
}