using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;
namespace Filtec.Models;

public class Product : BaseItemWithTags, IProduct
{
    public string? Description { get; set; }
    public int Round { get; set; }
    public double Revenue { get; set; }
    public bool IsProfitPercentage { get; set; }
    public double Amount { get; set; }
    public double Tax { get; set; }
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public double GrossPrice { get; set; }

    [JsonIgnore]
    public double SalePrice { get; set; }

    [JsonIgnore]
    public double UnitPrice { get; set; }
    public List<DiscountItem> Discounts { get; set; } = [];
    public List<Guid> Suppliers { get; set; } = [];

    [JsonIgnore]
    public int SupplierCount => Suppliers.Count;
    [JsonIgnore] public int LogicalIdNumber { get; set; }
}