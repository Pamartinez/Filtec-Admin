using CustomControllers.WindowsForm;
using Prices.Calculation.Models;
using Services.Interface;
using System.ComponentModel;

namespace Filtec.Formula.Calculator.Controller;

public class AutoCompleteBox : CustomRadAutoCompleteBox
{
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ISearchTagsServices SearchTagsServices { get; set; }
    private List<SearchTag> Source = new();

    public void SetAutoCompleteDataSource()
    {
        if (SearchTagsServices is not null)
        {
            Source = SearchTagsServices.GetList();
            AutoCompleteDataSource = new BindingSource(Source, string.Empty);
        }
    }

    public List<Guid> GetAllTagsIds()
    {
        var results = Items.Where(p => p.Value is not null).Select(p => Guid.Parse(p.Value.ToString())).ToList();
        var newItems = Items.Where(p => p.Value == null).DistinctBy(p=>p.Text.ToLower());
        if (newItems.Any())
        {
            foreach (var item in newItems)
            {
                var searchTags = new SearchTag { Name = item.Text };
                SearchTagsServices.Add(searchTags);
                Source.Add(searchTags);
                results.Add(searchTags.Id);
            }

            AutoCompleteDataSource = new BindingSource(Source, string.Empty);
        }

        return results.Distinct().ToList();
    }

}
