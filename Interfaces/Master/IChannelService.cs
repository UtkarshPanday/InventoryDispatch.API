using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Interfaces.Master
{
    public interface IChannelService
    {
        Task<List<Channel>> GetAllAsync();

        Task<Channel?> GetByIdAsync(int id);

        Task<Channel> CreateAsync(Channel channel);

        Task<Channel?> UpdateAsync(Channel channel);

        Task<bool> DeleteAsync(int id);
    }
}