using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.DTOs.Inventory;

namespace InventoryDispatch.API.Interfaces.Inventory
{
    public interface IChannelSkuMappingRepository
    {
        Task<List<ChannelSkuMappingDto>> GetAllAsync();
        Task<ChannelSkuMappingDto?> GetByIdAsync(int id);
        Task<ChannelSkuMappingDto> CreateAsync(ChannelSkuMappingDto dto);
        Task<bool> UpdateAsync(int id, ChannelSkuMappingDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
