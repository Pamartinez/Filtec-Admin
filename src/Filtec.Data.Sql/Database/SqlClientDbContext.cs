using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Filtec.Data.Sql.Database;

internal class SqlClientDbContext(IOptions<SqlConfiguration> options) : IDbContext
{
    private readonly SqlConfiguration _options = options.Value;
    public int MaxDegreeOfParallelism => _options.MaxDegreeOfParallelism;

    public DbConnection GetConnection()
    {
        var connection = new SqlConnection(_options.ConnectionStrings.SqlServerConnection);
        return connection;
    }
}

public interface IDbContext
{
    int MaxDegreeOfParallelism { get; }
    DbConnection GetConnection();
}
