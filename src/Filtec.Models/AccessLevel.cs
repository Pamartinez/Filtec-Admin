namespace Filtec.Models;

/// <summary>
/// System access level granted to a <see cref="UserAccount"/>. Stored only for now;
/// enforcement (menu/action gating) is wired up in the authentication phase (doc/26).
/// </summary>
public enum AccessLevel
{
    /// <summary>Full access to every module, including Administración.</summary>
    Admin = 1,

    /// <summary>Full access to every module except Administración.</summary>
    Editor = 2,

    /// <summary>Read-only (no add/edit/delete) and no Administración.</summary>
    Viewer = 3,

    /// <summary>Access limited to the Catálogo module.</summary>
    Catalogo = 4
}
