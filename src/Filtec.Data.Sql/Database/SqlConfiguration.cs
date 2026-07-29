namespace Filtec.Data.Sql.Database;

internal class SqlConfiguration
{
    public int MaxDegreeOfParallelism { get; set; } = 5;
    public ConnectionStringsData ConnectionStrings { get; set; }

    internal class ConnectionStringsData
    {
        public string SqlServerConnection { get; set; }
        public string PostgreSqlConnection { get; set; }
    }
}
