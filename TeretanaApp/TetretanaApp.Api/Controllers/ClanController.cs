using BusinessLayer.Abstract;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClanController : ControllerBase
    {
        private readonly IClanBusiness _clanBusiness;

        public ClanController(IClanBusiness clanBusiness)
        {
            _clanBusiness = clanBusiness;
        }

        // GET api/clan
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _clanBusiness.GetAll();
            return Ok(result);
        }

        // GET api/clan/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var clan = _clanBusiness.Get(id);
            if (clan == null) return NotFound($"Član sa ID {id} nije pronađen.");
            return Ok(clan);
        }

        // GET api/clan/email/test@email.com
        [HttpGet("email/{email}")]
        public IActionResult GetByEmail(string email)
        {
            var clan = _clanBusiness.GetByEmail(email);
            if (clan == null) return NotFound("Član sa datim emailom nije pronađen.");
            return Ok(clan);
        }

        // GET api/clan/rodjendani?datum=1995-05-15
        [HttpGet("rodjendani")]
        public IActionResult GetByDatumRodjenja([FromQuery] DateTime datum)
        {
            var result = _clanBusiness.GetClanoviByDatumRodjenja(datum);
            return Ok(result);
        }

        // POST api/clan
        [HttpPost]
        [Authorize(Roles = "Admin,Radnik")]
        public IActionResult Add([FromBody] Clan clan)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = _clanBusiness.Add(clan);
            if (!result.Status) return BadRequest(result.Message);

            return CreatedAtAction(nameof(Get), new { id = clan.ID_Clana }, clan);
        }

        // PUT api/clan/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Radnik")]
        public IActionResult Update(int id, [FromBody] Clan clan)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != clan.ID_Clana) return BadRequest("ID se ne poklapa.");

            var result = _clanBusiness.Update(clan);
            if (!result.Status) return BadRequest(result.Message);

            return NoContent();
        }

        // DELETE api/clan/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var result = _clanBusiness.Delete(id);
            if (!result.Status) return BadRequest(result.Message);

            return NoContent();
        }
    }
}
