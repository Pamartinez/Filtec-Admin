using Models;
using Data.Interface;
using Services.Interface;
using Services.BaseServices;

namespace Services
{
    internal class MaterialesService : BaseServiceWitTags<MaterialItem, IMaterials>, IMaterialesService
    {
        public MaterialesService(IMaterials handler) : base(handler)
        {
        }
    }
}
