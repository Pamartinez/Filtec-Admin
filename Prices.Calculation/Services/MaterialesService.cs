using Data.Interface;
using Prices.Calculation.Models;
using Services.Interface;
using Services.BaseServices;

namespace Services
{
    internal class MaterialesService(IMaterials handler) : BaseServiceWitTags<Material, IMaterials>(handler), IMaterialesService
    {
        public bool CanByDeleted(Guid id)
        {
            return Handler.CanByDeleted(id);
        }
    }
}
