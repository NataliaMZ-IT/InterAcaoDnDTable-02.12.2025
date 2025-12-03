using System.Text.Json.Serialization;

namespace DnD.Models.DTO
{
    public class DnDSpellApi
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("level")]
        public int Level { get; set; }
        [JsonPropertyName("range")]
        public string Range { get; set; }
        [JsonPropertyName("casting_time")]
        public string CastingTime { get; set; }
        [JsonPropertyName("duration")]
        public string Duration { get; set; }
        [JsonPropertyName("desc")]
        public List<string> Description { get; set; }
    }
}
