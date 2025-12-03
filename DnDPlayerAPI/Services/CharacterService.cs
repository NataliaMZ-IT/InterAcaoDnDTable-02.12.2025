using DnD.Models;
using DnD.Models.DTO;
using DnDPlayerAPI.Repositories;
using System.Text.Json;

namespace DnDPlayerAPI.Services
{
    public class CharacterService
    {
        private readonly JsonSerializerOptions _options =
            new() { PropertyNameCaseInsensitive = true };
        private readonly CharacterRepository _characterRepository;
        public CharacterService(CharacterRepository characterRepository) 
        {
            _characterRepository = characterRepository;
        }

        public async Task CreateCharacter(CharacterRequestDTO character)
        {
            var newCharacter = new Character(
                character.Name, 
                character.Race, 
                character.Class, 
                character.Level, 
                character.Alignment);

            await _characterRepository.CreateCharacter(newCharacter);

            if (character.Spells is not null)
            {
                foreach (var spell in character.Spells)
                {
                    var spellFound = await GetSpell(newCharacter.Id, spell);

                    if (spellFound is null)
                        continue;

                    var newSpell = new Spell(
                        newCharacter.Id,
                        spellFound.Name, 
                        spellFound.Level, 
                        spellFound.Range, 
                        spellFound.CastingTime, 
                        spellFound.Duration, 
                        spellFound.Description.First());

                    await _characterRepository.AddSpell(newSpell);

                    newCharacter.Spells.Add(newSpell);
                }
            }
        }

        public async Task<DnDSpellApi?> GetSpell(Guid id, string name)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://www.dnd5eapi.co/api/2014/spells/");
            var response = await client.GetAsync(name.ToLower().Replace(" ", "-"));

            if (response.Content == null)
                return null;

            var spelljson = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<DnDSpellApi>(spelljson, _options);
        }

        public async Task<List<CharacterRequestDTO>> GetAllCharacters()
        {
            return await _characterRepository.GetAllCharacters();
        }
    }
}
