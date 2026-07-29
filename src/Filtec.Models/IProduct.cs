namespace Filtec.Models;

public interface IProduct
{
    List<DiscountItem> Discounts { get; set; }
    int Round { get; set; }
    double Revenue { get; set; }
    bool IsProfitPercentage { get; set; }
    double Amount { get; set; }
    double Tax { get; set; }
    string UnitSymbol { get; set; }
    string UnitOf { get; set; }
    double GrossPrice { get; set; }
    double SalePrice { get; set; }
    double UnitPrice { get; set; }
    string Name { get; set; }
}