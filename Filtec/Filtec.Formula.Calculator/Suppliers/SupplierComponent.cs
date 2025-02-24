using System.ComponentModel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Formula.Calculator.Services;
using Filtec.Services.Interface;
using Library;

namespace Filtec.Formula.Calculator.Suppliers
{
    public partial class SupplierComponent : UserControl
    {
        private SortableBindingList<Models.Supplier> _dataSourceSuppliers;

        [Browsable(false)] 
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ISuppliersServices SuppliersServices { get; set; }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormDependencyInjectionInvoker DependencyInjectionInvoker { get; set; }
        public SupplierComponent()
        {
            InitializeComponent();
            AutoScaleMode = AutoScaleMode.None; 
            _dataSourceSuppliers = new SortableBindingList<Models.Supplier>();
        }

        public void SetData(List<Guid> suppliersIds)
        {
            var suppliers = (suppliersIds?.Any()?? false) ? SuppliersServices.GeList(suppliersIds) : new List<Models.Supplier>();
            SetDataSource(suppliers);
        }

        private void SetDataSource(List<Models.Supplier> suppliers)
        {
            _dataSourceSuppliers = new SortableBindingList<Models.Supplier>(suppliers);
            dgw_Suppliers.DataSource = _dataSourceSuppliers;
            EnableButtons();
        }

        public List<Guid> GetSuppliersIds()
        {
            return _dataSourceSuppliers.Select(p => p.Id).ToList();
        }

        private void btn_AgregarSuppliers_Click(object sender, EventArgs e)
        {
            var form = DependencyInjectionInvoker.GetForm<ManageSuppliers>();
            form.SuppliersId = GetSuppliersIds();
            form.OnInformationChange += (o, items) =>
            {
                _dataSourceSuppliers.Clear();
                foreach (var item in items)
                {
                    _dataSourceSuppliers.Add(item);
                }
                EnableButtons();
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void btn_BorrarSuppliers_Click(object sender, EventArgs e)
        {
            var selectedRow = dgw_Suppliers.CurrentRow;
            if (selectedRow is not null)
            {
                var rowIndex = selectedRow.Index;
                _dataSourceSuppliers.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show(Resources.SelectRowForDelete);
            }

            EnableButtons();
        }

        private void btn_DetailsSuppliers_Click(object sender, EventArgs e)
        {
            var currentRow = dgw_Suppliers.CurrentRow;
            if (currentRow is { DataBoundItem: Models.Supplier item })
            {
                var form = DependencyInjectionInvoker.GetForm<Supplier>();
                form.Item = item;
                form.OnInformationChange += (o, ingredient) =>
                {
                    var rowIndex = dgw_Suppliers.CurrentRow.Index;
                    _dataSourceSuppliers[rowIndex] = ingredient;
                };
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }
        private void EnableButtons()
        {
            btn_BorrarSuppliers.Enabled = btn_DetailsSuppliers.Enabled = _dataSourceSuppliers.Any();
        }
    }
}
