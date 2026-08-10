using System.ComponentModel;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class SearchTageRelationShip: BaseItem
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new string Name { get; set; }
    public Guid SearchTagId { get; set; }
}