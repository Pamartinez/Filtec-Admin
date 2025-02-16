using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Prices.Calculation.Models.BaseItems
{
    public class BaseItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [JsonPropertyOrder(1)]
        public Guid Id { get; set; }

        [JsonPropertyOrder(2)]
        public string Name { get; set; }


        [JsonPropertyOrder(3)]
        public DateTime CreateDateTime { get; set; }

        [JsonPropertyOrder(4)]
        public DateTime UpdateDateTime { get; set; }
    }
}