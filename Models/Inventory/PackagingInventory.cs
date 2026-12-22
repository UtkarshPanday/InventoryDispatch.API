using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Models.Inventory
{
    [Table("packaging_inventory")]
    public class PackagingInventory
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // Product SKU / Variant
        [Column("sku_id")]
        public int SkuId { get; set; }

        // Physical packaging stock belongs to a warehouse.
        [Column("warehouse_id")]
        public int WarehouseId { get; set; }

        // Physical bottle stock available in this warehouse.
        [Column("bottle_stock")]
        public int BottleStock { get; set; }

        // Physical bottle stock already reserved.
        [Column("bottle_reserved")]
        public int BottleReserved { get; set; }

        // Common physical label stock in this warehouse.
        [Column("label_stock")]
        public int LabelStock { get; set; }

        // Common physical label stock already reserved.
        [Column("label_reserved")]
        public int LabelReserved { get; set; }

        [Column("status")]
        public bool Status { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Navigation properties

        [ForeignKey(nameof(SkuId))]
        public ProductSku? ProductSku { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }
    }
}