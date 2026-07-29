using System.ComponentModel.DataAnnotations;

namespace Filtec.Admin.Models;

public class EmpaqueFormModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    [MaxLength(255)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "El tipo es requerido.")]
    public string UnitOf { get; set; } = "";

    [Required(ErrorMessage = "La medida es requerida.")]
    public string UnitSymbol { get; set; } = "";

    [Required(ErrorMessage = "La capacidad es requerida.")]
    [Range(0.001, double.MaxValue, ErrorMessage = "La capacidad debe ser mayor a 0.")]
    public double Capacidad { get; set; }

    [Required(ErrorMessage = "El precio es requerido.")]
    [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 0.")]
    public double Price { get; set; }

    [MaxLength(3000)]
    public string? Description { get; set; }
}
