using BusinessLayer.Abstract;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClanarinaController : ControllerBase
    {
        private readonly IClanarinarBusiness _clanaBusiness;

        public ClanarinaController(IClanarinarBusiness clanaBusiness)
        {
            _clanaBusiness = clanaBusiness;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_clanaBusiness.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var c = _clanaBusiness.Get(id);
            if (c == null) return NotFound($"Članarina sa ID {id} nije pronađena.");
            return Ok(c);
        }

        [HttpGet("clan/{idClana}")]
        public IActionResult GetByClana(int idClana)
            => Ok(_clanaBusiness.GetByIdClana(idClana));

        [HttpGet("clan/{idClana}/aktivna")]
        public IActionResult GetAktivna(int idClana)
        {
            var c = _clanaBusiness.GetAktivnaClanarina(idClana);
            if (c == null) return NotFound("Nema aktivne članarine za ovog člana.");
            return Ok(c);
        }

        [HttpGet("istekle")]
        [Authorize(Roles = "Admin,Radnik")]
        public IActionResult GetIstekle() => Ok(_clanaBusiness.GetIstekleClanarine());

        [HttpPost]
        [Authorize(Roles = "Admin,Radnik")]
        public IActionResult Add([FromBody] Clanarina clanarina)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = _clanaBusiness.Add(clanarina);
            if (!result.Status) return BadRequest(result.Message);
            return CreatedAtAction(nameof(Get), new { id = clanarina.ID_Clanarine }, clanarina);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Radnik")]
        public IActionResult Update(int id, [FromBody] Clanarina clanarina)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != clanarina.ID_Clanarine) return BadRequest("ID se ne poklapa.");
            var result = _clanaBusiness.Update(clanarina);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var result = _clanaBusiness.Delete(id);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }
    }
}
