using Filtec.Models;
using Filtec.Services.Interface.BaseServices;
namespace Filtec.Services.Interface;

public interface IFormulasService : IBaseServiceWitTags<Formula>
{
    List<Formula> GetListWithPrices(List<Guid> tags);
    List<Formula> GetByMaterialId(Guid materialId);
}