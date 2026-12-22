using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Models.Inventory
{
    [Table("product_skus")]
    public class ProductSku
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("sku_code")]
        [MaxLength(50)]
        public string SkuCode { get; set; } = string.Empty;

        [Column("packing_size")]
        public decimal PackingSize { get; set; }

        [Column("packing_unit")]
        [Required]
        [MaxLength(50)]
        public string PackingUnit { get; set; } = string.Empty;

        [Column("barcode")]
        [MaxLength(100)]
        public string? Barcode { get; set; }

        [Column("reference_id")]
        [MaxLength(20)]
        public string ReferenceId { get; set; } = string.Empty;

        [Column("status")]
        public bool Status { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }
    }
}
