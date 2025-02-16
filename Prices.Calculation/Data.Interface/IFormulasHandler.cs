using Data.Interface.Handlers;
using Prices.Calculation.Models;

namespace Data.Interface
{
    public interface IFormulasHandler: IHandlerWitTags<Formula>
    {
        List<Formula> GetByMaterialId(Guid materialId);
    }
}
