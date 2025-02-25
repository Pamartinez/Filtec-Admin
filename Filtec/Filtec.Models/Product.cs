using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;
namespace Filtec.Models;

public class Product : BaseItemWithTags, IProduct
{
    public int Round { get; set; }
    public decimal Revenue { get; set; }
    public bool IsProfitPercentage { get; set; }
    public int Amount { get; set; }
    public decimal Tax { get; set; }
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public decimal GrossPrice { get; set; }

    [JsonIgnore]
    public decimal SalePrice { get; set; }

    [JsonIgnore]
    public decimal UnitPrice { get; set; }
    public List<DiscountItem> Discounts { get; set; } = [];
    public List<Guid> Suppliers { get; set; } = [];

    [JsonIgnore]
    public int SupplierCount => Suppliers.Count;
    public string LogicalId => $"{SupplierITem.Product}{LogicalIdNumber}";
    public int LogicalIdNumber { get; set; }
}

public class ProductSupplier: ISupplier
{
    public string Name { get; set; }
    public string LogicalId => $"{SupplierITem.Product}{LogicalIdNumber}";
    public int LogicalIdNumber { get; set; }
}