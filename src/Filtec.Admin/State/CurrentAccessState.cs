using Filtec.Models;

namespace Filtec.Admin.State;

/// <summary>
/// Per-circuit holder for the current access level used to gate the UI. Set by the
/// header "Ver como" role switcher (preview — there is no login yet). Mirrors the
/// <see cref="SearchTagsState"/> OnChange pattern so components can re-render on change.
/// </summary>
public class CurrentAccessState
{
    // Least-privilege default: anonymous visitors get Catálogo-only until MainLayout seeds the
    // real level from the auth cookie (or confirms anonymous).
    public AccessLevel Current { get; private set; } = AccessLevel.Catalogo;

    public event Action? OnChange;

    public void SetAccess(AccessLevel level)
    {
        if (Current == level) return;
        Current = level;
        OnChange?.Invoke();
    }
}
