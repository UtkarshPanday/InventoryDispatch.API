using System.ComponentModel.DataAnnotations;

namespace InventoryDispatch.API.DTOs.Inventory
{
    public class StockOutDto
    {
        [Required]
        public int SkuId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        // Admin ke liye warehouse select karne ke liye.
        // Non-admin user ke liye backend JWT se warehouse use karega.
        public int? WarehouseId { get; set; }

        // Agar stock-out kisi specific channel se related hai
        // to ChannelId diya ja sakta hai.
        // Warehouse-level stock-out ke liye null ho sakta hai.
        public int? ChannelId { get; set; }

        [Required]
        public string Source { get; set; } = string.Empty;

        public string? Reason { get; set; }

        public string? ReferenceNo { get; set; }

        public string? Remarks { get; set; }
    }
}