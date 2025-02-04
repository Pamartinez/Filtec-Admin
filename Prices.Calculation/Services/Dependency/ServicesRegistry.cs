using Services.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace Services.Dependency
{
    public static class ServicesRegistry
    {
        public static void RegistryServices(this IServiceCollection service)
        {
            service.AddSingleton<IUnitOfTypesService, UnitOfTypesService>();
            service.AddSingleton<IConverterService, ConverterService>();
            service.AddSingleton<IMaterialesService, MaterialesService>();
            service.AddSingleton<IFormulasService, FormulasService>();
            service.AddSingleton<IProductosService, ProductosService>();
            service.AddSingleton<ISearchTagsServices, SearchTagsServices>();
        }
    }
}
