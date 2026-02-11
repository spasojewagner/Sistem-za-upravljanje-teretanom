using System.Security.Claims;

namespace BusinessLayer.Abstract
{
    public interface IJwtService
    {
        string GenerateAccessToken(int userId, string username, string email, string role, int? refId, string? refType);
        string GenerateRefreshToken();
        ClaimsPrincipal? ValidateToken(string token);
        int? GetUserIdFromToken(string token);
        int? GetRefIdFromToken(string token);
    }
}