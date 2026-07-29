namespace Filtec.Admin.Helpers;

/// <summary>
/// User-visible text shared by more than one component. Add here only once a
/// string is genuinely shared, or once it has drifted — single-use labels stay
/// in their component.
/// <para>
/// Labels carry no trailing colon: AntDesign adds one automatically in
/// horizontal Form layout, so it must not be baked into the text.
/// </para>
/// </summary>
public static class UiStrings
{
    /// <summary>Tag tab in every entity modal and the tag filter on list pages.</summary>
    public const string SearchTags = "Etiquetas de Búsqueda";

    public const string AutoSearch = "Búsqueda automática";
}
