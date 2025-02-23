using System.ComponentModel;
using Filtec.Formula.Calculator.Properties;
using Prices.Calculation;
using Prices.Calculation.Services;
using Services.Interface;
using IFormDependencyInjectionInvoker = Filtec.Formula.Calculator.Services.IFormDependencyInjectionInvoker;

namespace Filtec.Formula.Calculator.SearchTags
{
    public partial class SearchTagsList : BaseForm
    {
        private readonly ISearchTagsServices _searchTagsServices;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        private BindingList<Prices.Calculation.Models.SearchTag> _dataSource;

        public SearchTagsList(ISearchTagsServices searchTagsServices, IFormDependencyInjectionInvoker dependencyInjectionInvoker)
        {
            _searchTagsServices = searchTagsServices;
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            InitializeComponent();
        }

        private void SearchTagsList_Load(object sender, EventArgs e)
        {
            var searchTags = _searchTagsServices.GetList();
            _dataSource = new BindingList<Prices.Calculation.Models.SearchTag>(searchTags);
            dgw_Items.DataSource = _dataSource;
            btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var form = _dependencyInjectionInvoker.GetForm<SearchTag>();
            form.OnInformationChange += (o, item) =>
            {
                _dataSource.Add(item);
                btn_Remove.Enabled = btn_Edit.Enabled = true;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            var currentRow = dgw_Items.CurrentRow;
            if (currentRow is { DataBoundItem: Prices.Calculation.Models.SearchTag item })
            {
                var form = _dependencyInjectionInvoker.GetForm<SearchTag>();
                form.SearchTagItem = item;
                form.OnInformationChange += (o, model) =>
                {
                    var rowIndex = dgw_Items.CurrentRow.Index;
                    _dataSource[rowIndex] = model;
                };
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(Resources.DeleteConfirmation, Resources.Confirmation, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var currentRow = dgw_Items.CurrentRow;
                if (currentRow is { DataBoundItem: Prices.Calculation.Models.SearchTag item })
                {
                    var id = item.Id;
                    _searchTagsServices.Remove(id);
                    var rowIndex = dgw_Items.CurrentRow.Index;
                    _dataSource.RemoveAt(rowIndex);
                }
            }
        }
    }
}
