namespace InventoryDispatch.API.Interfaces.Orders
{
    public interface IOrderCompletionService
    {
        Task CompleteOrderAsync(int orderId);
    }
}