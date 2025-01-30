namespace Models
{
    public class BaseItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public HashSet<string> Tags { get; set; } = [];
    }
}