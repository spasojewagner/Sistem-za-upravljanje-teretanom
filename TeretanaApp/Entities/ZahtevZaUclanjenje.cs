using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class ZahtevZaUclanjenje
    {
        public int ID_Zahteva { get; set; }

        // Nullable — korisnik može slati zahtev bez radnika
        public int? ID_Radnika { get; set; }

        [Required(ErrorMessage = "Ime je obavezno")]
        [MaxLength(50, ErrorMessage = "Ime ne može biti duže od 50 karaktera")]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno")]
        [MaxLength(50, ErrorMessage = "Prezime ne može biti duže od 50 karaktera")]
        public string Prezime { get; set; }

        public DateTime? Datum_Rodjenja { get; set; }

        [EmailAddress(ErrorMessage = "Neispravan format email adrese")]
        [MaxLength(100, ErrorMessage = "Email ne može biti duži od 100 karaktera")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Neispravan format telefona")]
        [MaxLength(20, ErrorMessage = "Telefon ne može biti duži od 20 karaktera")]
        public string? Telefon { get; set; }

        public DateTime Datum_Upisa { get; set; }
    }
}