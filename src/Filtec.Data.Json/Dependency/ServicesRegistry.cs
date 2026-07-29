using Filtec.Data.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Filtec.Data.Json.Dependency;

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
        service.AddSingleton<IMaterialsHandler, MaterialsHandler>();
        service.AddSingleton<IFormulasHandler, FormulasHandler>();
        service.AddSingleton<ISearchTagsHandler, SearchTagsHandler>();
        service.AddSingleton<IProductsHandler, ProductsHandler>();
        service.AddSingleton<ISuppliersHandler, SuppliersHandler>();
        service.AddSingleton<IPackingHandler, PackingHandler>();
        service.AddSingleton<IPresentacionesHandler, PresentacionesHandler>();
        service.AddSingleton<IEmployeesHandler, EmployeesHandler>();
        service.AddSingleton<IUserAccountsHandler, UserAccountsHandler>();
        service.AddSingleton<IAusenciasHandler, AusenciasHandler>();
    }
}