using System.ComponentModel.DataAnnotations;

namespace Filtec.Admin.Models;

public class ContactModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    public string Name { get; set; } = "";

    public string Phone { get; set; } = "";

    public string Email { get; set; } = "";
}
