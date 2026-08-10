using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class SearchTagsServices(ISearchTagsHandler handler, IAccessContext access)
    : SaveGuardService<SearchTag, ISearchTagsHandler>(handler, access), ISearchTagsServices
{
    protected override string DuplicateMessage => "Ya existe una etiqueta con ese nombre.";

    public async Task<List<SearchTag>> GetListAsync(List<Guid> ids) => await Handler.GetListAsync(ids);

    public async Task<List<Guid>> ResolveTagsAsync(List<Guid> existingIds, List<string> newNames)
    {
        var result = new List<Guid>(existingIds);
        if (newNames.Count == 0) return result.Distinct().ToList();

        // Creating a tag here goes straight to the handler, so BaseService.AddAsync's guard never
        // runs — a caller who may not create keeps the ids they already had and creates nothing.
        if (await Access.DenyCreateAsync() is not null)
            return result.Distinct().ToList();

        var allTags = await Handler.GetListAsync();

        foreach (var name in newNames.DistinctBy(n => n.ToLower()))
        {
            var existing = allTags.FirstOrDefault(t =>
                t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (existing is not null)
                result.Add(existing.Id);
            else
            {
                var newTag = new SearchTag { Name = name };
                await Handler.AddAsync(newTag);
                result.Add(newTag.Id);
            }
        }

        return result.Distinct().ToList();
    }
}