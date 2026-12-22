namespace InventoryDispatch.API.DTOs.Dashboard
{
    public class LowStockDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int SkuId { get; set; }

        public string SkuCode { get; set; } = string.Empty;

        public string Packing { get; set; } = string.Empty;

        public int CurrentStock { get; set; }

        public int MinimumStock { get; set; }

        public int ReorderLevel { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}