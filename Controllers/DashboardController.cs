using InventoryDispatch.API.DTOs.Dashboard;
using InventoryDispatch.API.Interfaces.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(
            IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            DashboardSummaryDto data =
                await _dashboardService
                    .GetDashboardSummaryAsync();

            return Ok(data);
        }

        [HttpGet("inventory-grid")]
        public async Task<IActionResult> GetInventoryGrid()
        {
            List<InventoryGridDto> data =
                await _dashboardService
                    .GetInventoryGridAsync();

            return Ok(data);
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockItems()
        {
            List<LowStockDto> data =
                await _dashboardService
                    .GetLowStockItemsAsync();

            return Ok(data);
        }
    }
}