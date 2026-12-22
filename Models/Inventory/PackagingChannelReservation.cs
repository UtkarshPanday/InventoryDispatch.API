using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Models.Inventory
{
    [Table("packaging_channel_reservations")]
    public class PackagingChannelReservation
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("sku_id")]
        public int SkuId { get; set; }

        [Column("warehouse_id")]
        public int WarehouseId { get; set; }

        [Column("channel_id")]
        public int ChannelId { get; set; }

        [Column("reserved_quantity")]
        public int ReservedQuantity { get; set; }

        [Column("status")]
        public bool Status { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(SkuId))]
        public ProductSku? ProductSku { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [ForeignKey(nameof(ChannelId))]
        public Channel? Channel { get; set; }
    }
}