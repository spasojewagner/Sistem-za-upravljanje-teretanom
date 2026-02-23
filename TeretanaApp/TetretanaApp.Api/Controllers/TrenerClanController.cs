using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TeretanaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TrenerClanController : ControllerBase
    {
        private readonly ITrenerClanBusiness _trenerClanBusiness;

        public TrenerClanController(ITrenerClanBusiness trenerClanBusiness)
        {
            _trenerClanBusiness = trenerClanBusiness;
        }

        // GET api/trenerclan/trener/1/clanovi
        [HttpGet("trener/{idTrenera}/clanovi")]
        public IActionResult GetClanoviByTrener(int idTrenera)
            => Ok(_trenerClanBusiness.GetClanoviByIdTrenera(idTrenera));

        // GET api/trenerclan/clan/1/treneri
        [HttpGet("clan/{idClana}/treneri")]
        public IActionResult GetTreneriByClana(int idClana)
            => Ok(_trenerClanBusiness.GetTreneriByIdClana(idClana));

        // GET api/trenerclan/exists?idTrener=1&idClan=2
        [HttpGet("exists")]
        public IActionResult Exists([FromQuery] int idTrener, [FromQuery] int idClan)
            => Ok(new { exists = _trenerClanBusiness.Exists(idTrener, idClan) });

        // POST api/trenerclan?idTrener=1&idClan=2
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Add([FromQuery] int idTrener, [FromQuery] int idClan)
        {
            var result = _trenerClanBusiness.Add(idTrener, idClan);
            if (!result.Status) return BadRequest(result.Message);
            return Ok("Veza trener-član uspešno kreirana.");
        }

        // DELETE api/trenerclan?idTrener=1&idClan=2
        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete([FromQuery] int idTrener, [FromQuery] int idClan)
        {
            var result = _trenerClanBusiness.Delete(idTrener, idClan);
            if (!result.Status) return BadRequest(result.Message);
            return NoContent();
        }
    }
}