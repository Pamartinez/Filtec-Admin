using Data.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Filtec.Data.Interface;

// ReSharper disable once CheckNamespace
namespace Filtec.Data.Sql.Dependency
{
    public static class ServicesRegistry
    {
        public static void RegistryHandlers(this IServiceCollection service, IConfiguration configuration)
        {
            service.AddLogging(logging =>
            {
                logging.ClearProviders(); // Remove default providers
                logging.AddLog4Net("Log4Net/log4net.config"); // Add log4net
            });

            service.Configure<ConnectionStrings>(configuration.GetSection("ConnectionStrings"));
            service.AddSingleton<IProductsHandler, ProductsHandler>();
            service.AddSingleton<IApplicationDbContext, ApplicationDbContext>();
            service.AddSingleton<IMaterials, MaterialsHandler>();
            service.AddSingleton<IFormulasHandler, FormulasHandler>();
            service.AddSingleton<ISearchTagsHandler, SearchTagsHandler>();
            //service.AddSingleton<ISearchTagsMaterialsHandler, SearchTagsMaterialsHandler>();
            //service.AddSingleton<ISearchTagsFormulasHandler, SearchTagsFormulasHandler>();
        }
    }

    internal class ApplicationDbContext(IOptions<ConnectionStrings> options) : IApplicationDbContext
    {
        private readonly ConnectionStrings _options = options.Value;

        public SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_options.DefaultConnection);
            return connection;
        }
    }

    public interface IApplicationDbContext
    {
        SqlConnection GetConnection();
    }

    internal class ConnectionStrings
    {
        public string DefaultConnection { get; set; }
    }
}