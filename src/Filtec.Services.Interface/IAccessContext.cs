using Filtec.Models;

namespace Filtec.Services.Interface;

/// <summary>
/// The caller's <see cref="AccessLevel"/>, as the service layer sees it. Implemented in the host
/// (Filtec.Admin) because only the host knows how the caller was authenticated; the services depend
/// on this abstraction so <see cref="AccessPolicy"/> can be enforced below the UI.
/// </summary>
/// <remarks>
/// The UI gates buttons, but a Blazor Server client can dispatch an event straight at a handler that
/// is merely <c>Disabled</c> — the delegate is still in the render tree. So the UI cannot be the only
/// enforcement point, and every write goes through <see cref="BaseServices.IBaseService{T}"/> or an
/// explicit check in the services that don't inherit it.
/// </remarks>
public interface IAccessContext
{
    /// <summary>The caller's level, or <see cref="AccessLevel.Catalogo"/> when anonymous.</summary>
    Task<AccessLevel> GetLevelAsync();
}
