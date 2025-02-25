using Filtec.Data.Interface.Handlers;
using Filtec.Models;
namespace Filtec.Data.Interface;

public interface IFormulasHandler: IHandlerWitTags<Formula>
{
    List<Formula> GetByMaterialId(Guid materialId);
}