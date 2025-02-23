using System.ComponentModel;
using Data.Interface;
using Filtec.Formula.Calculator.Export;
using Filtec.Formula.Calculator.Properties;
using Library;
using Prices.Calculation;
using Prices.Calculation.Services;
using Services.Interface;
using Telerik.WinControls.Data;
using IFormDependencyInjectionInvoker = Filtec.Formula.Calculator.Services.IFormDependencyInjectionInvoker;

namespace Filtec.Formula.Calculator.Formulas;

public partial class FormulaList : BaseForm
{
    private readonly IFormulasService _formulasService;
    private BindingList<Prices.Calculation.Models.Formula> _dataSource;
    private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
    private readonly ISearchTagsHandler _searchTagsHandler;
    private readonly IExportServices _exportServices;

    public FormulaList(IFormulasService formulasService, IFormDependencyInjectionInvoker dependencyInjectionInvoker, ISearchTagsHandler searchTagsHandler, IExportServices exportServices)
    {
        InitializeComponent();
        _formulasService = formulasService;
        _dependencyInjectionInvoker = dependencyInjectionInvoker;
        _searchTagsHandler = searchTagsHandler;
        _exportServices = exportServices;
        Ganancia.DoWork += GananciaOnDoWork;
    }

    private void FormulaLista_Load(object sender, EventArgs e)
    {
        var tags = _formulasService.GetAllTags();
        var source = _searchTagsHandler.GetList(tags);
        filter_Tags.AutoCompleteDataSource = new BindingSource(source, string.Empty);
        filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;
        LoadData();
    }

    private object? GananciaOnDoWork(object arg)
    {
        if (arg is not Prices.Calculation.Models.Formula item) return null;
        return item.IsProfitPercentage ? item.Revenue.ToPercentage() : item.Revenue.ToCurrency();
    }

    private void btn_Add_Click(object sender, EventArgs e)
    {
        var form = _dependencyInjectionInvoker.GetForm<Filtec.Formula.Calculator.Formulas.Formula>();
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
        if (currentRow is { DataBoundItem: Prices.Calculation.Models.Formula item })
        {
            var form = _dependencyInjectionInvoker.GetForm<Filtec.Formula.Calculator.Formulas.Formula>();
            form.FormulaItem = item;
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
        var result = MessageBox.Show(Resources.DeleteConfirmation, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
            var currentRow = dgw_Items.CurrentRow;
            if (currentRow is { DataBoundItem: Prices.Calculation.Models.Formula item })
            {
                var id = item.Id;
                var resultDelete = _formulasService.Remove(id);
                if (resultDelete)
                {
                    var rowIndex = dgw_Items.CurrentRow.Index;
                    _dataSource.RemoveAt(rowIndex);
                    btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
                }
                else
                {
                    MessageBox.Show(Resources.ErrorDelete, Resources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private void btn_Export_Click(object sender, EventArgs e)
    {
        groupBox2.Enabled = false;
        Cursor = Cursors.WaitCursor;
        _exportServices.ExportFormulas();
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
        btn_Export.Enabled =  btn_Remove.Enabled = btn_Edit.Enabled = false;
        var tags = filter_Tags.Items.Select(item => Guid.Parse(item.Value.ToString())).ToList();
        var items = _formulasService.GetListWithPrices(tags);
        _dataSource = new BindingList<Prices.Calculation.Models.Formula>(items);
        dgw_Items.DataSource = _dataSource;
        btn_Add.Enabled = true;
        btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
        btn_search.Enabled = !checkBox1.Checked;
    }
}