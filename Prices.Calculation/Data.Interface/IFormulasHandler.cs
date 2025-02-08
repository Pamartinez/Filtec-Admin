using Data.Interface.Handlers;
using Models;

namespace Data.Interface
{
    public interface IFormulasHandler: IHandlerWitTags<Formula>
    {
        List<Formula> GetByMaterialId(Guid materialId);
    }
}
