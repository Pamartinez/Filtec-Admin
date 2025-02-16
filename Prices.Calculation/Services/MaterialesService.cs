using Data.Interface;
using Prices.Calculation.Models;
using Services.Interface;
using Services.BaseServices;

namespace Services
{
    internal class MaterialesService(IMaterialsHandler handler) : BaseServiceWitTags<Material, IMaterialsHandler>(handler), IMaterialesService
    {
        public bool CanByDeleted(Guid id)
        {
            return Handler.CanByDeleted(id);
        }
    }
}
