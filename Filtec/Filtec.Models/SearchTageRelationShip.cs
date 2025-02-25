using System.ComponentModel;
using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class SearchTageRelationShip: BaseItem
{
    [JsonIgnore]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new string Name { get; set; }
    public Guid SearchTagId { get; set; }
}