using System;
using BusinessLayer.Abstract;
using DAL.Abstract;
using Entities;
using Entities.Configuration;
using Entities.DTOs;

namespace BusinessLayer.Impl
{
    public class AuthService : IAuthService
    {
        private readonly IJwtService _jwtService;
        private readonly IKorisnikRepository _korisnikRepository;
        private readonly JwtSettings _jwtSettings;

        public AuthService(IJwtService jwtService, IKorisnikRepository korisnikRepository, JwtSettings jwtSettings)
        {
            _jwtService = jwtService;
            _korisnikRepository = korisnikRepository;
            _jwtSettings = jwtSettings;
        }

        public AuthResponse? Register(RegisterRequest request)
        {
            // Provera da li korisnik već postoji
            var existingUser = _korisnikRepository.GetByUsername(request.Username);
            if (existingUser != null && !string.IsNullOrEmpty(existingUser.Username))
            {
                return null;
            }

            var existingEmail = _korisnikRepository.GetByEmail(request.Email);
            if (existingEmail != null && !string.IsNullOrEmpty(existingEmail.Email))
            {
                return null;
            }

            // Kreiranje novog korisnika
            var korisnik = new Korisnik
            {
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Status = true,
                CreatedDate = DateTime.UtcNow,
                ID_Role = 5, // Default role (Korisnik) — umesto 2 (Radnik)
                //ID_Role = 2, // Default role (Radnik)
                RefreshToken = _jwtService.GenerateRefreshToken(),
                RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                RefID = null,
                RefType = null
            };

            var success = _korisnikRepository.Add(korisnik);
            if (!success)
            {
                return null;
            }

            // Dohvatanje kreiranog korisnika
            var createdUser = _korisnikRepository.GetByUsername(korisnik.Username);
            if (createdUser == null || createdUser.ID_Korisnika == 0)
            {
                return null;
            }

            // Generisanje access tokena
            var accessToken = _jwtService.GenerateAccessToken(
                createdUser.ID_Korisnika,
                createdUser.Username,
                createdUser.Email,
                GetRoleName(createdUser.ID_Role),
                createdUser.RefID,      // ← DODATO
                createdUser.RefType     // ← DODATO
            );

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = createdUser.RefreshToken,
                ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
                Username = createdUser.Username,
                Email = createdUser.Email,
                UserId = createdUser.ID_Korisnika,
                Role = GetRoleName(createdUser.ID_Role),
                RefID = createdUser.RefID,          // ← DODATO
                RefType = createdUser.RefType       // ← DODATO
            };
        }

        public AuthResponse? Login(LoginRequest request)
        {
            var korisnik = _korisnikRepository.GetByUsername(request.Username);
            if (korisnik == null || korisnik.ID_Korisnika == 0 || !korisnik.Status)
            {
                return null; // Korisnik ne postoji ili nije aktivan
            }

            // Provera passworda
            if (!BCrypt.Net.BCrypt.Verify(request.Password, korisnik.PasswordHash))
            {
                return null; // Pogrešan password
            }

            // Generisanje novog refresh tokena
            korisnik.RefreshToken = _jwtService.GenerateRefreshToken();
            korisnik.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            _korisnikRepository.Update(korisnik);

            // Generisanje access tokena
            var accessToken = _jwtService.GenerateAccessToken(
                korisnik.ID_Korisnika,
                korisnik.Username,
                korisnik.Email,
                GetRoleName(korisnik.ID_Role),
                korisnik.RefID,      // ← DODATO
                korisnik.RefType     // ← DODATO
            );

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = korisnik.RefreshToken,
                ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
                Username = korisnik.Username,
                Email = korisnik.Email,
                UserId = korisnik.ID_Korisnika,
                Role = GetRoleName(korisnik.ID_Role),
                RefID = korisnik.RefID,          // ← DODATO
                RefType = korisnik.RefType       // ← DODATO
            };
        }

        public AuthResponse? RefreshToken(string refreshToken)
        {
            var korisnik = _korisnikRepository.GetByRefreshToken(refreshToken);
            if (korisnik == null || korisnik.ID_Korisnika == 0 || korisnik.RefreshTokenExpiry < DateTime.UtcNow)
            {
                return null; // Refresh token je nevažeći ili istekao
            }

            // Generisanje novog refresh tokena
            korisnik.RefreshToken = _jwtService.GenerateRefreshToken();
            korisnik.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            _korisnikRepository.Update(korisnik);

            // Generisanje novog access tokena
            var accessToken = _jwtService.GenerateAccessToken(
                korisnik.ID_Korisnika,
                korisnik.Username,
                korisnik.Email,
                GetRoleName(korisnik.ID_Role),
                korisnik.RefID,      // ← DODATO
                korisnik.RefType     // ← DODATO
            );

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = korisnik.RefreshToken,
                ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
                Username = korisnik.Username,
                Email = korisnik.Email,
                UserId = korisnik.ID_Korisnika,
                Role = GetRoleName(korisnik.ID_Role),
                RefID = korisnik.RefID,          // ← DODATO
                RefType = korisnik.RefType       // ← DODATO
            };
        }

        public Korisnik? GetUserById(int userId)
        {
            var korisnik = _korisnikRepository.Get(userId);
            return korisnik.ID_Korisnika > 0 ? korisnik : null;
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var korisnik = _korisnikRepository.Get(userId);
            if (korisnik == null || korisnik.ID_Korisnika == 0)
            {
                return false;
            }

            // Provera starog passworda
            if (!BCrypt.Net.BCrypt.Verify(oldPassword, korisnik.PasswordHash))
            {
                return false;
            }

            // Postavljanje novog passworda
            korisnik.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _korisnikRepository.Update(korisnik);

            return true;
        }
        public List<Korisnik> GetAllKorisnici()
        {
            return _korisnikRepository.GetAll();
        }

        public bool ChangeRole(int userId, int newRoleId, int? refId, string? refType)
        {
            var korisnik = _korisnikRepository.Get(userId);
            if (korisnik == null || korisnik.ID_Korisnika == 0) return false;

            korisnik.ID_Role = newRoleId;
            korisnik.RefID = refId;
            korisnik.RefType = refType;
            return _korisnikRepository.Update(korisnik);
        }
        private string GetRoleName(int roleId) => roleId switch
        {
            1 => "Admin",
            2 => "Radnik",
            3 => "Trener",
            4 => "Clan",
            5 => "Korisnik",
            _ => "Korisnik"  // default pri registraciji
        };
    }
}