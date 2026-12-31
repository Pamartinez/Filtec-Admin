using System.Globalization;
using Filtec.Admin.Components;
using Filtec.Admin.Endpoints;
using Filtec.Admin.Models;
using Filtec.Admin.Services;
using Filtec.Admin.State;
using Filtec.Services.Dependency;
using Filtec.Services.Interface;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics;

// es-CR, with "." forced as the thousands separator for both numbers and currency
var culture = new CultureInfo("es-CR");
culture.NumberFormat.CurrencyGroupSeparator = ".";
culture.NumberFormat.NumberGroupSeparator = ".";
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.https.json", optional: true, reloadOnChange: false);

    // Re-added on purpose. Configuration sources are last-wins, and CreateBuilder already registered
    // environment variables above — so a file added here would silently OUTRANK them, which defeats the
    // documented override in doc/40 §9. Verified the wrong way round first: setting
    // Kestrel__Endpoints__Https__Certificate__Location had no effect at all until this line existed.
    builder.Configuration.AddEnvironmentVariables();
}

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAntDesign();
builder.Services.AddControllers();
builder.Services.Configure<NumberConfiguration>(builder.Configuration.GetSection("NumberConfiguration"));
builder.Services.RegistryServices(builder.Configuration);

// The service layer enforces AccessPolicy on every write, which means it needs to know who is
// calling. AccessContext reads the cookie principal from HttpContext (HTTP requests) or from the
// circuit's AuthenticationStateProvider (interactive components).
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAccessContext, AccessContext>();

// Unset locally so the framework default applies; the container points this at a volume, or every
// redeploy would discard the keys and sign everyone out.
var dataProtectionKeysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrWhiteSpace(dataProtectionKeysPath))
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
        .SetApplicationName("Filtec.Admin");
}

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

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.SetIsOriginAllowed(origin =>
        {
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)) return false;

            return uri.Host is "localhost"
                || uri.Host.Equals("filtectcr.admin.com", StringComparison.OrdinalIgnoreCase)
                || uri.Host.EndsWith(".filtectcr.admin.com", StringComparison.OrdinalIgnoreCase);
        })
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
    });
});


builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Logging.AddLog4Net("Log4Net/log4net.config");

builder.WebHost.UseStaticWebAssets();

var app = builder.Build();

app.Logger.LogInformation("Data source: {DataSource}",
    Filtec.Services.Dependency.ServicesRegistry.DescribeDataSource(app.Configuration));

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.Use(async (context, next) =>
{
    if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
    {
        var statusCodePages = context.Features.Get<IStatusCodePagesFeature>();
        if (statusCodePages is not null) statusCodePages.Enabled = false;
    }
    await next();
});

app.UseCors();
app.UseHttpsRedirection();

// One canonical hostname, or every name in AllowedHosts is its own login session: the auth cookie is
// host-only. Unset outside Production so localhost and the QA harness are left alone. Must stay after
// UseHttpsRedirection: this 301 is permanent and browsers cache it, so the scheme has to be https by
// the time it is emitted.
var canonicalHost = app.Configuration["CanonicalHost"];
if (!string.IsNullOrWhiteSpace(canonicalHost))
{
    app.Use(async (context, next) =>
    {
        var host = context.Request.Host;
        if (!host.Host.Equals(canonicalHost, StringComparison.OrdinalIgnoreCase))
        {
            var target = host.Port.HasValue
                ? new HostString(canonicalHost, host.Port.Value)
                : new HostString(canonicalHost);
            context.Response.Redirect(
                $"{context.Request.Scheme}://{target}{context.Request.PathBase}{context.Request.Path}{context.Request.QueryString}",
                permanent: true);
            return;
        }
        await next();
    });
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapAccountEndpoints();
app.MapControllers();   // ExportController only
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
