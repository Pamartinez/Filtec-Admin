using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IPresentacionesHandler : IHandlerWitTags<Presentacion>
{
    Task<bool> IsPackingUsedAsync(Guid packingId);
    Task<bool> IsFormulaUsedAsync(Guid formulaId);
}
