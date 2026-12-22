using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryDispatch.API.DTOs.Inventory;
using InventoryDispatch.API.Interfaces.Inventories;
using InventoryModel = InventoryDispatch.API.Models.Inventory.Inventory;

namespace InventoryDispatch.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<InventoryModel> inventories =
                await _inventoryService.GetAllAsync();

            return Ok(inventories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            InventoryModel? inventory =
                await _inventoryService.GetByIdAsync(id);

            if (inventory is null)
                return NotFound();

            return Ok(inventory);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] InventoryModel inventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            InventoryModel created =
                await _inventoryService.CreateAsync(inventory);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] InventoryModel inventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != inventory.Id)
                return BadRequest(
                    "Route id and inventory id do not match.");

            InventoryModel? updated =
                await _inventoryService.UpdateAsync(inventory);

            if (updated is null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _inventoryService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPost("stock-in")]
        public async Task<IActionResult> StockIn(
            [FromBody] StockInDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                bool result =
                    await _inventoryService.StockInAsync(dto);

                if (!result)
                    return BadRequest(new
                    {
                        message = "Stock-in failed. Inventory record not found or invalid request."
                    });

                return Ok(new
                {
                    message = "Stock-in completed successfully.",
                    skuId = dto.SkuId,
                    quantityAdded = dto.Quantity
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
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

        [HttpPost("stock-out")]
        public async Task<IActionResult> StockOut(
            [FromBody] StockOutDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                bool result =
                    await _inventoryService.StockOutAsync(dto);

                if (!result)
                    return BadRequest(new
                    {
                        message = "Stock-out failed. Inventory not found or invalid request."
                    });

                return Ok(new
                {
                    message = "Stock-out completed successfully.",
                    skuId = dto.SkuId,
                    quantityRemoved = dto.Quantity
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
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