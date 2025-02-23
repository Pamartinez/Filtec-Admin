using System.ComponentModel;
using Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;
using Library;
using Prices.Calculation;
using Prices.Calculation.Properties;
using Prices.Calculation.Services;
using Services.Interface;
using Telerik.WinControls.Data;
using IFormDependencyInjectionInvoker = Filtec.Formula.Calculator.Services.IFormDependencyInjectionInvoker;

namespace Filtec.Formula.Calculator.Productos
{
    public partial class ProductosLista : BaseForm
    {
        private readonly IProductosService _productosService;
        private readonly IUnitOfTypesService _unitOfTypesService;
        private readonly ISearchTagsHandler _searchTagsHandler;
        private readonly Export.IExportServices _exportServices;
        private BindingList<Product> _dataSource;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        private readonly Dictionary<string, string> _unitTypes;

        public ProductosLista(IProductosService productosService, IUnitOfTypesService unitOfTypesService, IFormDependencyInjectionInvoker dependencyInjectionInvoker, ISearchTagsHandler searchTagsHandler, Export.IExportServices exportServices)
        {
            InitializeComponent();
            _productosService = productosService;
            _unitOfTypesService = unitOfTypesService;
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _searchTagsHandler = searchTagsHandler;
            _exportServices = exportServices;
            _unitTypes = unitOfTypesService.GetUnitTypes();
            Unidades.DoWork += UnitOfOnDoWork;
            PrecioVenta.DoWork += PrecioVenta_DoWork;
            Price.DoWork += PriceOnDoWork;
            Cantidad.DoWork += CantidadOnDoWork;
        }

        private void ProductosLista_Load(object sender, EventArgs e)
        {
            var tags = _productosService.GetAllTags();
            var source = _searchTagsHandler.GetList(tags);
            filter_Tags.AutoCompleteDataSource = new BindingSource(source, string.Empty);
            filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;
            LoadData();
        }

        private object? CantidadOnDoWork(object arg)
        {
            if (arg is not Product item) return null;

            return $"{item.Amount} {_unitOfTypesService.GetUnitOfSymbolDisplayName(item)}";
        }

        private object? PriceOnDoWork(object arg)
        {
            return arg is not Product item ? null : item.GrossPrice.ToCurrency();
        }

        private object? PrecioVenta_DoWork(object arg)
        {
            return arg is not Product item ? null : item.SalePrice.ToCurrency();
        }

        private object? UnitOfOnDoWork(object arg)
        {
            if (arg is not Product item) return null;

            return _unitTypes.GetValueOrDefault(item.UnitOf);
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var form = _dependencyInjectionInvoker.GetForm<Producto>();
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
            if (currentRow is { DataBoundItem: Product item })
            {
                var form = _dependencyInjectionInvoker.GetForm<Producto>();
                form.ProductoItem = item;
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
                if (currentRow is { DataBoundItem: Product item })
                {
                    var id = item.Id;
                    var resultDelete = _productosService.Remove(id);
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
            _exportServices.ExportProduct();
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
            var products = _productosService.GetListWithPrices(tags);
            _dataSource = new BindingList<Product>(products);
            dgw_Items.DataSource = _dataSource;
            btn_Add.Enabled = true;
            btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            btn_search.Enabled = !checkBox1.Checked;
        }
    }
}
