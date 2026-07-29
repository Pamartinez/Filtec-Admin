using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

public interface IPresentacionesService : IBaseServiceWitTags<Presentacion>
{
    Task<bool> IsPackingUsedAsync(Guid packingId);
    Task<bool> IsFormulaUsedAsync(Guid formulaId);

    /// <summary>Loads a single Presentacion with computed costs/prices and display names populated.</summary>
    Task<Presentacion?> GetEnrichedAsync(Guid id);
}
