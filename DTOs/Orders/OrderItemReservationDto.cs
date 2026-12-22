namespace InventoryDispatch.API.DTOs.Orders
{
    public class OrderItemReservationDto
    {
        public int Id { get; set; }

        public int OrderItemId { get; set; }

        public int SkuId { get; set; }

        public int WarehouseId { get; set; }

        public int ChannelId { get; set; }

        public int ReservedQuantity { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}