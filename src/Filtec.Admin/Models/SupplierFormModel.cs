using System.ComponentModel.DataAnnotations;

namespace Filtec.Admin.Models;

public class SupplierFormModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}
