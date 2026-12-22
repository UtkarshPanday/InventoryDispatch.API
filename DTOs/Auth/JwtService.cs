using InventoryDispatch.API.Configurations;
using InventoryDispatch.API.DTOs.Auth;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Models.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InventoryDispatch.API.Services.Auth
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public LoginResponse GenerateToken(User user, string roleName)
        {
            var claims = new List<Claim>
{
    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
    new Claim("EmployeeId", user.EmployeeId),
    new Claim(ClaimTypes.Name, user.FullName),
    new Claim(ClaimTypes.Role, roleName)
};

            if (user.WarehouseId.HasValue)
            {
                claims.Add(
                    new Claim("WarehouseId", user.WarehouseId.Value.ToString()));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var expiry = DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiry,
                signingCredentials: credentials);

            return new LoginResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expiry,
                UserId = user.Id,
                EmployeeId = user.EmployeeId,
                FullName = user.FullName,
                Role = roleName
            };
        }
    }
}