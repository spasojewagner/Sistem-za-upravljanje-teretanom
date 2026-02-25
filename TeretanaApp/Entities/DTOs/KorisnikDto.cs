namespace Entities.DTOs
{
    public class KorisnikDto
    {
        public int ID_Korisnika { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int ID_Role { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? RefID { get; set; }
        public string? RefType { get; set; }
    }

    public class ChangeRoleRequest
    {
        public int NewRoleId { get; set; }
        public int? RefId { get; set; }
        public string? RefType { get; set; }
    }
}