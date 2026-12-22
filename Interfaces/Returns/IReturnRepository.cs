using InventoryDispatch.API.DTOs.Returns;

namespace InventoryDispatch.API.Interfaces.Returns
{
    public interface IReturnRepository
    {
        Task<List<ReturnDto>> GetAllAsync();

        Task<ReturnDto?> GetByIdAsync(int id);

        Task<ReturnDto> CreateAsync(ReturnDto dto);

        Task<bool> UpdateAsync(int id, ReturnDto dto);

        Task<bool> DeleteAsync(int id);
    }
}