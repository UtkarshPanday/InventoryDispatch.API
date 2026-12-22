using InventoryDispatch.API.Interfaces.Users;
using InventoryDispatch.API.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<User> users =
                await _userService.GetAllAsync();

            var result = users.Select(user => new
            {
                user.Id,
                user.RoleId,
                user.EmployeeId,
                user.FullName,
                user.Status,
                user.WarehouseId,
                user.CreatedAt
            });

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            User? user =
                await _userService.GetByIdAsync(id);

            if (user is null)
                return NotFound();

            var result = new
            {
                user.Id,
                user.RoleId,
                user.EmployeeId,
                user.FullName,
                user.Status,
                user.WarehouseId,
                user.CreatedAt
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                User created =
                    await _userService.CreateAsync(user);

                var result = new
                {
                    created.Id,
                    created.RoleId,
                    created.EmployeeId,
                    created.FullName,
                    created.Status,
                    created.WarehouseId,
                    created.CreatedAt
                };

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    result);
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
            [FromBody] User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != user.Id)
                return BadRequest(
                    "Route id and user id do not match.");

            try
            {
                User? updated =
                    await _userService.UpdateAsync(user);

                if (updated is null)
                    return NotFound();

                var result = new
                {
                    updated.Id,
                    updated.RoleId,
                    updated.EmployeeId,
                    updated.FullName,
                    updated.Status,
                    updated.WarehouseId,
                    updated.CreatedAt
                };

                return Ok(result);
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
                await _userService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}