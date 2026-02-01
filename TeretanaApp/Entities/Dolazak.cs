using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Dolazak
    {
        public int ID_Dolaska { get; set; }

        public int ID_Clana { get; set; }

        public int ID_Clanarine { get; set; }

        public DateTime Datum { get; set; }

        public TimeSpan Vreme { get; set; }

        [MaxLength(200, ErrorMessage = "QR kod ne može biti duži od 200 karaktera")]
        public string? QR_kod { get; set; }
    }
}