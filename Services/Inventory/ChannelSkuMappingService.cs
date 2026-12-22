using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.DTOs.Inventory;
using InventoryDispatch.API.Interfaces.Inventory;

namespace InventoryDispatch.API.Services.Inventory
{
    public class ChannelSkuMappingService : IChannelSkuMappingService
    {
        private readonly IChannelSkuMappingRepository _repository;

        public ChannelSkuMappingService(IChannelSkuMappingRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ChannelSkuMappingDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<ChannelSkuMappingDto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<ChannelSkuMappingDto> CreateAsync(ChannelSkuMappingDto dto)
        {
            return await _repository.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(int id, ChannelSkuMappingDto dto)
        {
            return await _repository.UpdateAsync(id, dto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
