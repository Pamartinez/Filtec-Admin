using BaseServicesRegistry = Data.Json.Data.Dependency.ServicesRegistry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Filtec.Data.Interface;
using Filtec.Data.Json;
using Data.Interface;

// ReSharper disable once CheckNamespace
namespace Filtec.Data.Dependency
{
    public static class ServicesRegistry
    {
        public static void RegistryHandlers(this IServiceCollection service, IConfiguration configuration)
        {
            BaseServicesRegistry.RegistryHandlers(service, configuration);
            service.AddSingleton<IMaterialsHandler, MaterialsWithSuppliersHandler>();
            service.AddSingleton<IProductsHandler, ProductsHandler>();
            service.AddSingleton<ISuppliersHandler, SuppliersHandler>();
        }
    }
}