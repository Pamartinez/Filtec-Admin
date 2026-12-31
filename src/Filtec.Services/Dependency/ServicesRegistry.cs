using Filtec.Services.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using JsonData = Filtec.Data.Json.Dependency.ServicesRegistry;
using SqlData = Filtec.Data.Sql.Dependency.ServicesRegistry;

namespace Filtec.Services.Dependency;

public static class ServicesRegistry
{
    /// <summary>Which store <see cref="RegistryServices"/> picks, for the startup log.</summary>
    public static string DescribeDataSource(IConfiguration configuration)
        => UsesSql(configuration) ? "SQL Server" : $"JSON files in {JsonData.ResolveFolder(configuration)}";

    // An unknown value stops startup: a typo must not silently switch to the other store.
    private static bool UsesSql(IConfiguration configuration)
    {
        var source = configuration["DataSource"];
        if (string.IsNullOrWhiteSpace(source) || source.Equals("Json", StringComparison.OrdinalIgnoreCase)) return false;
        if (source.Equals("Sql", StringComparison.OrdinalIgnoreCase)) return true;

        throw new InvalidOperationException($"Unknown DataSource '{source}'. Use 'Json' or 'Sql'.");
    }

    /// <summary>
    /// Registers the service layer <b>and</b> the data handlers it sits on: JSON files by default, SQL Server
    /// with <c>DataSource=Sql</c>.
    /// </summary>
    /// <remarks>
    /// The handler registration lives here rather than in <c>Program.cs</c> so that the web project does
    /// not need a reference to the data projects — and therefore cannot see
    /// <c>Filtec.Data.Interface</c> transitively either. That is what makes "every write goes through a
    /// service" a compile-time fact instead of a convention: a component cannot inject
    /// <c>IMaterialsHandler</c>, because the type is not in scope. <c>ServiceBoundaryTests</c> guards it.
    /// </remarks>
    public static void RegistryServices(this IServiceCollection service, IConfiguration configuration)
    {
        if (UsesSql(configuration))
            SqlData.RegistryHandlers(service, configuration);
        else
            JsonData.RegistryHandlers(service, configuration);

        // Stateless and caller-agnostic: no IAccessContext, so they stay singletons.
        service.AddSingleton<IUnitOfTypesService, UnitOfTypesService>();
        service.AddSingleton<IConverterService, ConverterService>();
        service.AddSingleton<ILoginService, LoginService>();

        // Everything that writes takes IAccessContext, which is per-caller (per circuit or per HTTP
        // request). A singleton holding it would capture the first caller's level for the lifetime of
        // the process, so these have to be scoped. The handlers stay singletons — scoped may depend
        // on singleton, not the reverse.
        service.AddScoped<IMaterialesService, MaterialesService>();
        service.AddScoped<IFormulasService, FormulasService>();
        service.AddScoped<ISearchTagsServices, SearchTagsServices>();
        service.AddScoped<IProductosService, ProductosService>();
        service.AddScoped<ISuppliersServices, SuppliersServices>();
        service.AddScoped<IPackingServices, PackingService>();
        service.AddScoped<IPresentacionesService, PresentacionesService>();
        service.AddScoped<IEmpleadosService, EmpleadosService>();
        service.AddScoped<IAusenciasService, AusenciasService>();

        // Registered here because ExportService is `internal` to this assembly — Program.cs cannot name
        // the concrete type. It is scoped for the same reason as the rest: it composes those services.
        service.AddScoped<IExportService, ExportService>();
    }
}