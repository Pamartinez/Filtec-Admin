using Data.Interface;
using Data.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Data.Json.Dependency;

// ReSharper disable once CheckNamespace
namespace Data.Dependency
{
    public static class ServicesRegistry
    {
        public static void RegistryHandlers(this IServiceCollection service, IConfiguration configuration)
        {
            var path = configuration.GetSection("FolderPath").Get<string>();
            var folder = new DirectoryInfo(path);
            if (!folder.Exists)
            {
                folder.Create();
            }
            
            service.AddSingleton(new FolderJson { Path = folder.FullName });
            service.AddSingleton<IMaterials, MaterialsHandler>();
            service.AddSingleton<IFormulasHandler, FormulasHandler>();
            service.AddSingleton<IProductosHandler, ProductostHandler>();
            service.AddSingleton<ISearchTagsHandler, SearchTagsHandler>();
            //service.AddSingleton<ISearchTagsMaterialsHandler, SearchTagsMaterialsHandler>();
            //service.AddSingleton<ISearchTagsFormulasHandler, SearchTagsFormulasHandler>();
        }
    }
}