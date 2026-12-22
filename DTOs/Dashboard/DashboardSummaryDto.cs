namespace InventoryDispatch.API.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalProducts { get; set; }

        public int TotalCategories { get; set; }

        public int TotalCurrentStock { get; set; }

        public int TotalReservedStock { get; set; }

        public int TotalAvailableStock { get; set; }

        public int LowStockItems { get; set; }

        public int OutOfStockItems { get; set; }
    }
}