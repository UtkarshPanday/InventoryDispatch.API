using System;
using System.Security.Claims;
using InventoryDispatch.API.Interfaces.Auth;
using Microsoft.AspNetCore.Http;

namespace InventoryDispatch.API.Services.Auth
{
    public class UserContextService : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? UserId
        {
            get
            {
                var value = _httpContextAccessor
                    .HttpContext?
                    .User?
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                if (int.TryParse(value, out var userId))
                    return userId;

                return null;
            }
        }

        public int? WarehouseId
        {
            get
            {
                var value = _httpContextAccessor
                    .HttpContext?
                    .User?
                    .FindFirst("WarehouseId")?
                    .Value;

                if (int.TryParse(value, out var warehouseId))
                    return warehouseId;

                return null;
            }
        }

        public string? Role
        {
            get
            {
                return _httpContextAccessor
                    .HttpContext?
                    .User?
                    .FindFirstValue(ClaimTypes.Role);
            }
        }

        public bool IsAdmin
        {
            get
            {
                return string.Equals(
                    Role,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}