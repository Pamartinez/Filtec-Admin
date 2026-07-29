using Filtec.Models;
using Filtec.Services.Interface;

namespace Filtec.Services;

/// <summary>
/// Turns an <see cref="AccessPolicy"/> question into a <see cref="ServiceResult"/>. Each method
/// returns <c>null</c> when the caller may proceed, so a guarded write reads
/// <c>await Access.DenyCreateAsync() ?? await DoTheWorkAsync()</c>.
/// </summary>
internal static class AccessGuard
{
    internal const string DeniedMessage = "No tiene permisos para realizar esta acción.";

    internal static Task<ServiceResult?> DenyCreateAsync(this IAccessContext access, string? moduleKey = null)
        => DenyAsync(access, AccessPolicy.CanCreate, moduleKey);

    internal static Task<ServiceResult?> DenyEditAsync(this IAccessContext access, string? moduleKey = null)
        => DenyAsync(access, AccessPolicy.CanEdit, moduleKey);

    internal static Task<ServiceResult?> DenyDeleteAsync(this IAccessContext access, string? moduleKey = null)
        => DenyAsync(access, AccessPolicy.CanDelete, moduleKey);

    private static async Task<ServiceResult?> DenyAsync(
        IAccessContext access, Func<AccessLevel, bool> permitted, string? moduleKey)
    {
        var level = await access.GetLevelAsync();

        // Editor and Viewer pass CanCreate/CanEdit but must not reach Empleados or Ausencias, so the
        // module check is not redundant with the verb check.
        if (moduleKey is not null && !AccessPolicy.CanAccessModule(level, moduleKey))
            return ServiceResult.Fail(DeniedMessage);

        return permitted(level) ? null : ServiceResult.Fail(DeniedMessage);
    }
}
