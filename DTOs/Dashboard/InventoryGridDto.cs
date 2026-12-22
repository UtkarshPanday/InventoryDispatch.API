namespace InventoryDispatch.API.DTOs.Dashboard
{
    public class InventoryGridDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string SkuCode { get; set; } = string.Empty;

        public string Packing { get; set; } = string.Empty;

        public int CurrentStock { get; set; }

        public int WebsiteReserved { get; set; }

        public int BighatReserved { get; set; }

        public int AgriBegriReserved { get; set; }

        public int EssentialBioScienceReserved { get; set; }

        public int TotalReservedStock { get; set; }

        public int AvailableStock { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}