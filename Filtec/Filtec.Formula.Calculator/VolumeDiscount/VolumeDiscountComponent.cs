using System.ComponentModel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Formula.Calculator.Services;
using Filtec.Models;
using Filtec.Services;
using Library;
using Telerik.Windows.Diagrams.Core;

namespace Filtec.Formula.Calculator.VolumeDiscount;

public partial class VolumeDiscountComponent : UserControl
{
    private SortableBindingList<DiscountItem> _dataSourceDescuentoItems;
    [Browsable(false)]
    //[EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IFormDependencyInjectionInvoker DependencyInjectionInvoker { get; set; }

    private IProduct Item { get; set; }

    public VolumeDiscountComponent()
    {
        InitializeComponent();
        AutoScaleMode = AutoScaleMode.None; 
        _dataSourceDescuentoItems = new SortableBindingList<DiscountItem>();
        _dataSourceDescuentoItems.ListChanged +=DataSourceDescuentoItemsOnListChanged;
        HastaColumn.DoWork += HastaColumnOnDoWork;
    }

    public void SetData(List<DiscountItem> discounts, IProduct item)
    {
        Item = item;
        _dataSourceDescuentoItems = new SortableBindingList<DiscountItem>(discounts);
        dgw_Discounts.DataSource = _dataSourceDescuentoItems;
        EnableButtons();
    }

    public List<DiscountItem> GetDiscountItem()
    {
        return _dataSourceDescuentoItems.ToList();
    }

    private void btn_AgregarDescuento_Click(object sender, EventArgs e)
    {
        var form = DependencyInjectionInvoker.GetForm<VolumeDiscount>();
        var last = _dataSourceDescuentoItems.LastOrDefault();
        if (last is not null)
        {
            form.Incrementar(last);
        }
        form.OnInformationChange += (o, ingredient) =>
        {
            _dataSourceDescuentoItems.Add(ingredient);
            _dataSourceDescuentoItems.ApplySort(p => p.From);
            EnableButtons();
            UpdateDiscounts();
        };
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog(this);
    }

    private void btn_ActualizarDescuento_Click(object sender, EventArgs e)
    {
        var selectedRow = dgw_Discounts.CurrentRow;
        if (selectedRow is not null)
        {
            var rowIndex = selectedRow.Index;

            var form = DependencyInjectionInvoker.GetForm<VolumeDiscount>();
            var result = _dataSourceDescuentoItems[rowIndex];
            form.Descuento = result;

            form.OnInformationChange += (o, descuento) =>
            {
                _dataSourceDescuentoItems[rowIndex] = descuento;
                _dataSourceDescuentoItems.ApplySort(p => p.From);
                UpdateDiscounts();
            };

            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }
    }

    private void btn_BorrarDescuento_Click(object sender, EventArgs e)
    {
        var selectedRow = dgw_Discounts.CurrentRow;
        if (selectedRow is not null)
        {
            var rowIndex = selectedRow.Index;
            _dataSourceDescuentoItems.RemoveAt(rowIndex);
        }
        else
        {
            MessageBox.Show(Resources.SelectRowForDelete);
        }

        EnableButtons();
    }


    private void DataSourceDescuentoItemsOnListChanged(object? sender, ListChangedEventArgs e)
    {
        UpdateDiscounts();
    }

    public void UpdateDiscounts(IProduct item)
    {
        Item = item;
        UpdateDiscounts();
    }

    public void UpdateDiscounts()
    {
        if (Item != null)
        {
            _dataSourceDescuentoItems.ForEach(item =>
            {
                item.CalculatePriceDiscount(Item);
            });
            dgw_Discounts.Refresh();
            dgw_Discounts.AutoResizeAllColumns();
        }
    }

    private void EnableButtons()
    {
        btn_ActualizarDescuento.Enabled = btn_BorrarDescuento.Enabled = _dataSourceDescuentoItems.Any();
    }

    private object? HastaColumnOnDoWork(object arg, DataGridViewTextBoxCell cel)
    {
        if (arg is not DiscountItem item) return null;
        return item.To == null ? "∞" : item.To.ToString();
    }
}