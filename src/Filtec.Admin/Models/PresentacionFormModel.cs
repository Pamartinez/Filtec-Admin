using System.ComponentModel.DataAnnotations;

namespace Filtec.Admin.Models;

public class PresentacionFormModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    [MaxLength(255)]
    public string  Name               { get; set; } = "";

    [MaxLength(3000)]
    public string? Description        { get; set; }

    public Guid    FormulaId          { get; set; }
    public Guid    PackingId          { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "La ganancia no puede ser negativa.")]
    public double  Revenue            { get; set; }

    public bool    IsProfitPercentage { get; set; } = true;

    // Was 1, i.e. a 1 % tax silently pre-filled on every new presentación while a new producto
    // started at 0. Same field, same meaning, so same default.
    [Range(0, 100, ErrorMessage = "El impuesto debe estar entre 0 % y 100 %.")]
    public int     Tax                { get; set; }

    [Range(0, 6, ErrorMessage = "El redondeo debe estar entre 0 y 6 decimales.")]
    public int     Round              { get; set; }
}
