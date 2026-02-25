using BusinessLayer.Abstract;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Radnik,Korisnik")]
    public class ZahtevController : ControllerBase
    {
        private readonly IZahtevZaUclanjenjeBusiness _zahtevBusiness;

        public ZahtevController(IZahtevZaUclanjenjeBusiness zahtevBusiness)
        {
            _zahtevBusiness = zahtevBusiness;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_zahtevBusiness.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var z = _zahtevBusiness.Get(id);
            if (z == null) return NotFound($"Zahtev sa ID {id} nije pronađen.");
            return Ok(z);
        }

        [HttpGet("radnik/{idRadnika}")]
        public IActionResult GetByRadnik(int idRadnika)
            => Ok(_zahtevBusiness.GetByIdRadnika(idRadnika));

        [HttpGet("datum")]
        public IActionResult GetByDatum([FromQuery] DateTime datum)
            => Ok(_zahtevBusiness.GetByDatumUpisa(datum));

        [HttpPost]
        public IActionResult Add([FromBody] ZahtevZaUclanjenje zahtev)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = _zahtevBusiness.Add(zahtev);
            if (!result.Status) return BadRequest(result.Message);
            return CreatedAtAction(nameof(Get), new { id = zahtev.ID_Zahteva }, zahtev);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ZahtevZaUclanjenje zahtev)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != zahtev.ID_Zahteva) return BadRequest("ID se ne poklapa.");
            var result = _zahtevBusiness.Update(zahtev);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var result = _zahtevBusiness.Delete(id);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }
    }
}