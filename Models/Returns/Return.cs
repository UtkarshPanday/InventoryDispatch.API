using InventoryDispatch.API.Models.Inventory;
using InventoryDispatch.API.Models.Master;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryDispatch.API.Models.Returns
{
    [Table("returns")]
    public class Return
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

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("return_reason_id")]
        public int ReturnReasonId { get; set; }

        [Column("customer_name")]
        public string? CustomerName { get; set; }

        [Column("order_reference")]
        public string? OrderReference { get; set; }

        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("status")]
        public bool Status { get; set; } = true;

        [ForeignKey(nameof(SkuId))]
        public ProductSku? ProductSku { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [ForeignKey(nameof(ChannelId))]
        public Channel? Channel { get; set; }

        [ForeignKey(nameof(ReturnReasonId))]
        public ReturnReason? ReturnReason { get; set; }
    }
}