using Filtec.Models;

namespace Filtec.Services.Interface;

/// <summary>
/// Coordinates an <see cref="Employee"/> with its optional linked <see cref="UserAccount"/>
/// (1:1). Standalone (not <c>IBaseService</c>) because Add/Update carry the account and the
/// password alongside the employee.
/// <para>
/// Passwords are stored <b>as typed</b>. That is a product decision, not an oversight — see
/// <c>doc/39-app-behavior-map.md</c> §15.14. The column is <c>NVARCHAR(50)</c>, too small for a hash,
/// so introducing hashing is a schema change, not a code change.
/// </para>
/// </summary>
public interface IEmpleadosService
{
    /// <summary>All employees, each with its <see cref="Employee.Account"/> populated.</summary>
    Task<List<Employee>> GetListAsync();

    /// <summary>A single employee with its account populated, or <c>null</c>.</summary>
    Task<Employee?> GetAsync(Guid id);

    /// <param name="account">The account to create, or <c>null</c> when access is disabled.</param>
    /// <param name="plainPassword">The password, stored as typed; required when creating an account.</param>
    Task<ServiceResult> AddAsync(Employee employee, UserAccount? account, string? plainPassword);

    /// <param name="account">The desired account state, or <c>null</c> to remove access.</param>
    /// <param name="plainPassword">New password, or <c>null</c> to keep the stored one.</param>
    Task<ServiceResult> UpdateAsync(Employee employee, UserAccount? account, string? plainPassword);

    /// <summary>Removes an employee and its linked account.</summary>
    Task<ServiceResult> RemoveAsync(Guid id);
}
