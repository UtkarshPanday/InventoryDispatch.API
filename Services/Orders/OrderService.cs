using InventoryDispatch.API.DTOs.Orders;
using InventoryDispatch.API.Interfaces.Orders;

namespace InventoryDispatch.API.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(
            IOrderRepository repository)
        {
            _repository = repository;
        }

        // =========================================================
        // GET ALL
        // =========================================================

        public async Task<List<OrderDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // =========================================================
        // GET BY ID
        // =========================================================

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // =========================================================
        // CREATE
        // =========================================================

        public async Task<OrderDto> CreateAsync(
            OrderDto dto)
        {
            return await _repository.CreateAsync(dto);
        }

        // =========================================================
        // UPDATE
        // =========================================================

        public async Task<bool> UpdateAsync(
            int id,
            OrderDto dto)
        {
            return await _repository.UpdateAsync(id, dto);
        }

        // =========================================================
        // DELETE
        // =========================================================

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}