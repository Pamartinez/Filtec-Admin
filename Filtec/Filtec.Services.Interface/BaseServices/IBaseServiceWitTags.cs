using Filtec.Models.BaseItems;

namespace Filtec.Services.Interface.BaseServices;

public interface IBaseServiceWitTags<T> : IBaseService<T> where T : BaseItemWithTags
{
    List<T> GetList(List<Guid> tags);
    List<Guid> GetAllTags();
}