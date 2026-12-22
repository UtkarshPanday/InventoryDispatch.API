using InventoryDispatch.API.DTOs.Orders;
using InventoryDispatch.API.Interfaces.Orders;
using InventoryDispatch.API.Services.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers.Orders
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        private readonly OrderReservationService _reservationService;
        private readonly IOrderProcessingService _processingService;
        private readonly IOrderDispatchService _dispatchService;
        private readonly IOrderCompletionService _completionService;
        private readonly IOrderCancellationService _cancellationService;

        public OrderController(
            IOrderService service,
            OrderReservationService reservationService,
            IOrderProcessingService processingService,
            IOrderDispatchService dispatchService,
            IOrderCompletionService completionService,
            IOrderCancellationService cancellationService)
        {
            _service = service;
            _reservationService = reservationService;
            _processingService = processingService;
            _dispatchService = dispatchService;
            _completionService = completionService;
            _cancellationService = cancellationService;
        }

        // =========================================================
        // GET ALL ORDERS
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<OrderDto> orders =
                await _service.GetAllAsync();

            return Ok(orders);
        }

        // =========================================================
        // GET ORDER BY ID
        // =========================================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            OrderDto? order =
                await _service.GetByIdAsync(id);

            if (order is null)
                return NotFound();

            return Ok(order);
        }

        // =========================================================
        // CREATE ORDER
        // =========================================================

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] OrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                OrderDto created =
                    await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // UPDATE ORDER
        // =========================================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] OrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                bool updated =
                    await _service.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound();

                return Ok(new
                {
                    message =
                        "Order updated successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // DELETE ORDER
        // =========================================================

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        // =========================================================
        // RESERVE ORDER
        // PENDING → RESERVED
        // =========================================================

        [HttpPost("{id:int}/reserve")]
        public async Task<IActionResult> Reserve(int id)
        {
            try
            {
                OrderDto? order =
                    await _service.GetByIdAsync(id);

                if (order is null)
                    return NotFound();

                await _reservationService
                    .ReserveOrderAsync(id);

                return Ok(new
                {
                    message =
                        "Order reserved successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // PROCESS ORDER
        // RESERVED → PROCESSING
        // =========================================================

        [HttpPost("{id:int}/processing")]
        public async Task<IActionResult> Processing(int id)
        {
            try
            {
                OrderDto? order =
                    await _service.GetByIdAsync(id);

                if (order is null)
                    return NotFound();

                await _processingService
                    .ProcessOrderAsync(id);

                return Ok(new
                {
                    message =
                        "Order moved to processing successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // DISPATCH ORDER
        // PROCESSING → DISPATCHED
        // =========================================================

        [HttpPost("{id:int}/dispatch")]
        public async Task<IActionResult> Dispatch(int id)
        {
            try
            {
                OrderDto? order =
                    await _service.GetByIdAsync(id);

                if (order is null)
                    return NotFound();

                await _dispatchService
                    .DispatchOrderAsync(id);

                return Ok(new
                {
                    message =
                        "Order dispatched successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // COMPLETE ORDER
        // DISPATCHED → COMPLETED
        // =========================================================

        [HttpPost("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            try
            {
                OrderDto? order =
                    await _service.GetByIdAsync(id);

                if (order is null)
                    return NotFound();

                await _completionService
                    .CompleteOrderAsync(id);

                return Ok(new
                {
                    message =
                        "Order completed successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // CANCEL ORDER
        // PENDING/RESERVED/PROCESSING → CANCELLED
        // =========================================================

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                OrderDto? order =
                    await _service.GetByIdAsync(id);

                if (order is null)
                    return NotFound();

                await _cancellationService
                    .CancelOrderAsync(id);

                return Ok(new
                {
                    message =
                        "Order cancelled successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    message = ex.Message
                });
            }
        }
    }
}