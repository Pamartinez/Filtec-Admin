using Data.Interface.Handlers;
using Models;

namespace Data.Interface
{
    public interface IMaterials: IHandlerWitTags<Material>
    {
        bool CanByDeleted(Guid materialId);
    }
}