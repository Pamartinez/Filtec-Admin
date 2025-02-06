using Models.BaseItems;

namespace Models;

public class ProductItem : BaseItemWithTags, IProduct
{
    public List<DiscountItem> Discounts { get; set; } = [];
    public int Round { get; set; }
    public decimal Revenue { get; set; }
    public bool IsProfitPercentage { get; set; }
    public int Amount { get; set; }
    public decimal Tax { get; set; }
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public decimal GrossPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal UnitPrice { get; set; }
}



public interface IProduct
{
    List<DiscountItem> Discounts { get; set; }
    int Round { get; set; }
     decimal Revenue { get; set; }
     bool IsProfitPercentage { get; set; }
     int Amount { get; set; }
     decimal Tax { get; set; }
     string UnitSymbol { get; set; }
     string UnitOf { get; set; }
     decimal GrossPrice { get; set; }
     decimal SalePrice { get; set; }
     decimal UnitPrice { get; set; }
     string Name { get; set; }
}