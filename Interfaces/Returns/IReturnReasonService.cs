using InventoryDispatch.API.Models.Returns;

namespace InventoryDispatch.API.Interfaces.Returns
{
    public interface IReturnReasonService
    {
        Task<List<ReturnReason>> GetAllAsync();

        Task<ReturnReason?> GetByIdAsync(int id);

        Task<ReturnReason> CreateAsync(
            ReturnReason returnReason);

        Task<ReturnReason?> UpdateAsync(
            ReturnReason returnReason);

        Task<bool> DeleteAsync(int id);
    }
}