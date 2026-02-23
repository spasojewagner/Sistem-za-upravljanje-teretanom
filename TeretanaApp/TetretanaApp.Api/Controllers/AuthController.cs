using BusinessLayer.Abstract;
using Entities.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = _authService.Login(request);
            if (result == null) return Unauthorized("Pogrešno korisničko ime ili lozinka.");

            return Ok(result);
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = _authService.Register(request);
            if (result == null) return BadRequest("Registracija nije uspela. Korisnik možda već postoji.");

            return Ok(result);
        }

        [HttpPost("refresh")]
        public IActionResult RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = _authService.RefreshToken(request.RefreshToken);
            if (result == null) return Unauthorized("Refresh token je nevažeći ili je istekao.");

            return Ok(result);
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            var user = _authService.GetUserById(int.Parse(userIdClaim));
            if (user == null) return NotFound();

            return Ok(new
            {
                user.ID_Korisnika,
                user.Username,
                user.FirstName,
                user.LastName,
                user.Email,
                user.ID_Role,
                user.RefID,
                user.RefType
            });
        }

        [HttpPost("change-password")]
        [Authorize]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            var result = _authService.ChangePassword(int.Parse(userIdClaim), request.OldPassword, request.NewPassword);
            if (!result) return BadRequest("Promena lozinke nije uspela. Proverite staru lozinku.");

            return Ok("Lozinka uspešno promenjena.");
        }
    }

    public class ChangePasswordRequest
    {
        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}