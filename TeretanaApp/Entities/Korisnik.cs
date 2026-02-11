using System;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Korisnik
    {
        public int ID_Korisnika { get; set; }

        [Required(ErrorMessage = "Ime je obavezno")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan format email adrese")]
        public string Email { get; set; }

        [Required(ErrorMessage = "PasswordHash je obavezan")]
        public string PasswordHash { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public int ID_Role { get; set; }

        [Required(ErrorMessage = "Username je obavezan")]
        public string Username { get; set; }

        public string RefreshToken { get; set; }

        public DateTime RefreshTokenExpiry { get; set; }

        public int? RefID { get; set; }  // Nullable - može biti NULL

        public string? RefType { get; set; }  // Nullable - 'Radnik', 'Trener', 'Clan'
    }
}