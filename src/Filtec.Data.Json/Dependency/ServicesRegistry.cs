using Filtec.Data.Interface;
using Filtec.Data.Json.Store;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Json.Dependency;

public static class ServicesRegistry
{
    /// <summary><c>FolderPath</c> (default <c>DataBase</c>), relative to the content root.</summary>
    public static string ResolveFolder(IConfiguration configuration)
    {
        var folder = configuration["FolderPath"];
        return Path.GetFullPath(
            string.IsNullOrWhiteSpace(folder) ? "DataBase" : folder,
            configuration["contentRoot"] ?? Directory.GetCurrentDirectory());
    }

    public static void RegistryHandlers(this IServiceCollection services, IConfiguration configuration)
    {
        var folder = ResolveFolder(configuration);
        SampleData.CopyIfEmpty(folder);

        services.AddSingleton(provider => new JsonStore(folder, provider.GetRequiredService<ILogger<JsonStore>>()));
        services.AddSingleton<IProductsHandler, ProductsHandler>();
        services.AddSingleton<IMaterialsHandler, MaterialsHandler>();
        services.AddSingleton<IFormulasHandler, FormulasHandler>();
        services.AddSingleton<ISearchTagsHandler, SearchTagsHandler>();
        services.AddSingleton<ISuppliersHandler, SuppliersHandler>();
        services.AddSingleton<IPackingHandler, PackingHandler>();
        services.AddSingleton<IPresentacionesHandler, PresentacionesHandler>();
        services.AddSingleton<IEmployeesHandler, EmployeesHandler>();
        services.AddSingleton<IUserAccountsHandler, UserAccountsHandler>();
        services.AddSingleton<IAusenciasHandler, AusenciasHandler>();
    }
}
