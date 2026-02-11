using System.ComponentModel.DataAnnotations;

namespace Entities.DTOs
{
    public class RefreshTokenRequest
    {
        [Required(ErrorMessage = "Refresh token je obavezan")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}