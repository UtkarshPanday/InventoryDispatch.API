using InventoryDispatch.API.Interfaces.Returns;
using InventoryDispatch.API.Models.Returns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReturnReasonController : ControllerBase
    {
        private readonly IReturnReasonService _returnReasonService;

        public ReturnReasonController(
            IReturnReasonService returnReasonService)
        {
            _returnReasonService = returnReasonService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<ReturnReason> reasons =
                await _returnReasonService.GetAllAsync();

            return Ok(reasons);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            ReturnReason? reason =
                await _returnReasonService.GetByIdAsync(id);

            if (reason is null)
                return NotFound();

            return Ok(reason);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] ReturnReason returnReason)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            ReturnReason created =
                await _returnReasonService
                    .CreateAsync(returnReason);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ReturnReason returnReason)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != returnReason.Id)
            {
                return BadRequest(
                    "Route id and return reason id do not match.");
            }

            ReturnReason? updated =
                await _returnReasonService
                    .UpdateAsync(returnReason);

            if (updated is null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _returnReasonService
                    .DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}