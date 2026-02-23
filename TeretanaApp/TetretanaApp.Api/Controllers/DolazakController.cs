using BusinessLayer.Abstract;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DolazakController : ControllerBase
    {
        private readonly IDolazakBusiness _dolazakBusiness;

        public DolazakController(IDolazakBusiness dolazakBusiness)
        {
            _dolazakBusiness = dolazakBusiness;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_dolazakBusiness.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var d = _dolazakBusiness.Get(id);
            if (d == null) return NotFound($"Dolazak sa ID {id} nije pronađen.");
            return Ok(d);
        }

        [HttpGet("clan/{idClana}")]
        public IActionResult GetByClana(int idClana)
            => Ok(_dolazakBusiness.GetByIdClana(idClana));

        [HttpGet("datum")]
        public IActionResult GetByDatum([FromQuery] DateTime datum)
            => Ok(_dolazakBusiness.GetByDatum(datum));

        [HttpGet("danas/broj")]
        public IActionResult GetBrojDanas()
            => Ok(new { broj = _dolazakBusiness.GetBrojDolazakaZaDanas() });

        [HttpGet("qr/{qrKod}")]
        public IActionResult GetByQR(string qrKod)
        {
            var d = _dolazakBusiness.GetByQRKod(qrKod);
            if (d == null) return NotFound("Dolazak sa datim QR kodom nije pronađen.");
            return Ok(d);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Radnik,Trener")]
        public IActionResult Add([FromBody] Dolazak dolazak)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = _dolazakBusiness.Add(dolazak);
            if (!result.Status) return BadRequest(result.Message);
            return CreatedAtAction(nameof(Get), new { id = dolazak.ID_Dolaska }, dolazak);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Radnik")]
        public IActionResult Update(int id, [FromBody] Dolazak dolazak)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != dolazak.ID_Dolaska) return BadRequest("ID se ne poklapa.");
            var result = _dolazakBusiness.Update(dolazak);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var result = _dolazakBusiness.Delete(id);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }
    }
}

