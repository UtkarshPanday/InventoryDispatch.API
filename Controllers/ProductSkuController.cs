using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Models.Inventory;

namespace InventoryDispatch.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductSkuController : ControllerBase
    {
        private readonly IProductSkuService _productSkuService;

        public ProductSkuController(
            IProductSkuService productSkuService)
        {
            _productSkuService = productSkuService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<ProductSku> skus =
                await _productSkuService.GetAllAsync();

            return Ok(skus);
        }

        [HttpGet("next-code")]
        public async Task<IActionResult> GetNextCode()
        {
            string nextCode = await _productSkuService.GenerateNextSkuCodeAsync();
            return Ok(new { nextCode });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            ProductSku? sku =
                await _productSkuService.GetByIdAsync(id);

            if (sku is null)
                return NotFound();

            return Ok(sku);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] ProductSku productSku)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                ProductSku created =
                    await _productSkuService
                        .CreateAsync(productSku);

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
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ProductSku productSku)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != productSku.Id)
                return BadRequest(
                    "Route id and productSku id do not match.");

            try
            {
                ProductSku? updated =
                    await _productSkuService
                        .UpdateAsync(productSku);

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
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _productSkuService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}