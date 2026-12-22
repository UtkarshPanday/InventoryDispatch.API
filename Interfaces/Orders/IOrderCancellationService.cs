namespace InventoryDispatch.API.Interfaces.Orders
{
    public interface IOrderCancellationService
    {
        Task CancelOrderAsync(int orderId);
    }
}