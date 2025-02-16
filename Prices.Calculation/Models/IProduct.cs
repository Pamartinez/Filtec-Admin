namespace Prices.Calculation.Models;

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