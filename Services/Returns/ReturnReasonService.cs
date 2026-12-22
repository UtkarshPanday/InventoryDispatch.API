using InventoryDispatch.API.Interfaces.Returns;
using InventoryDispatch.API.Models.Returns;

namespace InventoryDispatch.API.Services.Returns
{
    public class ReturnReasonService : IReturnReasonService
    {
        private readonly IReturnReasonRepository _returnReasonRepository;

        public ReturnReasonService(
            IReturnReasonRepository returnReasonRepository)
        {
            _returnReasonRepository = returnReasonRepository;
        }

        public async Task<List<ReturnReason>> GetAllAsync()
        {
            return await _returnReasonRepository
                .GetAllAsync();
        }

        public async Task<ReturnReason?> GetByIdAsync(int id)
        {
            return await _returnReasonRepository
                .GetByIdAsync(id);
        }

        public async Task<ReturnReason> CreateAsync(
            ReturnReason returnReason)
        {
            return await _returnReasonRepository
                .CreateAsync(returnReason);
        }

        public async Task<ReturnReason?> UpdateAsync(
            ReturnReason returnReason)
        {
            return await _returnReasonRepository
                .UpdateAsync(returnReason);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _returnReasonRepository
                .DeleteAsync(id);
        }
    }
}