using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class AusenciasHandler(JsonStore store) : Handler<Ausencia>(store), IAusenciasHandler
{
    protected override IEnumerable<Ausencia> Sort(IEnumerable<Ausencia> items)
        => items.OrderByDescending(a => a.Date);

    protected override bool Clashes(Ausencia existing, Ausencia item)
        => existing.EmployeeId == item.EmployeeId && existing.Date.Date == item.Date.Date;

    // The SQL column is DATE.
    protected override void Prepare(Ausencia item) => item.Date = item.Date.Date;
}
