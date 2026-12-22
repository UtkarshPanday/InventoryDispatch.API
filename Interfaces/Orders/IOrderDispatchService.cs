namespace InventoryDispatch.API.Interfaces.Orders
{
    public interface IOrderDispatchService
    {
        Task DispatchOrderAsync(int orderId);
    }
}