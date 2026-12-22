using InventoryDispatch.API.Interfaces.Master;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Services.Master
{
    public class ChannelService : IChannelService
    {
        private readonly IChannelRepository _channelRepository;
        private readonly IWarehouseRepository _warehouseRepository;

        public ChannelService(
            IChannelRepository channelRepository,
            IWarehouseRepository warehouseRepository)
        {
            _channelRepository = channelRepository;
            _warehouseRepository = warehouseRepository;
        }

        public async Task<List<Channel>> GetAllAsync()
        {
            return await _channelRepository.GetAllAsync();
        }

        public async Task<Channel?> GetByIdAsync(int id)
        {
            return await _channelRepository.GetByIdAsync(id);
        }

        public async Task<Channel> CreateAsync(Channel channel)
        {
            var warehouse =
                await _warehouseRepository.GetByIdAsync(
                    channel.WarehouseId);

            if (warehouse == null)
                throw new InvalidOperationException(
                    "Warehouse does not exist.");

            return await _channelRepository.CreateAsync(channel);
        }

        public async Task<Channel?> UpdateAsync(Channel channel)
        {
            var warehouse =
                await _warehouseRepository.GetByIdAsync(
                    channel.WarehouseId);

            if (warehouse == null)
                throw new InvalidOperationException(
                    "Warehouse does not exist.");

            // IMPORTANT:
            // Use _channelRepository, not _channel_repository
            return await _channelRepository.UpdateAsync(channel);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _channelRepository.DeleteAsync(id);
        }
    }
}