namespace InventoryDispatch.API.DTOs.Returns
{
    public class ReturnDto
    {
        public int Id { get; set; }

        public int SkuId { get; set; }

        public int WarehouseId { get; set; }

        public int ChannelId { get; set; }

        public int Quantity { get; set; }

        public int ReturnReasonId { get; set; }

        public string? CustomerName { get; set; }

        public string? OrderReference { get; set; }

        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool Status { get; set; }
    }
}