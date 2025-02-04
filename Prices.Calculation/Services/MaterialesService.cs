using Models;
using Data.Interface;
using Services.Interface;

namespace Services
{
    internal class MaterialesService : BaseServiceWitTags<MaterialItem, IMaterials>, IMaterialesService
    {
        public MaterialesService(IMaterials handler) : base(handler)
        {
        }
    }
}
