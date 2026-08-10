using Filtec.Services.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Filtec.Data.Sql.Dependency;

namespace Filtec.Services.Dependency;

public static class ServicesRegistry
{
    /// <summary>
    /// Registers the service layer <b>and</b> the SQL handlers it sits on.
    /// </summary>
    /// <remarks>
    /// The handler registration lives here rather than in <c>Program.cs</c> so that the web project does
    /// not need a reference to <c>Filtec.Data.Sql</c> — and therefore cannot see
    /// <c>Filtec.Data.Interface</c> transitively either. That is what makes "every write goes through a
    /// service" a compile-time fact instead of a convention: a component cannot inject
    /// <c>IMaterialsHandler</c>, because the type is not in scope. <c>ServiceBoundaryTests</c> guards it.
    /// </remarks>
    public static void RegistryServices(this IServiceCollection service, IConfiguration configuration)
    {
        service.RegistryHandlers(configuration);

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