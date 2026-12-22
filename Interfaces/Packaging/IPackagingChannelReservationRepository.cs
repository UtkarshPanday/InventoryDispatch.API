using InventoryDispatch.API.DTOs.Packaging;

namespace InventoryDispatch.API.Interfaces.Packaging
{
    public interface IPackagingChannelReservationRepository
    {
        Task<List<PackagingChannelReservationDto>> GetAllAsync();

        Task<PackagingChannelReservationDto?> GetByIdAsync(int id);

        Task<PackagingChannelReservationDto> CreateAsync(
            PackagingChannelReservationDto dto);

        Task<bool> UpdateAsync(
            int id,
            PackagingChannelReservationDto dto);

        Task<bool> DeleteAsync(int id);
    }
}