using System.ComponentModel.DataAnnotations;

namespace Filtec.Admin.Models;

public class SearchTagFormModel
{
    [Required(ErrorMessage = "El campo es requerido")]
    public string Name { get; set; } = string.Empty;
}
