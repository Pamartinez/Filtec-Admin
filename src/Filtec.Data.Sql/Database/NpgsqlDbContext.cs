using System.Data.Common;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Filtec.Data.Sql.Database;

internal class NpgsqlDbContext(IOptions<SqlConfiguration> options) : IDbContext
{
    private readonly SqlConfiguration _options = options.Value;
    public int MaxDegreeOfParallelism => _options.MaxDegreeOfParallelism;

    public DbConnection GetConnection()
    {
        var connection = new NpgsqlConnection(_options.ConnectionStrings.PostgreSqlConnection);
        return connection;
    }
}
