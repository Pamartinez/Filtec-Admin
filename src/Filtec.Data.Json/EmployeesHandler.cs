using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class EmployeesHandler(JsonStore store) : Handler<Employee>(store), IEmployeesHandler
{
    protected override IEnumerable<Employee> Sort(IEnumerable<Employee> items)
        => items.OrderBy(e => e.FirstName, NameComparer).ThenBy(e => e.LastName, NameComparer);

    protected override bool Clashes(Employee existing, Employee item)
    {
        var cedula = Digits(item.Cedula);
        return cedula.Length > 0 && cedula == Digits(existing.Cedula);
    }

    protected override bool IsReferenced(JsonSession session, Guid id)
        => session.Table<Ausencia>().Any(a => a.EmployeeId == id);

    protected override void Cascade(JsonSession session, Guid id)
        => session.Modify<UserAccount>().RemoveAll(a => a.EmployeeId == id);

    private static string Digits(string? cedula) => (cedula ?? "").Replace("-", "").Replace(" ", "");
}
