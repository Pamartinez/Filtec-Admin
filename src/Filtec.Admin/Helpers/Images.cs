namespace Filtec.Admin.Helpers;

/// <summary>
/// Centralized paths for static images under <c>wwwroot/img</c>.
/// Reference these instead of hard-coding <c>"img/..."</c> string literals
/// (e.g. <c>ImageSrc="@Images.Calculator"</c>).
/// Named <c>Images</c> (not <c>Image</c>) to avoid clashing with <c>AntDesign.Image</c>.
/// </summary>
public static class Images
{
    private const string Root = "img/";

    // Action / button icons
    public const string Add        = Root + "icons8-add-94.png";
    public const string Edit       = Root + "icons8-edit-94.png";
    public const string Delete     = Root + "icons8-delete-94.png";
    public const string Save       = Root + "icons8-save-as-94.png";
    public const string Cancel     = Root + "icons8-cancel-94.png";
    public const string Exit       = Root + "icons8-exit-64.png";
    public const string Refresh    = Root + "icons8-refresh-94.png";
    public const string Excel      = Root + "icons8-excel-96.png";
    public const string Search     = Root + "icons8-search-96.png";
    public const string Calculator = Root + "calculator.png";
    public const string View       = Root + "eye.png";
    public const string Login      = Root + "icons8-login.png";

    // Info / tooltip icons
    public const string Info     = Root + "icons8-info-48.png";
    public const string InfoNote = Root + "info.png";

    // Module / navigation icons
    public const string Catalog     = Root + "icons8-catalog-64.png";
    public const string Package     = Root + "icons8-package-96.png";
    public const string Productos   = Root + "productos.png";
    public const string Materiales  = Root + "materiales.png";
    public const string Formulas    = Root + "formulas.png";
    public const string Proveedores = Root + "proveedores.png";
    public const string Etiquetas   = Root + "etiquetas.png";
    public const string Administracion = Root + "icons8-administration.png";
    public const string Empleados      = Root + "icons8-employee.png";
    public const string Ausencias      = Root + "icons8-warning.png";
}
