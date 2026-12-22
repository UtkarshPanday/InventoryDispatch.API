using BCrypt.Net;
using InventoryDispatch.API.DTOs.Auth;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Users;
using Microsoft.AspNetCore.Mvc;

namespace InventoryDispatch.API.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public AuthController(
            IUserService userService,
            IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _userService.GetByEmployeeIdAsync(request.EmployeeId);

            if (user == null)
                return Unauthorized("Invalid Employee ID or Password.");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                return Unauthorized("Invalid Employee ID or Password.");

            var response = _jwtService.GenerateToken(user, user.Role!.RoleName);

            return Ok(response);
        }
    }
}