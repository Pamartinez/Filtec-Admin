using System.ComponentModel;
using Data.Interface;
using Library;
using Models;
using Prices.Calculation.Properties;
using Prices.Calculation.Services;
using Services.Interface;
using Telerik.WinControls.Data;

namespace Prices.Calculation.Formulas;

public partial class FormulaList : BaseForm
{
    private readonly IFormulasService formulasService;
    private BindingList<Models.Formula> _dataSource;
    private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
    private readonly ISearchTagsHandler _searchTagsHandler;
    private readonly IUnitOfTypesService _unitOfTypesServices;

    public FormulaList(IFormulasService formulasService, IFormDependencyInjectionInvoker dependencyInjectionInvoker, ISearchTagsHandler searchTagsHandler, IUnitOfTypesService unitOfTypesServices)
    {
        InitializeComponent();
        this.formulasService = formulasService;
        _dependencyInjectionInvoker = dependencyInjectionInvoker;
        _searchTagsHandler = searchTagsHandler;
        _unitOfTypesServices = unitOfTypesServices;
        Ganancia.DoWork += GananciaOnDoWork;
        PrecioBruto.DoWork += PrecioBrutoOnDoWork;
        PrecioVenta.DoWork += PrecioVenta_DoWork;
        PrecioUnidad.DoWork += PrecioUnidadOnDoWork;
    }

    private void FormulaLista_Load(object sender, EventArgs e)
    {
        var tags = formulasService.GetAllTags();
        var source = _searchTagsHandler.GetList(tags);
        filter_Tags.AutoCompleteDataSource = new BindingSource(source, string.Empty);
        filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;
        LoadData();
    }

    private object? GananciaOnDoWork(object arg)
    {
        if (arg is not Models.Formula item) return null;
        return item.IsProfitPercentage ? $"{item.Revenue}%" : item.Revenue.ToCurrency();
    }

    private void btn_Add_Click(object sender, EventArgs e)
    {
        var form = _dependencyInjectionInvoker.GetForm<Formula>();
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
        if (currentRow is { DataBoundItem: Models.Formula item })
        {
            var form = _dependencyInjectionInvoker.GetForm<Formula>();
            form.FormulaItem = item;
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
        var result = MessageBox.Show(Resources.DeleteConfirmation, Resources.Confirmation, MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
            var currentRow = dgw_Products.CurrentRow;
            if (currentRow is { DataBoundItem: Models.Formula item })
            {
                var id = item.Id;
                formulasService.Remove(id);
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
                        Name = "Formulas"
                    }
                ]
            }, _unitOfTypesServices,out var exception);

            if (result)
            {
                MessageBox.Show(Resources.ExportSuccess, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(Resources.ErrorExcel + Environment.NewLine+ Environment.NewLine + exception.Message, Resources.Failed, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        btn_Export.Enabled = btn_Add.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = false;
        var tags = filter_Tags.Items.Select(item => Guid.Parse(item.Value.ToString())).ToList();
        var items = formulasService.GetListWithPrices(tags);
        _dataSource = new BindingList<Models.Formula>(items);
        dgw_Products.DataSource = _dataSource;
        btn_Add.Enabled = true;
        btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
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

    private object? PrecioUnidadOnDoWork(object arg)
    {
        return arg is not Models.Formula item ? null : item.UnitPrice.ToCurrency();
    }

    private object? PrecioVenta_DoWork(object arg)
    {
        return arg is not Models.Formula item ? null : item.SalePrice.ToCurrency();
    }

    private object? PrecioBrutoOnDoWork(object arg)
    {
        return arg is not Models.Formula item ? null : item.GrossPrice.ToCurrency();
    }
}