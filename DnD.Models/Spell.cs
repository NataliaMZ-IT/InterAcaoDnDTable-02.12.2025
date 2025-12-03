namespace DnD.Models
{
    public class Spell
    {
        public Guid CharacterId { get; private set; }
        public string Name { get; private set; }
        public int Level { get; private set; }
        public string Range { get; private set; }
        public string CastingTime { get; private set; }
        public string Duration { get; private set; }
        public string Description { get; private set; }

        public Spell(Guid id, string name, int level, string range, string castingTime, string duration, string description)
        {
            CharacterId = id;
            Name = name;
            Level = level;
            Range = range;
            CastingTime = castingTime;
            Duration = duration;
            Description = description;
        }
    }
}