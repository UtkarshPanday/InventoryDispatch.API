using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Models.Inventory
{
    [Table("stock_movements")]
    public class StockMovement
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("sku_id")]
        public int SkuId { get; set; }

        [Column("movement_type")]
        [Required]
        [MaxLength(50)]
        public string MovementType { get; set; } = string.Empty;

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("source")]
        [Required]
        [MaxLength(100)]
        public string Source { get; set; } = string.Empty;

        [Column("reason")]
        [MaxLength(200)]
        public string? Reason { get; set; }

        [Column("reference_no")]
        [MaxLength(100)]
        public string? ReferenceNo { get; set; }

        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("status")]
        public bool Status { get; set; }

        [Column("warehouse_id")]
        public int? WarehouseId { get; set; }

        [Column("channel_id")]
        public int? ChannelId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(ChannelId))]
        public Channel? Channel { get; set; }
    }
}