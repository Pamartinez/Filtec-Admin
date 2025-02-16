using Prices.Calculation.Models;
using Services.Interface.BaseServices;

namespace Services.Interface
{
    public interface IFormulasService : IBaseServiceWitTags<Formula>
    {
        List<Formula> GetListWithPrices(List<Guid> tags);
        List<Formula> GetByMaterialId(Guid materialId);
    }
}