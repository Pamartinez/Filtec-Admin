namespace Models
{
    public class BaseItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class BaseItemWitTags: BaseItem
    {
        public List<Guid> Tags { get; set; } = [];
    }
}