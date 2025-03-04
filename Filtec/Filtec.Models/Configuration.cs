using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Configuration: BaseItem
{
    public bool MdiChild { get; set; } = true;
    public string Font { get; set; }
}