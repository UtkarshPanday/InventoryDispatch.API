namespace InventoryDispatch.API.DTOs.Packaging
{
    public class PackagingChannelReservationDto
    {
        public int Id { get; set; }

        public int SkuId { get; set; }

        public int WarehouseId { get; set; }

        public int ChannelId { get; set; }

        public int ReservedQuantity { get; set; }

        public bool Status { get; set; }
    }
}