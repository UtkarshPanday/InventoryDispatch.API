using InventoryDispatch.API.DTOs.Packaging;
using InventoryDispatch.API.Interfaces.Packaging;

namespace InventoryDispatch.API.Services.Packaging
{
    public class PackagingChannelReservationService
        : IPackagingChannelReservationService
    {
        private readonly IPackagingChannelReservationRepository _repository;

        public PackagingChannelReservationService(
            IPackagingChannelReservationRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<PackagingChannelReservationDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PackagingChannelReservationDto?> GetByIdAsync(
            int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<PackagingChannelReservationDto> CreateAsync(
            PackagingChannelReservationDto dto)
        {
            return await _repository.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(
            int id,
            PackagingChannelReservationDto dto)
        {
            return await _repository.UpdateAsync(id, dto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}