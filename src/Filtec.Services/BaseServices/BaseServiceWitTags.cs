using Filtec.Data.Interface.Handlers;
using Filtec.Models.BaseItems;
using Filtec.Services.Interface;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.BaseServices;

public class BaseServiceWitTags<T, H>(H handler, IAccessContext access)
    : BaseService<T, H>(handler, access), IBaseServiceWitTags<T>
    where T : BaseItemWithTags
    where H : IHandlerWitTags<T>
{
    public async Task<List<T>> GetListAsync(List<Guid> tags)
        => await Handler.GetListAsync(tags);

    public async Task<List<Guid>> GetAllTagsAsync()
        => await Handler.GetAllTagsAsync();

}