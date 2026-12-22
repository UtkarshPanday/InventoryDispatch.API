using InventoryDispatch.API.Models.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InventoryDispatch.API.Models.Master
{
    [Table("channels")]
    public class Channel
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("warehouse_id")]
        public int WarehouseId { get; set; }

        [Column("name")]
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Column("code")]
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Column("status")]
        public bool Status { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        public ICollection<StockMovement> StockMovements
        {
            get;
            set;
        } = new List<StockMovement>();
    }
}