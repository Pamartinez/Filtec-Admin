using Prices.Calculation.Models;
using Services.Interface.BaseServices;

namespace Services.Interface
{
    public interface IMaterialesService : IBaseServiceWitTags<Material>
    {
        bool CanByDeleted(Guid materialId);
    }
}
