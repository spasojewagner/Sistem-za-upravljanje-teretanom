using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Role
    {
        public int ID_Role { get; set; }

        [Required(ErrorMessage = "Naziv role je obavezan")]
        public string Naziv { get; set; }
    }
}