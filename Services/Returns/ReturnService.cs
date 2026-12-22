using InventoryDispatch.API.DTOs.Returns;
using InventoryDispatch.API.Interfaces.Returns;

namespace InventoryDispatch.API.Services.Returns
{
    public class ReturnService : IReturnService
    {
        private readonly IReturnRepository _returnRepository;

        public ReturnService(
            IReturnRepository returnRepository)
        {
            _returnRepository = returnRepository;
        }

        public async Task<List<ReturnDto>> GetAllAsync()
        {
            return await _returnRepository.GetAllAsync();
        }

        public async Task<ReturnDto?> GetByIdAsync(int id)
        {
            return await _returnRepository.GetByIdAsync(id);
        }

        public async Task<ReturnDto> CreateAsync(ReturnDto dto)
        {
            return await _returnRepository.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(
            int id,
            ReturnDto dto)
        {
            return await _returnRepository.UpdateAsync(id, dto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _returnRepository.DeleteAsync(id);
        }
    }
}