using InventoryDispatch.API.DTOs.Dashboard;
using InventoryDispatch.API.Interfaces.Dashboard;

namespace InventoryDispatch.API.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(
            IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            return await _dashboardRepository
                .GetDashboardSummaryAsync();
        }

        public async Task<List<InventoryGridDto>> GetInventoryGridAsync()
        {
            return await _dashboardRepository
                .GetInventoryGridAsync();
        }

        public async Task<List<LowStockDto>> GetLowStockItemsAsync()
        {
            return await _dashboardRepository
                .GetLowStockItemsAsync();
        }
    }
}