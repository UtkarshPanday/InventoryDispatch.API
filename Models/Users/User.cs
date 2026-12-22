using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InventoryDispatch.API.Models.Master;

namespace InventoryDispatch.API.Models.Users
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("role_id")]
        public int RoleId { get; set; }

        [Column("employee_id")]
        [Required]
        [MaxLength(30)]
        public string EmployeeId { get; set; } = string.Empty;

        [Column("full_name")]
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Column("password")]
        [Required]
        [MaxLength(255)]
        public string Password { get; set; } = string.Empty;

        [Column("status")]
        public bool Status { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("warehouse_id")]
        public int? WarehouseId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Role? Role { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }
    }
}