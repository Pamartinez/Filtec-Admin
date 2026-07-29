using Filtec.Models;

namespace Filtec.Admin.State;

public class SearchTagsState
{
    public List<SearchTag> Tags { get; private set; } = [];

    public event Action? OnChange;

    public void SetTags(List<SearchTag> tags)
    {
        Tags = tags;
        OnChange?.Invoke();
    }

    public void AddTag(SearchTag tag)
    {
        Tags.Add(tag);
        OnChange?.Invoke();
    }

    public void RemoveTag(Guid id)
    {
        Tags = Tags.Where(t => t.Id != id).ToList();
        OnChange?.Invoke();
    }

    public void UpdateTag(SearchTag updated)
    {
        var idx = Tags.FindIndex(t => t.Id == updated.Id);
        if (idx >= 0) Tags[idx] = updated;
        OnChange?.Invoke();
    }
}
