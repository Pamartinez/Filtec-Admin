using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class ConfigurationHandler(IApplicationDbContext applicationDbContext, ILogger<ConfigurationHandler> logger)
    : Handler<Configuration>(applicationDbContext, logger), IConfigurationHandler
{
    internal override string SqlSelectAll { get; }
    internal override string SqlSelectSingle => "SELECT TOP 1 * FROM Configuration";
    internal override string SqlAdd { get; }
    internal override string SqlUpdate { get; }
    internal override string SqlDelete { get; }
    internal override string SqlDeleteSubQueries { get; }
}