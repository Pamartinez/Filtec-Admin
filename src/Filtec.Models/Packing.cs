using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Packing : BaseItemWithTags
{
    public string  UnitOf          { get; set; } = "";
    public string  UnitSymbol      { get; set; } = "";
    public double  Capacidad       { get; set; }
    public double  Price           { get; set; }
    public string? Description     { get; set; }

    [JsonIgnore] public int SupplierCount => Suppliers.Count;

    [JsonIgnore] public int    LogicalIdNumber { get; set; }
    public List<Guid> Suppliers   { get; set; } = [];
}
