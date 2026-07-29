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

        // AJAX login: LoginModal posts here through login.js. On success SignInAsync writes the auth
        // cookie on this response (200) and the browser reloads to pick up the new identity; on
        // failure the 401 lets the popup show an inline error without a page reload.
        //
        // DisableAntiforgery is deliberate. UseAntiforgery would otherwise validate this endpoint
        // because it binds form values — but with prerender:false an anonymous visitor is never
        // issued an antiforgery cookie/token, so there is nothing to pair against and every login
        // would 400. Closing that gap means issuing one for anonymous visitors, which is a change to
        // the auth surface, tracked alongside password hashing.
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
            })
            .DisableAntiforgery();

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
