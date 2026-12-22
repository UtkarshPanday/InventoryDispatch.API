using InventoryDispatch.API.DTOs.Dashboard;

namespace InventoryDispatch.API.Interfaces.Dashboard
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();

        Task<List<InventoryGridDto>> GetInventoryGridAsync();

        Task<List<LowStockDto>> GetLowStockItemsAsync();
    }
}