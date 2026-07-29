using Filtec.Services.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace Filtec.Services.Dependency;

public static class ServicesRegistry
{
    public static void RegistryServices(this IServiceCollection service)
    {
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
    }
}