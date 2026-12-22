using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryDispatch.API.Models.Returns
{
    [Table("return_reasons")]
    public class ReturnReason
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("reason_name")]
        public string ReasonName { get; set; } = string.Empty;

        [Column("status")]
        public bool Status { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}