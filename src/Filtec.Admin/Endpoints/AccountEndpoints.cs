using System.Security.Claims;
using Filtec.Services.Interface;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Filtec.Admin.Endpoints;

/// <summary>
/// Sign-in and sign-out.
/// <para>
/// These cannot live in <c>LoginModal</c> or any other component. The auth cookie is a
/// <c>Set-Cookie</c> response header, and a Blazor Server component runs inside a SignalR circuit
/// whose HTTP response completed long before the user clicked anything — <c>SignInAsync</c> needs an
/// <c>HttpContext</c> whose response has not started, so this has to be a real HTTP endpoint.
/// </para>
/// </summary>
public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        var account = app.MapGroup("/Account");

        // Issues an antiforgery cookie + matching request token to an anonymous visitor, which is what
        // the login POST needs to pair against. Blazor renders with prerender:false, so no component
        // ever emits a token for a signed-out visitor and login.js has nothing to read from the DOM —
        // it calls this first. GetAndStoreTokens sets the cookie on this response; only the request
        // token is returned in the body, which is the whole point of the double-submit pair.
        account.MapGet("/antiforgery", (HttpContext http, IAntiforgery antiforgery) =>
        {
            var tokens = antiforgery.GetAndStoreTokens(http);
            return Results.Ok(new { token = tokens.RequestToken });
        });

        // AJAX login: LoginModal posts here through login.js. On success SignInAsync writes the auth
        // cookie on this response (200) and the browser reloads to pick up the new identity; on
        // failure the 401 lets the popup show an inline error without a page reload.
        //
        // No DisableAntiforgery: a Minimal API endpoint that binds [FromForm] is validated by
        // UseAntiforgery automatically, so the token login.js posts is checked here. A forged
        // cross-site POST cannot read the cookie to forge the matching field, so it 400s.
        account.MapPost("/login", async (
                HttpContext http,
                ILoginService login,
                [FromForm] string userName,
                [FromForm] string password) =>
            {
                var user = await login.ValidateCredentialsAsync(userName, password);
                if (user is null) return Results.Unauthorized();

                List<Claim> claims =
                [
                    new(ClaimTypes.Name, user.UserName),
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Role, user.Access.ToString()),
                    new("AccessLevel", ((int)user.Access).ToString()),
                    new("EmployeeId", user.EmployeeId.ToString()),
                ];
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await http.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));

                return Results.Ok();
            });

        // Logout is a full-page POST from the header form, tearing down the circuit, because
        // SignOutAsync also writes a Set-Cookie header. Validated by hand rather than by
        // UseAntiforgery: this endpoint binds no form values, so the middleware does not cover it,
        // and a forged or missing token must not be able to sign someone out.
        account.MapPost("/logout", async (HttpContext http, IAntiforgery antiforgery) =>
        {
            try
            {
                await antiforgery.ValidateRequestAsync(http);
            }
            catch (AntiforgeryValidationException)
            {
                return Results.BadRequest();
            }

            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.LocalRedirect("/");
        });
    }
}
