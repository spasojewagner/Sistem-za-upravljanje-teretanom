using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Clanarina
    {
        public int ID_Clanarine { get; set; }

        public int ID_Clana { get; set; }

        [Range(1, 365, ErrorMessage = "Dužina mora biti između 1 i 365 dana")]
        public int Duzina { get; set; }

        [Required(ErrorMessage = "Tip članarine je obavezan")]
        [MaxLength(50, ErrorMessage = "Tip ne može biti duži od 50 karaktera")]
        public string Tip { get; set; }

        public DateTime Datum_Pocetka { get; set; }

        public DateTime Datum_Isteka { get; set; }
    }
}