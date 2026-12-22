using InventoryDispatch.API.DTOs.Orders;
using InventoryDispatch.API.Interfaces.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers.Orders
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemReservationController : ControllerBase
    {
        private readonly IOrderItemReservationService _service;

        public OrderItemReservationController(
            IOrderItemReservationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<OrderItemReservationDto> reservations =
                await _service.GetAllAsync();

            return Ok(reservations);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            OrderItemReservationDto? reservation =
                await _service.GetByIdAsync(id);

            if (reservation is null)
                return NotFound();

            return Ok(reservation);
        }
    }
}