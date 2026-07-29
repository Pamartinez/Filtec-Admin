using System.ComponentModel.DataAnnotations;
using Filtec.Models;

namespace Filtec.Admin.Models;

public class FormulaFormModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public double Amount { get; set; }
    public string UnitOf { get; set; } = "";
    public string UnitSymbol { get; set; } = "";

    public static FormulaFormModel From(Formula f) => new()
    {
        Name = f.Name,
        Description = f.Description,
        Amount = f.Amount,
        UnitOf = f.UnitOf,
        UnitSymbol = f.UnitSymbol
    };
}

public class IngredientFormModel
{
    public Guid MaterialId { get; set; }
    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public double Amount { get; set; }
    public string UnitSymbol { get; set; } = "";
    public int Round { get; set; }
}
