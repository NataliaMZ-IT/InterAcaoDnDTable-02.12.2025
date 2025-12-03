namespace DnD.Models
{
    public class Character
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Race { get; private set; }
        public string Class { get; private set; }
        public int Level { get; private set; }
        public string Alignment { get; private set; }
        public List<Spell> Spells { get; private set; } = [];

        public Character (string name, string race, string @class, int level, string alignment)
        {
            Id = Guid.NewGuid ();
            Name = name;
            Race = race;
            Class = @class;
            Level = level;
            Alignment = alignment;
        }
    }
}
