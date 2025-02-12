using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable once CheckNamespace
namespace Filtec.Data.Sql.Dependency
{
    public static class ServicesRegistry
    {
        public static void RegistryHandlers(this IServiceCollection service, IConfiguration configuration)
        {
            //service.AddSingleton<IMaterials, MaterialsHandler>();
            //service.AddSingleton<IFormulasHandler, FormulasHandler>();
            //service.AddSingleton<ISearchTagsHandler, SearchTagsHandler>();
            //service.AddSingleton<ISearchTagsMaterialsHandler, SearchTagsMaterialsHandler>();
            //service.AddSingleton<ISearchTagsFormulasHandler, SearchTagsFormulasHandler>();
        }
    }
}