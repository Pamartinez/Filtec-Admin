using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Material : BaseItemWithTags
{
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public double Amount { get; set; }
    public double Price { get; set; }
    public double PriceByUnit => Price / Amount;

    [JsonIgnore] public int SupplierCount => Suppliers.Count;

    public string LogicalId => $"{SupplierITem.Material}{LogicalIdNumber}";
    public int LogicalIdNumber { get; set; }
    public List<Guid> Suppliers { get; set; } = [];
}

public class MaterialSupplier: ISupplier
{
    public string Name { get; set; }
    public string LogicalId => $"{SupplierITem.Material}{LogicalIdNumber}";
    public int LogicalIdNumber { get; set; }
}
