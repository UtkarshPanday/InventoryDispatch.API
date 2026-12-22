using InventoryDispatch.API.DTOs.Orders;

namespace InventoryDispatch.API.Interfaces.Orders
{
    public interface IOrderRepository
    {
        Task<List<OrderDto>> GetAllAsync();

        Task<OrderDto?> GetByIdAsync(int id);

        Task<OrderDto> CreateAsync(OrderDto dto);

        Task<bool> UpdateAsync(
            int id,
            OrderDto dto);

        Task<bool> DeleteAsync(int id);
    }
}