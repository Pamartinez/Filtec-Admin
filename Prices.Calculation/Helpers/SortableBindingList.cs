using System.ComponentModel;

namespace Prices.Calculation.Helpers;

public class SortableBindingList<T> : BindingList<T>
{

    public SortableBindingList()
    {
    }

    public SortableBindingList(IList<T> list) : base(list)
    {
        
    }


    private bool isSortedValue;
    private ListSortDirection sortDirectionValue;

    protected override bool SupportsSortingCore => true;
    protected override bool IsSortedCore => isSortedValue;
    protected override ListSortDirection SortDirectionCore => sortDirectionValue;

    // Use a Func<T, TKey> as a key selector
    public void ApplySort<TKey>(Func<T, TKey> keySelector, ListSortDirection direction = ListSortDirection.Ascending)
    {
        if (this.Items is List<T> items)
        {
            if (direction == ListSortDirection.Ascending)
            {
                items.Sort((x, y) => Comparer<TKey>.Default.Compare(keySelector(x), keySelector(y)));
            }
            else
            {
                items.Sort((x, y) => Comparer<TKey>.Default.Compare(keySelector(y), keySelector(x)));
            }

            isSortedValue = true;
            sortDirectionValue = direction;

            // Fire ListChanged event so the UI can update
            OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
        }
    }

    protected override void RemoveSortCore()
    {
        isSortedValue = false;
    }
}