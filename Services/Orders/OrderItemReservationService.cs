using InventoryDispatch.API.DTOs.Orders;
using InventoryDispatch.API.Interfaces.Orders;

namespace InventoryDispatch.API.Services.Orders
{
    public class OrderItemReservationService
        : IOrderItemReservationService
    {
        private readonly IOrderItemReservationRepository _repository;

        public OrderItemReservationService(
            IOrderItemReservationRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<OrderItemReservationDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<OrderItemReservationDto?> GetByIdAsync(
            int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}