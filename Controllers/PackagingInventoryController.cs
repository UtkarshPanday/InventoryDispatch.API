using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PackagingInventoryController : ControllerBase
    {
        private readonly IPackagingInventoryService
            _packagingInventoryService;

        public PackagingInventoryController(
            IPackagingInventoryService packagingInventoryService)
        {
            _packagingInventoryService =
                packagingInventoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<PackagingInventory> items =
                await _packagingInventoryService.GetAllAsync();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            PackagingInventory? item =
                await _packagingInventoryService.GetByIdAsync(id);

            if (item is null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] PackagingInventory packagingInventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                PackagingInventory created =
                    await _packagingInventoryService
                        .CreateAsync(packagingInventory);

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
            [FromBody] PackagingInventory packagingInventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != packagingInventory.Id)
                return BadRequest(
                    "Route id and packagingInventory id do not match.");

            try
            {
                PackagingInventory? updated =
                    await _packagingInventoryService
                        .UpdateAsync(packagingInventory);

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
                await _packagingInventoryService
                    .DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}