using Services.Interface;
using System.ComponentModel;
using Telerik.WinControls.Data;
using Library;
using Prices.Calculation;
using Prices.Calculation.Services;
using Data.Interface;
using Filtec.Formula.Calculator.Properties;
using Filtec.Models;
using Filtec.Services.Interface;
using Models;

namespace Filtec.Formula.Calculator.Productos
{
    public partial class ProductosLista : BaseForm
    {
        private readonly IProductosService _productosService;
        private readonly IUnitOfTypesService _unitOfTypesService;
        private readonly ISearchTagsHandler _searchTagsHandler;
        private BindingList<Product> _dataSource;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        private readonly Dictionary<string, string> _unitTypes;
        private readonly IUnitOfTypesService _unitOfTypesServices;

        public ProductosLista(IProductosService productosService, IUnitOfTypesService unitOfTypesService, IFormDependencyInjectionInvoker dependencyInjectionInvoker, ISearchTagsHandler searchTagsHandler, IUnitOfTypesService unitOfTypesServices)
        {
            InitializeComponent();
            _productosService = productosService;
            this._unitOfTypesService = unitOfTypesService;
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _searchTagsHandler = searchTagsHandler;
            _unitOfTypesServices = unitOfTypesServices;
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

            return _unitTypes.TryGetValue(item.UnitOf, out var unitType) ? unitType : null;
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
            var currentRow = dgw_Products.CurrentRow;
            if (currentRow is { DataBoundItem: Product item })
            {
                var form = _dependencyInjectionInvoker.GetForm<Producto>();
                form.ProductoItem = item;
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
            var result = MessageBox.Show(@"Desea borrar el registro?", @"Confirmación", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var currentRow = dgw_Products.CurrentRow;
                if (currentRow is { DataBoundItem: Product item })
                {
                    var id = item.Id;
                    _productosService.Remove(id);
                    var rowIndex = dgw_Products.CurrentRow.Index;
                    _dataSource.RemoveAt(rowIndex);
                }
            }
        }

        private void btn_Export_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var result = ExportToExcelHelper.ExportProduct(new ExportConfiguration
                {
                    SavePath = saveFileDialog1.FileName,
                    Sheets =
                    [
                        new ExportSheet
                        {
                            Items = _dataSource.ToList<IProduct>(),
                            Name = "Productos" +
                                   ""
                        }
                    ]
                }, _unitOfTypesServices, out var exception);

                if (result)
                {
                    MessageBox.Show(Resources.ExportSuccess, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(Resources.ErrorExcel + Environment.NewLine + Environment.NewLine + exception.Message, Resources.Failed, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            btn_Add.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = false;
            var tags = filter_Tags.Items.Select(item => Guid.Parse(item.Value.ToString())).ToList();
            var products = _productosService.GetListWithPrices(tags);
            _dataSource = new BindingList<Product>(products);
            dgw_Products.DataSource = _dataSource;
            btn_Add.Enabled = true;
            btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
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
