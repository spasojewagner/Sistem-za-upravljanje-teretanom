using BusinessLayer.Abstract;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RadnikController : ControllerBase
    {
        private readonly IRadnikBusiness _radnikBusiness;

        public RadnikController(IRadnikBusiness radnikBusiness)
        {
            _radnikBusiness = radnikBusiness;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_radnikBusiness.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var r = _radnikBusiness.Get(id);
            if (r == null) return NotFound($"Radnik sa ID {id} nije pronađen.");
            return Ok(r);
        }

        [HttpGet("email/{email}")]
        public IActionResult GetByEmail(string email)
        {
            var r = _radnikBusiness.GetByEmail(email);
            if (r == null) return NotFound("Radnik sa datim emailom nije pronađen.");
            return Ok(r);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Radnik radnik)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = _radnikBusiness.Add(radnik);
            if (!result.Status) return BadRequest(result.Message);
            return CreatedAtAction(nameof(Get), new { id = radnik.ID_Radnika }, radnik);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Radnik radnik)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != radnik.ID_Radnika) return BadRequest("ID se ne poklapa.");
            var result = _radnikBusiness.Update(radnik);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _radnikBusiness.Delete(id);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }
    }
}
