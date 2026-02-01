using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Trener
    {
        public int ID_Trainer { get; set; }

        [Required(ErrorMessage = "Ime i prezime su obavezni")]
        [MaxLength(100, ErrorMessage = "Ime i prezime ne mogu biti duži od 100 karaktera")]
        public string Ime_Prezime { get; set; }

        [MaxLength(100, ErrorMessage = "Specijalizacija ne može biti duža od 100 karaktera")]
        public string? Specijalizacija { get; set; }

        [Phone(ErrorMessage = "Neispravan format telefona")]
        [MaxLength(20, ErrorMessage = "Telefon ne može biti duži od 20 karaktera")]
        public string? Telefon { get; set; }

        [EmailAddress(ErrorMessage = "Neispravan format email adrese")]
        [MaxLength(100, ErrorMessage = "Email ne može biti duži od 100 karaktera")]
        public string? Email { get; set; }
    }
}