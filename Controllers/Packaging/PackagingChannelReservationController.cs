using InventoryDispatch.API.DTOs.Packaging;
using InventoryDispatch.API.Interfaces.Packaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers.Packaging
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PackagingChannelReservationController : ControllerBase
    {
        private readonly IPackagingChannelReservationService _service;

        public PackagingChannelReservationController(
            IPackagingChannelReservationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<PackagingChannelReservationDto> reservations =
                await _service.GetAllAsync();

            return Ok(reservations);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            PackagingChannelReservationDto? reservation =
                await _service.GetByIdAsync(id);

            if (reservation is null)
                return NotFound();

            return Ok(reservation);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] PackagingChannelReservationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                PackagingChannelReservationDto created =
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

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] PackagingChannelReservationDto dto)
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
                        "Packaging channel reservation updated successfully."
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

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
} 