using DnDInfoAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace DnDInfoAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SpellsController : ControllerBase
    {
        private SpellService _spellService;

        public SpellsController(SpellService spellService)
        {
            _spellService = spellService;
        }

        [HttpGet("name")]
        public async Task<IActionResult> Get(string name)
        {
            var response = await _spellService.GetSpell(name);

            if (response == null)
                return NotFound("Spell not found!");

            return Ok(response);
        }
    }
}
