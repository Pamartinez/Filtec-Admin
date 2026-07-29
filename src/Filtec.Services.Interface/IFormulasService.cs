using Filtec.Models;
using Filtec.Services.Interface.BaseServices;
namespace Filtec.Services.Interface;

public interface IFormulasService : IBaseServiceWitTags<Formula>
{
    Task<List<Formula>> GetByMaterialIdAsync(Guid materialId);
}