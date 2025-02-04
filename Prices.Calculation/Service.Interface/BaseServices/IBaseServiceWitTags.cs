using Models.BaseItems;

namespace Services.Interface.BaseServices
{

    public interface IBaseServiceWitTags<T> : IBaseService<T> where T : BaseItemWithTags
    {
        List<T> GetList(List<Guid> tags);
        List<Guid> GetAllTags();
    }
}