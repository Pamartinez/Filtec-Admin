using Filtec.Models;

namespace Filtec.Services.Interface;

/// <summary>
/// Coordinates an <see cref="Employee"/> with its optional linked <see cref="UserAccount"/>
/// (1:1). Standalone (not <c>IBaseService</c>) because Add/Update carry the account and the
/// plaintext password, which are hashed and persisted here.
/// </summary>
public interface IEmpleadosService
{
    /// <summary>All employees, each with its <see cref="Employee.Account"/> populated.</summary>
    Task<List<Employee>> GetListAsync();

    /// <summary>A single employee with its account populated, or <c>null</c>.</summary>
    Task<Employee?> GetAsync(Guid id);

    /// <param name="account">The account to create, or <c>null</c> when access is disabled.</param>
    /// <param name="plainPassword">Plaintext password to hash; required when creating an account.</param>
    Task<ServiceResult> AddAsync(Employee employee, UserAccount? account, string? plainPassword);

    /// <param name="account">The desired account state, or <c>null</c> to remove access.</param>
    /// <param name="plainPassword">New plaintext password, or <c>null</c> to keep the current hash.</param>
    Task<ServiceResult> UpdateAsync(Employee employee, UserAccount? account, string? plainPassword);

    /// <summary>Removes an employee and its linked account.</summary>
    Task<ServiceResult> RemoveAsync(Guid id);
}
