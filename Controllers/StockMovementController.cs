using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StockMovementController : ControllerBase
    {
        private readonly IStockMovementService _stockMovementService;

        public StockMovementController(
            IStockMovementService stockMovementService)
        {
            _stockMovementService = stockMovementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<StockMovement> movements =
                await _stockMovementService.GetAllAsync();

            return Ok(movements);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            StockMovement? movement =
                await _stockMovementService.GetByIdAsync(id);

            if (movement is null)
                return NotFound();

            return Ok(movement);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] StockMovement stockMovement)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                StockMovement created =
                    await _stockMovementService
                        .CreateAsync(stockMovement);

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
            [FromBody] StockMovement stockMovement)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != stockMovement.Id)
            {
                return BadRequest(
                    "Route id and stockMovement id do not match.");
            }

            try
            {
                StockMovement? updated =
                    await _stockMovementService
                        .UpdateAsync(stockMovement);

                if (updated is null)
                    return NotFound();

                return Ok(updated);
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
                await _stockMovementService
                    .DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}