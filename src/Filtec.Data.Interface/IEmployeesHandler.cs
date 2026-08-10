using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

// Guards, but only the delete half: cédula uniqueness is compared on digits only ("1-0479-0037" must
// clash with "104790037"), which no SQL `=` expresses — EmpleadosService keeps that check.
public interface IEmployeesHandler : ISaveGuardHandler<Employee>
{
}
