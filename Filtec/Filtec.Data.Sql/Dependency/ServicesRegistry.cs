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
        public static void RegistryHandlers(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddLogging(logging =>
            {
                logging.ClearProviders(); // Remove default providers
                logging.AddLog4Net("Log4Net/log4net.config"); // Add log4net
            });

            services.Configure<ConnectionStrings>(configuration.GetSection("ConnectionStrings"));
            services.AddSingleton<IApplicationDbContext, ApplicationDbContext>();
            services.AddSingleton<IProductsHandler, ProductsHandler>();
            services.AddSingleton<IMaterialsWithSuppliersHandler, MaterialsWithSuppliersHandler>();
            services.AddSingleton<IFormulasHandler, FormulasHandler>();
            services.AddSingleton<ISearchTagsHandler, SearchTagsHandler>();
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