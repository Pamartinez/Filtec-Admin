namespace Filtec.Models;

/// <summary>
/// Single source of truth for what each <see cref="AccessLevel"/> may do. Pure logic
/// (no UI/service dependencies) so it can be reused and unit-tested. Read in three places:
/// the UI gating (MainLayout, BaseTable/ListToolbar), the service layer via
/// <c>IAccessContext</c>, and <c>ExportController</c> for HTTP callers.
/// </summary>
public static class AccessPolicy
{
    /// <summary>Module keys of the admin-only "Administración" area (Empleados, Ausencias).</summary>
    public static readonly HashSet<string> AdministracionModules = ["empleados", "ausencias"];

    /// <summary>Module key of the Catálogo module (allowed for every level).</summary>
    public const string CatalogoModule = "catalogo";

    /// <summary>The React version of Catálogo, visible to whoever sees Catálogo.</summary>
    public const string CatalogoReactModule = "catalogo-react";

    /// <summary>The Vue version of Catálogo, visible to whoever sees Catálogo.</summary>
    public const string CatalogoVueModule = "catalogo-vue";

    /// <summary>Whether the level may see/open the given module (by MainLayout menu key).</summary>
    public static bool CanAccessModule(AccessLevel level, string moduleKey) => level switch
    {
        AccessLevel.Admin => true,
        AccessLevel.Editor or AccessLevel.Viewer => !AdministracionModules.Contains(moduleKey),
        AccessLevel.Catalogo => moduleKey is CatalogoModule or CatalogoReactModule or CatalogoVueModule,
        _ => false
    };

    public static bool CanCreate(AccessLevel level) => level is AccessLevel.Admin or AccessLevel.Editor;
    public static bool CanEdit(AccessLevel level)   => level is AccessLevel.Admin or AccessLevel.Editor;
    public static bool CanDelete(AccessLevel level) => level is AccessLevel.Admin or AccessLevel.Editor;
    public static bool CanExport(AccessLevel level) => level is AccessLevel.Admin or AccessLevel.Editor or AccessLevel.Viewer;
}
