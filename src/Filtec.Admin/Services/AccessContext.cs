using System.Security.Claims;
using Filtec.Models;
using Filtec.Services.Interface;
using Microsoft.AspNetCore.Components.Authorization;

namespace Filtec.Admin.Services;

/// <summary>
/// Reads the caller's <see cref="AccessLevel"/> off the auth cookie for the service layer.
/// </summary>
internal sealed class AccessContext(
    IHttpContextAccessor httpContextAccessor,
    AuthenticationStateProvider authenticationStateProvider) : IAccessContext
{
    public async Task<AccessLevel> GetLevelAsync()
    {
        // Two kinds of caller, two sources. An HTTP request (the export routes) has an HttpContext
        // and no circuit; a Blazor circuit has a live AuthenticationStateProvider and, once the
        // initial response is done, no HttpContext. Both read the same cookie principal.
        var user = httpContextAccessor.HttpContext?.User
                   ?? (await authenticationStateProvider.GetAuthenticationStateAsync()).User;

        return LevelOf(user);
    }

    /// <summary>
    /// Anonymous callers get <see cref="AccessLevel.Catalogo"/> — the same least-privilege default
    /// <c>MainLayout</c> applies to the UI. So does an authenticated principal whose AccessLevel
    /// claim is missing or unparseable: a broken claim must never widen access.
    /// </summary>
    private static AccessLevel LevelOf(ClaimsPrincipal? user)
        => user?.Identity?.IsAuthenticated == true
           && Enum.TryParse<AccessLevel>(user.FindFirst("AccessLevel")?.Value, out var level)
            ? level
            : AccessLevel.Catalogo;
}
