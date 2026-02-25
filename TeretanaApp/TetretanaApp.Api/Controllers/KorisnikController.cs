using BusinessLayer.Abstract;
using DAL.Abstract;
using Entities;
using Entities.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    public class ChangeRoleRequest
    {
        public int NewRoleId { get; set; }
        public int? RefId { get; set; }
        public string? RefType { get; set; }
    }
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class KorisnikController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IClanBusiness _clanBusiness;

        public KorisnikController(IAuthService authService, IClanBusiness clanBusiness)
        {
            _authService = authService;
            _clanBusiness = clanBusiness;
        }

        // GET api/korisnik — svi korisnici (samo Admin)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAll()
        {
            var lista = _authService.GetAllKorisnici();
            return Ok(lista);
        }

        // PUT api/korisnik/{id}/rola — promeni rolu (samo Admin)
        [HttpPut("{id}/rola")]
        [Authorize(Roles = "Admin")]
        public IActionResult ChangeRole(int id, [FromBody] ChangeRoleRequest request)
        {
            var result = _authService.ChangeRole(id, request.NewRoleId, request.RefId, request.RefType);
            if (!result) return BadRequest("Promena role nije uspela.");
            return Ok("Rola uspešno promenjena.");
        }

        // POST api/korisnik/{id}/odobri-zahtev — odobri zahtev za učlanjenje
        // Kreira Clan u bazi i dodeljuje rolu Clan korisniku
        [HttpPost("{id}/odobri-zahtev")]
        [Authorize(Roles = "Admin,Radnik")]
        public IActionResult OdobriZahtev(int id, [FromBody] OdobriZahtevRequest request)
        {
            // 1. Kreiraj Clan zapis
            var noviClan = new Clan
            {
                Ime = request.Ime,
                Prezime = request.Prezime,
                Email = request.Email,
                Telefon = request.Telefon,
                Datum_rodjenja = request.DatumRodjenja
            };

            var addResult = _clanBusiness.Add(noviClan);
            if (!addResult.Status) return BadRequest(addResult.Message);

            // 2. Dohvati ID novog clana
            var clan = _clanBusiness.GetByEmail(request.Email ?? "");
            int clanId = clan?.ID_Clana ?? 0;

            // 3. Postavi korisniku rolu Clan (4) i RefID/RefType
            var roleResult = _authService.ChangeRole(id, 4, clanId > 0 ? clanId : null, clanId > 0 ? "Clan" : null);
            if (!roleResult) return BadRequest("Korisnik nije pronađen.");

            return Ok(new { poruka = "Zahtev odobren. Korisnik je sada Clan.", clanId });
        }
    }

    public class OdobriZahtevRequest
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefon { get; set; }
        public DateTime? DatumRodjenja { get; set; }
    }
}