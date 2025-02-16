using Prices.Calculation.Models.BaseItems;

namespace Data.Interface.Handlers;

public interface IHandlerWitTags<T> : IHandler<T> where T : BaseItemWithTags
{
    List<Guid> GetAllTags();
    List<T> GetList(List<Guid> tags);
}