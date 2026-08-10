using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;

// ReSharper disable once CheckNamespace
namespace Filtec.Data.Sql.Dependency;

public static class ServicesRegistry
{
    // Logging is deliberately NOT configured here. This used to call ClearProviders() and add log4net,
    // which caused two problems, both only on the Sql path:
    //   * ClearProviders() removed the console provider, so the app wrote nothing to stdout — and with
    //     Handler.ExecuteAsync swallowing every database exception, a bad connection string produced
    //     empty lists and zero diagnostics anywhere. It also silenced `dotnet run`.
    //   * Program.cs already calls AddLog4Net unconditionally, so adding it again attached the
    //     appenders twice and every line was written to the log file twice.
    // Logging is a host concern and belongs in Program.cs, which owns it for both backends.
    public static void RegistryHandlers(this IServiceCollection services, IConfiguration configuration)
    {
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