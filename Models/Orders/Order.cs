using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Models.Orders
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("order_number")]
        public string OrderNumber { get; set; } = string.Empty;

        [Column("warehouse_id")]
        public int WarehouseId { get; set; }

        [Column("channel_id")]
        public int ChannelId { get; set; }

        [MaxLength(100)]
        [Column("customer_name")]
        public string? CustomerName { get; set; }

        [MaxLength(150)]
        [Column("customer_phone")]
        public string? CustomerPhone { get; set; }

        [MaxLength(255)]
        [Column("customer_email")]
        public string? CustomerEmail { get; set; }

        [Column("order_date")]
        public DateTime OrderDate { get; set; }

        [MaxLength(50)]
        [Column("status")]
        public string Status { get; set; } = "PENDING";

        [MaxLength(100)]
        [Column("external_order_reference")]
        public string? ExternalOrderReference { get; set; }

        [MaxLength(500)]
        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [ForeignKey(nameof(ChannelId))]
        public Channel? Channel { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}