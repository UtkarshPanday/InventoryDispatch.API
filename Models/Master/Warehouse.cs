using InventoryDispatch.API.Models.Inventory;
using InventoryDispatch.API.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InventoryDispatch.API.Models.Master
{
    [Table("warehouses")]
    public class Warehouse
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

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

        public ICollection<Channel> Channels { get; set; } = new List<Channel>();

        public ICollection<User> Users { get; set; } = new List<User>();

        [JsonIgnore]
        public ICollection<InventoryDispatch.API.Models.Inventory.Inventory> Inventories
        {
            get;
            set;
        } = new List<InventoryDispatch.API.Models.Inventory.Inventory>();

        [JsonIgnore]
        public ICollection<PackagingInventory> PackagingInventories
        {
            get;
            set;
        } = new List<PackagingInventory>();

        public ICollection<StockMovement> StockMovements
        {
            get;
            set;
        } = new List<StockMovement>();
    }
}