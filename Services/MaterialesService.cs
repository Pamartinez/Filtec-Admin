using Models;
using Data.Interface;
using Services.Interface;

namespace Services
{
    internal class MaterialesService : BaseService<MaterialItem, IMateriales>, IMaterialesService
    {
        public MaterialesService(IMateriales handler) : base(handler)
        {
        }
    }
}
