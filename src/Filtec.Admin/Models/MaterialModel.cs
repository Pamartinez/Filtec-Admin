using System.ComponentModel.DataAnnotations;

namespace Filtec.Admin.Models;

public class MaterialModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "El tipo es requerido.")]
    public string UnitOf { get; set; } = "";

    [Required(ErrorMessage = "La medida es requerida.")]
    public string UnitSymbol { get; set; } = "";

    [Range(0.001, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public double Amount { get; set; }

    [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 1.")]
    public double Price { get; set; }
}
