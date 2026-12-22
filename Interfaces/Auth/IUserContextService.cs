using System.Security.Claims;

namespace InventoryDispatch.API.Interfaces.Auth
{
    public interface IUserContextService
    {
        int? UserId { get; }

        int? WarehouseId { get; }

        string? Role { get; }

        bool IsAdmin { get; }
    }
}