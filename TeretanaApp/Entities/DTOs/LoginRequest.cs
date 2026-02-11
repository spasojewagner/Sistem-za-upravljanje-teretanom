using System.ComponentModel.DataAnnotations;

namespace Entities.DTOs
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username je obavezan")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password je obavezan")]
        public string Password { get; set; } = string.Empty;
    }
}