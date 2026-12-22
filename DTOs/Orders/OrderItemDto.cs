using System.ComponentModel.DataAnnotations;

namespace InventoryDispatch.API.DTOs.Orders
{
    public class OrderItemDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        [Required]
        public int SkuId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}