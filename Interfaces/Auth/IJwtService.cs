using InventoryDispatch.API.DTOs.Auth;
using InventoryDispatch.API.Models.Users;

namespace InventoryDispatch.API.Interfaces.Auth
{
    public interface IJwtService
    {
        LoginResponse GenerateToken(User user, string roleName);
    }
}