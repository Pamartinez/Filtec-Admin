using Filtec.Models.BaseItems;

namespace Filtec.Models;

/// <summary>
/// A Filtec Admin login account, linked 1:1 to an <see cref="Employee"/> via
/// <see cref="EmployeeId"/>. Maps directly onto ASP.NET Core Identity's user store
/// when auth is built (doc/26). Inherits <see cref="BaseItem"/> for the shared handler
/// plumbing; the login name is the explicit <see cref="UserName"/> (not <c>Name</c>).
/// </summary>
public class UserAccount : BaseItem
{
    public Guid EmployeeId { get; set; }

    /// <summary>Login username (the "Usuario" field).</summary>
    public string UserName { get; set; } = "";

    /// <summary>
    /// Plaintext password. WARNING: stored unencrypted by explicit product decision so
    /// admins can view it; this is insecure and should be replaced with hashing when the
    /// authentication phase (doc/26) is implemented.
    /// </summary>
    public string? Password { get; set; }

    public AccessLevel Access { get; set; }
}
