using System.Text.Json.Serialization;

namespace Models.BaseItems
{
    public class BaseItem
    {
        [JsonPropertyOrder(1)]
        public Guid Id { get; set; }

        [JsonPropertyOrder(2)]
        public string Name { get; set; }
    }
}