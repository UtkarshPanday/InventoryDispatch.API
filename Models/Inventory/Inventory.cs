using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Models.Inventory
{
    [Table("inventory")]
    public class Inventory
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("sku_id")]
        public int SkuId { get; set; }

        [Column("current_stock")]
        public int CurrentStock { get; set; }

        [Column("website_reserved")]
        public int WebsiteReserved { get; set; }

        [Column("thirdparty_reserved")]
        public int ThirdpartyReserved { get; set; }

        [Column("minimum_stock")]
        public int MinimumStock { get; set; }

        [Column("reorder_level")]
        public int ReorderLevel { get; set; }

        [Column("last_stock_update")]
        public DateTime? LastStockUpdate { get; set; }

        [Column("status")]
        public bool Status { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("warehouse_id")]
        public int? WarehouseId { get; set; }

        [ForeignKey(nameof(SkuId))]
        public ProductSku? ProductSku { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }
    }
}