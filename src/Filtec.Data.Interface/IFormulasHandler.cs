using Filtec.Data.Interface.Handlers;
using Filtec.Models;
namespace Filtec.Data.Interface;

public interface IFormulasHandler : IHandlerWitTags<Formula>, ISaveGuardHandler<Formula>
{
    Task<List<Formula>> GetByMaterialIdAsync(Guid materialId);
}
