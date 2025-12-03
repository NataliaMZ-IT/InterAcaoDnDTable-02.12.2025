namespace DnD.Models.DTO
{
    public class CharacterRequestDTO
    {
        public string Name { get; init; }
        public string Race { get; init; }
        public string Class { get; init; }
        public int Level { get; init; }
        public string Alignment { get; init; }
        public List<string>? Spells { get; set; }
    }
}
