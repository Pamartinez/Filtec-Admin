using Models;

namespace Services.Interface
{

    public interface IBaseServiceWitTags<T> :IBaseService<T> where T : BaseItem
    {
        List<T> GetList(List<Guid> tags);
    }
}