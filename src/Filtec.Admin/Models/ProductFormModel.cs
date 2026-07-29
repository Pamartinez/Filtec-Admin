using System.ComponentModel.DataAnnotations;
using Filtec.Models;

namespace Filtec.Admin.Models;

public class ProductFormModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser al menos ₡1.")]
    public double GrossPrice { get; set; }

    // Percentage mode stores a fraction (1 = 100 %); Neto mode stores colones, so the upper bound is
    // only meaningful for the former and is left to the UI. Negative margin, negative tax and
    // negative rounding were all accepted before.
    [Range(0, double.MaxValue, ErrorMessage = "La ganancia no puede ser negativa.")]
    public double? Revenue { get; set; }

    public bool IsProfitPercentage { get; set; } = true;

    [Range(0, 100, ErrorMessage = "El impuesto debe estar entre 0 % y 100 %.")]
    public int Tax { get; set; }

    [Range(0, 6, ErrorMessage = "El redondeo debe estar entre 0 y 6 decimales.")]
    public int Round { get; set; }
    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public double Amount { get; set; }
    public string UnitOf { get; set; } = "";
    public string UnitSymbol { get; set; } = "";

    public static ProductFormModel From(Product p) => new()
    {
        Name = p.Name,
        Description = p.Description,
        GrossPrice = p.GrossPrice,
        Revenue = p.Revenue,
        IsProfitPercentage = p.IsProfitPercentage,
        Tax = (int)Math.Round(p.Tax * 100),
        Round = p.Round,
        Amount = p.Amount,
        UnitOf = p.UnitOf,
        UnitSymbol = p.UnitSymbol,
    };
}
