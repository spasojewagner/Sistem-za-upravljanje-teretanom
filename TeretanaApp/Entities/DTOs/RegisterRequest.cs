using System.ComponentModel.DataAnnotations;

namespace Entities.DTOs
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Username je obavezan")]
        [MinLength(3, ErrorMessage = "Username mora imati najmanje 3 karaktera")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Nevažeća email adresa")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password je obavezan")]
        [MinLength(6, ErrorMessage = "Password mora imati najmanje 6 karaktera")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrda passworda je obavezna")]
        [Compare("Password", ErrorMessage = "Passwordi se ne poklapaju")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ime je obavezno")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prezime je obavezno")]
        public string LastName { get; set; } = string.Empty;
    }
}