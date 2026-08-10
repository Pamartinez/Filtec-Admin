using Filtec.Data.Interface.Handlers;
using Filtec.Models;

namespace Filtec.Data.Interface;

public interface IPackingHandler : IHandlerWitTags<Packing>, ISaveGuardHandler<Packing>
{
    Task<List<SupplierInfo>> GetSuppliersAsync();
}
