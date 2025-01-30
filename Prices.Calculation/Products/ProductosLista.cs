using System.ComponentModel;
using Prices.Calculation.Services;
using Library;
using Models;
using Services.Interface;
using Telerik.WinControls.Data;

namespace Prices.Calculation.Products
{
    public partial class ProductosLista : BaseForm
    {
        private readonly IProductosService _productosService;
        private readonly IUnitOfTypesService _unitOfTypesService;
        private BindingList<ProductoItem> _dataSource;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        private readonly Dictionary<string, string> _unitTypes;

        public ProductosLista(IProductosService productosService, IUnitOfTypesService unitOfTypesService, IFormDependencyInjectionInvoker dependencyInjectionInvoker)
        {
            InitializeComponent();
            _productosService = productosService;
            this._unitOfTypesService = unitOfTypesService;
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _unitTypes = unitOfTypesService.GetUnitTypes();
            Unidades.DoWork += UnitOfOnDoWork;
            PrecioVenta.DoWork += PrecioVenta_DoWork;
            Price.DoWork += PriceOnDoWork;
            Cantidad.DoWork += CantidadOnDoWork;
        }

        private object? CantidadOnDoWork(object arg)
        {
            if (arg is not ProductoItem item) return null;

            return $"{item.Cantidad} {this._unitOfTypesService.GetUnitOfSymbolDisplayName(item.UnitOf, item.UnitSymbol)}";
        }

        private object? PriceOnDoWork(object arg)
        {
            return arg is not ProductoItem item ? null : item.PrecioBruto.ToCurrency();
        }

        private object? PrecioVenta_DoWork(object arg)
        {
            return arg is not ProductoItem item ? null : item.PrecioVenta.ToCurrency();
        }

        private object? UnitOfOnDoWork(object arg)
        {
            if (arg is not ProductoItem item) return null;

            return _unitTypes.TryGetValue(item.UnitOf, out var unitType) ? unitType : null;
        }

        private void ProductosLista_Load(object sender, EventArgs e)
        {
            filter_Tags.AutoCompleteDataSource = new BindingSource(_productosService.GetAllTag(), string.Empty);
            filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;

            LoadData();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            //var form = _dependencyInjectionInvoker.GetForm<Producto>();
            //form.OnInformationChange += (o, item) =>
            //{
            //    _dataSource.Add(item);
            //    btn_Remove.Enabled = btn_Edit.Enabled = true;
            //};
            //form.StartPosition = FormStartPosition.CenterParent;
            //form.ShowDialog(this);
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            //var currentRow = dgw_Products.CurrentRow;
            //if (currentRow is { DataBoundItem: ProductoItem item })
            //{
            //    var form = _dependencyInjectionInvoker.GetForm<Producto>();
            //    form.ProductoItem = item;
            //    form.OnInformationChange += (o, ingredient) =>
            //    {
            //        var rowIndex = dgw_Products.CurrentRow.Index;
            //        _dataSource[rowIndex] = ingredient;
            //    };
            //    form.StartPosition = FormStartPosition.CenterParent;
            //    form.ShowDialog(this);
            //}
        }

        private void btn_Remove_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(@"Desea borrar el registro?", @"Confirmación", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var currentRow = dgw_Products.CurrentRow;
                if (currentRow is { DataBoundItem: ProductoItem item })
                {
                    var cells = currentRow.Cells;
                    var id = item.Id;
                    _productosService.Remove(id);
                    var rowIndex = dgw_Products.CurrentRow.Index;
                    _dataSource.RemoveAt(rowIndex);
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
            var tags = filter_Tags.Items.Select(item => item.Text).ToHashSet();
            var products = _productosService.GetListWithPrices(tags);
            _dataSource = new BindingList<ProductoItem>(products);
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
