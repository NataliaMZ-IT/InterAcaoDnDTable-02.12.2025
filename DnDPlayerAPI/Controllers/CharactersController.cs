using DnD.Models.DTO;
using DnDPlayerAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace DnDPlayerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharactersController : ControllerBase
    {
        private readonly CharacterService _characterService;

        public CharactersController(CharacterService characterService) {
            _characterService = characterService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCharacter(CharacterRequestDTO character)
        {
            try
            {
                await _characterService.CreateCharacter(character);

                return Created();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> AddCharacterSpell(Guid id, [FromBody] string spell)
        {
            try
            {
                var newSpell = await _characterService.GetSpell(id, spell);

                return Ok(newSpell);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCharacters()
        {
            try
            {
                var characters = await _characterService.GetAllCharacters();
                if (characters.Count < 1)
                    return NotFound("There are no characters registered.");

                return Ok(characters);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
