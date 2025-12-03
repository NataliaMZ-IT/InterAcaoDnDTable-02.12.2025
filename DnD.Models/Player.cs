namespace DnD.Models
{
    public class Player
    {
        public Guid Id { get; private set; }
        public string Username { get; private set; }
        public string Name { get; private set; }
        public int Age { get; private set; }
        public string Telephone { get; private set; }
        public List<Character> Characters { get; private set; }
    }
}
