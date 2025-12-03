using System.Text.Json;
using DnD.Models;

namespace DnDInfoAPI.Services
{
    public class SpellService
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _options =
            new() { PropertyNameCaseInsensitive = true};

        public SpellService(HttpClient client)
        {
            _client = client;
        }
        
        public async Task<DnDSpellApi?> GetSpell(string name)
        {
            var response = await _client.GetAsync(name.ToLower().Replace(" ", "-"));

            if (response.Content == null) 
                return null;

            var spelljson = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<DnDSpellApi>(spelljson, _options);
        }
    }
}
