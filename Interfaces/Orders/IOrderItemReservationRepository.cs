using InventoryDispatch.API.DTOs.Orders;

namespace InventoryDispatch.API.Interfaces.Orders
{
    public interface IOrderItemReservationRepository
    {
        Task<List<OrderItemReservationDto>> GetAllAsync();

        Task<OrderItemReservationDto?> GetByIdAsync(int id);
    }
}