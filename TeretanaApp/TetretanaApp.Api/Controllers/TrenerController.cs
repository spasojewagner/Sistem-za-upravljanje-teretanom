using BusinessLayer.Abstract;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TrenerController : ControllerBase
    {
        private readonly ITrenerBusiness _trenerBusiness;

        public TrenerController(ITrenerBusiness trenerBusiness)
        {
            _trenerBusiness = trenerBusiness;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_trenerBusiness.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var trener = _trenerBusiness.Get(id);
            if (trener == null) return NotFound($"Trener sa ID {id} nije pronađen.");
            return Ok(trener);
        }

        [HttpGet("specijalizacija/{spec}")]
        public IActionResult GetBySpecijalizacija(string spec)
            => Ok(_trenerBusiness.GetTreneriBySpecijalizacija(spec));

        [HttpGet("email/{email}")]
        public IActionResult GetByEmail(string email)
        {
            var trener = _trenerBusiness.GetByEmail(email);
            if (trener == null) return NotFound("Trener sa datim emailom nije pronađen.");
            return Ok(trener);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Add([FromBody] Trener trener)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = _trenerBusiness.Add(trener);
            if (!result.Status) return BadRequest(result.Message);
            return CreatedAtAction(nameof(Get), new { id = trener.ID_Trainer }, trener);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] Trener trener)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != trener.ID_Trainer) return BadRequest("ID se ne poklapa.");
            var result = _trenerBusiness.Update(trener);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var result = _trenerBusiness.Delete(id);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }
    }
}
