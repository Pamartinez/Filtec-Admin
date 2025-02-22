using Filtec.Services.Interface;
using Microsoft.Extensions.DependencyInjection;
using BaseServicesRegistry = Services.Dependency.ServicesRegistry;

namespace Filtec.Services.Dependency
{
    public static class ServicesRegistry
    {
        public static void RegistryServices(this IServiceCollection service)
        {
            BaseServicesRegistry.RegistryServices(service);
            service.AddSingleton<IProductosService, ProductosService>();
            service.AddSingleton<IMaterialsWithSuppliersServices, MaterialsWithSuppliersServices>();
            service.AddSingleton<ISuppliersServices, SuppliersServices>();
        }
    }
}
