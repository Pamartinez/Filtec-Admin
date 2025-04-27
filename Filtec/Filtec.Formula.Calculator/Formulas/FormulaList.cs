using System.ComponentModel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Formula.Calculator.Services;
using Filtec.Services.Interface;
using Library;
using Telerik.WinControls.Data;

namespace Filtec.Formula.Calculator.Formulas;

public partial class FormulaList : BaseForm
{
    private readonly IFormulasService _formulasService;
    private BindingList<Models.Formula> _dataSource;
    private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
    private readonly ISearchTagsServices _searchTagsHandler;
    private readonly IExportServices _exportServices;

    public FormulaList(IFormulasService formulasService, IFormDependencyInjectionInvoker dependencyInjectionInvoker, ISearchTagsServices searchTagsHandler, IExportServices exportServices)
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

    private object? GananciaOnDoWork(object arg, DataGridViewTextBoxCell cel)
    {
        if (arg is not Models.Formula item) return null;
        return item.IsProfitPercentage ? item.Revenue.ToPercentage() : item.Revenue.ToCurrency();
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
        var currentRow = dgw_Items.CurrentRow;
        if (currentRow is { DataBoundItem: Models.Formula item })
        {
            var form = _dependencyInjectionInvoker.GetForm<Formula>();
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
            if (currentRow is { DataBoundItem: Models.Formula item })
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


    private void bt_Export_All_Click(object sender, EventArgs e)
    {
        groupBox2.Enabled = false;
        Cursor = Cursors.WaitCursor;
        _exportServices.ExportFormulasSeparate();
        Cursor = Cursors.Default;
        groupBox2.Enabled = true;
    }

    private void btn_search_Click(object sender, EventArgs e)
    {
        NewMethod();
    }

    private void NewMethod()
    {
        dgw_Items.UseWaitCursor = waitControl1.Visible = true;
        Task.Run(() =>
        {
            Invoke(() =>
            {
                LoadData();
                dgw_Items.UseWaitCursor = waitControl1.Visible = false;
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
        bt_Export_All.Enabled = btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = false;
        var tags = filter_Tags.Items.Select(item => Guid.Parse(item.Value.ToString())).ToList();
        var items = _formulasService.GetListWithPrices(tags);
        _dataSource = new BindingList<Models.Formula>(items);
        dgw_Items.DataSource = _dataSource;
        bt_Export_All.Enabled = btn_Export.Enabled = btn_Remove.Enabled = btn_Edit.Enabled = _dataSource.Any();
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
        btn_search.Enabled = !checkBox1.Checked;
    }
}