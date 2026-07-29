using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;

// ReSharper disable once CheckNamespace
namespace Filtec.Data.Sql.Dependency;

public static class ServicesRegistry
{
    public static void RegistryHandlers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddLogging(logging =>
        {
            logging.ClearProviders(); // Remove default providers
            logging.AddLog4Net("Log4Net/log4net.config"); // Add log4net
        });

        services.Configure<SqlConfiguration>(configuration.GetSection("SqlConfiguration"));
        services.AddSingleton<IDbContext, SqlClientDbContext>();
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