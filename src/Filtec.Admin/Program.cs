using System.Globalization;
using Filtec.Admin.Components;
using Filtec.Admin.Endpoints;
using Filtec.Admin.Models;
using Filtec.Admin.Services;
using Filtec.Admin.State;
using Filtec.Services.Dependency;
using Filtec.Services.Interface;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;

// es-CR, with "." forced as the thousands separator for both numbers and currency
var culture = new CultureInfo("es-CR");
culture.NumberFormat.CurrencyGroupSeparator = ".";
culture.NumberFormat.NumberGroupSeparator = ".";
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAntDesign();
builder.Services.AddControllers();
builder.Services.Configure<NumberConfiguration>(builder.Configuration.GetSection("NumberConfiguration"));

var dataSource = builder.Configuration["DataSource"];
if (dataSource == "Sql")
    Filtec.Data.Sql.Dependency.ServicesRegistry.RegistryHandlers(builder.Services, builder.Configuration);
else
    Filtec.Data.Json.Dependency.ServicesRegistry.RegistryHandlers(builder.Services, builder.Configuration);

builder.Services.RegistryServices();

// The service layer enforces AccessPolicy on every write, which means it needs to know who is
// calling. AccessContext reads the cookie principal from HttpContext (HTTP requests) or from the
// circuit's AuthenticationStateProvider (interactive components).
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAccessContext, AccessContext>();

builder.Services.AddScoped<IExportService, ExportService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();

builder.Services.AddScoped<SearchTagsState>();
builder.Services.AddScoped<ModalCoordinator>();
builder.Services.AddScoped<CurrentAccessState>();

// Cookie authentication over the custom UserAccount model. No custom AuthenticationStateProvider:
// AddCascadingAuthenticationState surfaces the cookie principal to interactive components, and
// MainLayout seeds CurrentAccessState from the AccessLevel claim on circuit start.
// Development and QA run over plain HTTP on localhost, where an Always cookie is never sent and
// nobody can sign in. Everywhere else the auth cookie is HTTPS-only.
var plainHttpEnvironment = builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("QA");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // There is no login page (login is a popup); land stray redirects on Catálogo.
        options.LoginPath = "/";
        options.AccessDeniedPath = "/";
        options.Cookie.Name = "Filtec.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = plainHttpEnvironment
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        // API calls (e.g. the [Authorize] ExportController) should get a 401, not a redirect
        // to an HTML page, when unauthenticated.
        options.Events.OnRedirectToLogin = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/api"))
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Logging.AddLog4Net("Log4Net/log4net.config");

builder.WebHost.UseStaticWebAssets();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

// Re-execute into /not-found only for browser navigations. Re-execution keeps the original method,
// so a POST that returned 401 (e.g. a failed /Account/login) was re-run as a POST to /not-found —
// a Razor component endpoint requiring antiforgery — and the missing token rewrote the 401 into a
// 400 with an HTML antiforgery body. Opting out per-request via IStatusCodePagesFeature (rather than
// wrapping the middleware in UseWhen) keeps the GET re-execute able to reach the endpoint pipeline;
// inside a UseWhen branch it cannot, and the not-found page renders empty.
app.Use(async (context, next) =>
{
    if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
    {
        var statusCodePages = context.Features.Get<IStatusCodePagesFeature>();
        if (statusCodePages is not null) statusCodePages.Enabled = false;
    }
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapAccountEndpoints();
app.MapControllers();   // ExportController only
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
