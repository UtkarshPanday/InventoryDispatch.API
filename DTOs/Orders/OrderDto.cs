using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InventoryDispatch.API.DTOs.Orders
{
    public class OrderDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public int WarehouseId { get; set; }

        [Required]
        public int ChannelId { get; set; }

        [MaxLength(100)]
        public string? CustomerName { get; set; }

        [MaxLength(150)]
        public string? CustomerPhone { get; set; }

        [MaxLength(255)]
        public string? CustomerEmail { get; set; }

        public DateTime OrderDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "PENDING";

        [MaxLength(100)]
        public string? ExternalOrderReference { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public List<OrderItemDto> OrderItems { get; set; }
            = new List<OrderItemDto>();
    }
}