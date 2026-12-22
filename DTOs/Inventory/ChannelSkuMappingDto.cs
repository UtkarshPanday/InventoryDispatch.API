using System;

namespace InventoryDispatch.API.DTOs.Inventory
{
    public class ChannelSkuMappingDto
    {
        public int Id { get; set; }
        public int SkuId { get; set; }
        public int WarehouseId { get; set; }
        public int ChannelId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SkuCode { get; set; } = string.Empty;
        public string Packing { get; set; } = string.Empty;
        public decimal PackingSize { get; set; }
        public string PackingUnit { get; set; } = string.Empty;
        public string ReferenceId { get; set; } = string.Empty;
        public string? Barcode { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public string ChannelName { get; set; } = string.Empty;
        public bool Status { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
