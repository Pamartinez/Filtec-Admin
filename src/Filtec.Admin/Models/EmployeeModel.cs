using System.ComponentModel.DataAnnotations;
using Filtec.Models;

namespace Filtec.Admin.Models;

public class EmployeeModel
{
    [Required(ErrorMessage = "El nombre es requerido.")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "El primer apellido es requerido.")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "El segundo apellido es requerido.")]
    public string SecondLastName { get; set; } = "";

    [Required(ErrorMessage = "La cédula es requerida.")]
    public string Cedula { get; set; } = "";

    [Required(ErrorMessage = "El celular es requerido.")]
    public string Celular { get; set; } = "";

    [Required(ErrorMessage = "El salario es requerido.")]
    public decimal Salary { get; set; }

    /// <summary>Hire date (Fecha de ingreso); required, validated in the modal.</summary>
    public DateTime? HireDate { get; set; }

    /// <summary>Exit date (Fecha de salida); enabled + required only when the employee is inactive.</summary>
    public DateTime? ExitDate { get; set; }

    /// <summary>New employees default to active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>When true, payroll uses the reduced CCSS rate (6.5%) instead of 10.83%.</summary>
    public bool ReducedCcss { get; set; }

    /// <summary>When true, the account fields (Usuario/Contraseña/Acceso) are enabled and required.</summary>
    public bool HasAdminAccess { get; set; }

    public string UserName { get; set; } = "";

    /// <summary>The password as typed. Stored verbatim — see <c>UserAccount.Password</c>.</summary>
    public string Password { get; set; } = "";

    /// <summary>Confirmation of <see cref="Password"/>; must match before saving.</summary>
    public string Confirm { get; set; } = "";

    public AccessLevel? Access { get; set; }
}
