using CustomControllers.WindowsForm;
using Data.Interface;
using Telerik.WinControls.Data;
using Telerik.WinControls.UI;

namespace Prices.Calculation.Controller
{
    public class AutoCompleteBox: CustomRadAutoCompleteBox
    {
        public ISearchTagsHandler SearchTagsHandler { get; set; }

        public AutoCompleteBox()
        {
            AutoCompleteDisplayMember = "Name";
            AutoCompleteValueMember = "Id";
            Items.CollectionChanged += OnItemsCollectionChanged;
        }

        protected override void OnLoad(Size desiredSize)
        {
            MessageBox.Show("");
            if (SearchTagsHandler != null)
                AutoCompleteDataSource = new BindingSource(SearchTagsHandler.GetList(), string.Empty);
        }

        private void OnItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RadTokenizedTextItemCollection items = sender as RadTokenizedTextItemCollection;
        }
    }
}
