using Models;
using Services.Interface.BaseServices;

namespace Services.Interface
{
    public interface IFormulasService : IBaseServiceWitTags<Models.Formula>
    {
        List<Models.Formula> GetListWithPrices(List<Guid> tags);
        List<Formula> GetByMaterialId(Guid materialId);
    }
}