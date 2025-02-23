using Data.Interface;
using Filtec.Formula.Calculator.Export;
using Filtec.Services.Interface;
using Prices.Calculation;
using Prices.Calculation.Services;
using System.ComponentModel;
using Telerik.WinControls.Data;
using Prices.Calculation.Properties;
using IFormDependencyInjectionInvoker = Filtec.Formula.Calculator.Services.IFormDependencyInjectionInvoker;

namespace Filtec.Formula.Calculator.Suppliers
{
    public partial class SuppliersList : BaseForm
    {
        private readonly ISuppliersServices _suppliersServices;
        private readonly ISearchTagsHandler _searchTagsHandler;
        private readonly Export.IExportServices _exportServices;
        private BindingList<Models.Supplier> _dataSource;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        public SuppliersList(ISuppliersServices suppliersServices, ISearchTagsHandler searchTagsHandler, IExportServices exportServices, IFormDependencyInjectionInvoker dependencyInjectionInvoker)
        {
            _suppliersServices = suppliersServices;
            _searchTagsHandler = searchTagsHandler;
            _exportServices = exportServices;
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            InitializeComponent();
        }

        private void SuppliersList_Load(object sender, EventArgs e)
        {
            var tags = _suppliersServices.GetAllTags();
            var source = _searchTagsHandler.GetList(tags);
            filter_Tags.AutoCompleteDataSource = new BindingSource(source, string.Empty);
            filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;
            LoadData();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var form = _dependencyInjectionInvoker.GetForm<Supplier>();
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
            if (currentRow is { DataBoundItem: Models.Supplier item })
            {
                var form = _dependencyInjectionInvoker.GetForm<Supplier>();
                form.Item = item;
                form.OnInformationChange += (o, ingredient) =>
                {
                    var rowIndex = dgw_Items.CurrentRow.Index;
                    _dataSource[rowIndex] = ingredient;
                };
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(PublicResources.DeleteConfirmation, PublicResources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var currentRow = dgw_Items.CurrentRow;
                if (currentRow is { DataBoundItem: Models.Supplier item })
                {
                    var id = item.Id;
                    var resultDelete = _suppliersServices.Remove(id);
                    if (resultDelete)
                    {
                        var rowIndex = dgw_Items.CurrentRow.Index;
                        _dataSource.RemoveAt(rowIndex); 
                        btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
                    }
                    else
                    {
                        MessageBox.Show(PublicResources.ErrorDelete, PublicResources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_Export_Click(object sender, EventArgs e)
        {
            groupBox2.Enabled = false;
            Cursor = Cursors.WaitCursor;
            _exportServices.ExportSupplier();
            Cursor = Cursors.Default;
            groupBox2.Enabled = true;
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            NewMethod();
        }

        private void NewMethod()
        {
            waitControl1.Visible = true;
            Task.Run(() =>
            {
                btn_Add.Invoke(() =>
                {
                    LoadData();
                    waitControl1.Visible = false;
                });
            });
        }

        private void OnItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            if (checkBox1.Checked)
            {
                NewMethod();
            }
        }

        private void LoadData()
        {
            btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = false;
            var tags = filter_Tags.Items.Select(item => Guid.Parse(item.Value.ToString())).ToList();
            var products = _suppliersServices.GetList(tags);
            _dataSource = new BindingList<Models.Supplier>(products);
            dgw_Items.DataSource = _dataSource;
            btn_Add.Enabled = true;
            btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
        }
    }
}
