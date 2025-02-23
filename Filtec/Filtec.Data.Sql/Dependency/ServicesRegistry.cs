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

            services.Configure<SqlConfiguration>(configuration.GetSection("SqlConfiguration"));
            services.AddSingleton<IApplicationDbContext, ApplicationDbContext>();
            services.AddSingleton<IProductsHandler, ProductsHandler>();
            services.AddSingleton<IMaterialsHandler, MaterialsWithSuppliersHandler>();
            services.AddSingleton<IFormulasHandler, FormulasHandler>();
            services.AddSingleton<ISearchTagsHandler, SearchTagsHandler>();
            services.AddSingleton<ISuppliersHandler, SuppliersHandler>();
        }
    }

    internal class ApplicationDbContext(IOptions<SqlConfiguration> options) : IApplicationDbContext
    {
        private readonly SqlConfiguration _options = options.Value;
        public int MaxDegreeOfParallelism => _options.MaxDegreeOfParallelism;

        public SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_options.ConnectionStrings.DefaultConnection);
            return connection;
        }
    }

    public interface IApplicationDbContext
    {
        int MaxDegreeOfParallelism { get; }
        SqlConnection GetConnection();
    }

    internal class SqlConfiguration
    {
        public int MaxDegreeOfParallelism { get; set; } = 5;
        public ConnectionStringsData ConnectionStrings { get; set; }

        internal class ConnectionStringsData
        {
            public string DefaultConnection { get; set; }
        }
    }
}