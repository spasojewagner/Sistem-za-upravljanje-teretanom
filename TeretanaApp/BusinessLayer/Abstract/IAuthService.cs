using Entities;
using Entities.DTOs;

namespace BusinessLayer.Abstract
{
    public interface IAuthService
    {
        AuthResponse? Register(RegisterRequest request);
        AuthResponse? Login(LoginRequest request);
        AuthResponse? RefreshToken(string refreshToken);
        Korisnik? GetUserById(int userId);
        bool ChangePassword(int userId, string oldPassword, string newPassword);

        // NOVO
        List<Korisnik> GetAllKorisnici();
        bool ChangeRole(int userId, int newRoleId, int? refId, string? refType);
    }
}