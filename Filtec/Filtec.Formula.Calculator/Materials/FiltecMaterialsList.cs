using System.ComponentModel;
using Data.Interface;
using Prices.Calculation;
using Prices.Calculation.Materials;
using Prices.Calculation.Properties;
using Prices.Calculation.Services;
using Services.Interface;
using Telerik.WinControls.Data;

namespace Filtec.Formula.Calculator.Materials
{
    public partial class FiltecMaterialsList: BaseForm
    {
        private readonly IMaterialesService _materialesService;
        private readonly IUnitOfTypesService _unitOfTypesService;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        private readonly ISearchTagsHandler _searchTagsHandler;
        private BindingList<Prices.Calculation.Models.Material> _dataSource;
        private readonly Dictionary<string, string> _unitTypes;

        public FiltecMaterialsList(IMaterialesService materialesService, IUnitOfTypesService unitOfTypesService, IFormDependencyInjectionInvoker dependencyInjectionInvoker, ISearchTagsHandler searchTagsHandler)
        {
            InitializeComponent();
            _materialesService = materialesService;
            _unitOfTypesService = unitOfTypesService;
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _searchTagsHandler = searchTagsHandler;
            _unitTypes = unitOfTypesService.GetUnitTypes();
            Unidades.DoWork += UnitOfOnDoWork;
            Monto.DoWork += MontoOnDoWork;
        }
        private void MaterialesLista_Load(object sender, EventArgs e)
        {
            var tags = _materialesService.GetAllTags();
            var source = _searchTagsHandler.GetList(tags);
            filter_Tags.AutoCompleteDataSource = new BindingSource(source, string.Empty);
            filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;
            LoadData();
        }

        private object? MontoOnDoWork(object arg)
        {
            if (arg is not Models.MaterialWithSuppliers item) return null;

            return $"{item.Amount} {this._unitOfTypesService.GetUnitOfSymbolDisplayName(item.UnitOf, item.UnitSymbol)}";
        }

        private object? UnitOfOnDoWork(object arg)
        {
            if (arg is not Models.MaterialWithSuppliers item) return null;

            return _unitTypes.GetValueOrDefault(item.UnitOf);
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var form = _dependencyInjectionInvoker.GetForm<Material>();
            form.OnInformationChange += (o, item) =>
            {
                _dataSource.Add(item);
                btn_Remove.Enabled = btn_Edit.Enabled = true;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }



        private void btn_Union_Click(object sender, EventArgs e)
        {
            var currentRow = dgw_Products.CurrentRow;
            if (currentRow is { DataBoundItem: Models.MaterialWithSuppliers item })
            {
                var form = _dependencyInjectionInvoker.GetForm<UnionList>();
                form.MaterialId = item.Id;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            var currentRow = dgw_Products.CurrentRow;
            if (currentRow is { DataBoundItem: Models.MaterialWithSuppliers item })
            {
                var form = _dependencyInjectionInvoker.GetForm<Material>();
                form.MaterialItem = item;
                form.OnInformationChange += (o, ingredient) =>
                {
                    var rowIndex = dgw_Products.CurrentRow.Index;
                    _dataSource[rowIndex] = ingredient;
                };
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            var currentRow = dgw_Products.CurrentRow;
            if (currentRow is { DataBoundItem: Models.MaterialWithSuppliers item })
            {
                var id = item.Id;
                if (_materialesService.CanByDeleted(id))
                {
                    var result = MessageBox.Show(PublicResources.DeleteConfirmation, PublicResources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        var resultDelete = _materialesService.Remove(id);
                        if (resultDelete)
                        {
                            var rowIndex = dgw_Products.CurrentRow.Index;
                            _dataSource.RemoveAt(rowIndex);
                        }
                        else
                        {
                            MessageBox.Show(PublicResources.ErrorDelete, PublicResources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show(PublicResources.MaterialCanNotDelete, PublicResources.CanNotBeDeleted, MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void OnItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            if (checkBox1.Checked)
            {
                waitControl1.Visible = true;
                LoadData();
                waitControl1.Visible = false;
            }
        }

        private void LoadData()
        {
            btn_Union.Enabled = btn_Add.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = false;
            var tags = filter_Tags.Items.Select(item => Guid.Parse(item.Value.ToString())).ToList();
            var products = _materialesService.GetList(tags);
            _dataSource = new BindingList<Prices.Calculation.Models.Material>(products);
            dgw_Products.DataSource = _dataSource;
            btn_Add.Enabled = true;
            btn_Union.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            btn_search.Enabled = !checkBox1.Checked;
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            waitControl1.Visible = true;
            LoadData();
            waitControl1.Visible = false;
        }
    }
}
