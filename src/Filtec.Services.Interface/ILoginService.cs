using Filtec.Models;

namespace Filtec.Services.Interface;

/// <summary>
/// Validates login credentials against the stored <see cref="UserAccount"/>. Pure credential
/// check — it never touches <c>HttpContext</c> or issues the auth cookie; the caller (the
/// static-SSR login page) is responsible for <c>SignInAsync</c>.
/// </summary>
public interface ILoginService
{
    /// <summary>
    /// Returns the matching <see cref="UserAccount"/> when the username exists and the password
    /// matches, otherwise <c>null</c>. Never throws for bad input.
    /// </summary>
    Task<UserAccount?> ValidateCredentialsAsync(string userName, string password);
}
