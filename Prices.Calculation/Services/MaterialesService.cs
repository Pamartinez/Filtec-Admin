using Models;
using Data.Interface;
using Services.Interface;

namespace Services
{
    internal class MaterialesService : BaseServiceWitTags<MaterialItem, IMateriales>, IMaterialesService
    {
        public MaterialesService(IMateriales handler) : base(handler)
        {
        }
    }
}
