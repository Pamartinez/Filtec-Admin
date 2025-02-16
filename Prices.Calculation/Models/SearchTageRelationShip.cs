using System.ComponentModel;
using System.Text.Json.Serialization;
using Prices.Calculation.Models.BaseItems;

namespace Prices.Calculation.Models;

public class SearchTageRelationShip: BaseItem
{
    [JsonIgnore]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new string Name { get; set; }
    public Guid SearchTagId { get; set; }
}