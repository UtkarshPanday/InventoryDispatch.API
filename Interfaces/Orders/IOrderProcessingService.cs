namespace InventoryDispatch.API.Interfaces.Orders
{
    public interface IOrderProcessingService
    {
        Task ProcessOrderAsync(int orderId);
    }
}