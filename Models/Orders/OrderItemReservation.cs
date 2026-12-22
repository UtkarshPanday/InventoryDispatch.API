using InventoryDispatch.API.Models.Inventory;
using InventoryDispatch.API.Models.Master;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryDispatch.API.Models.Orders
{
    [Table("order_item_reservations")]
    public class OrderItemReservation
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("order_item_id")]
        public int OrderItemId { get; set; }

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

        // Order Item
        [ForeignKey(nameof(OrderItemId))]
        public OrderItem? OrderItem { get; set; }

        // SKU
        [ForeignKey(nameof(SkuId))]
        public ProductSku? ProductSku { get; set; }

        // Warehouse
        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        // Channel
        [ForeignKey(nameof(ChannelId))]
        public Channel? Channel { get; set; }
    }
}