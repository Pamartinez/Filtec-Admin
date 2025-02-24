using Filtec.Services.Interface;
using Prices.Calculation;

namespace Filtec.Formula.Calculator.Suppliers
{
    public partial class ManageSuppliers : BaseForm
    {
        private readonly ISuppliersServices _suppliersServices;
        public event EventHandler<List<Models.Supplier>> OnInformationChange;
        public List<Guid> SuppliersId { get; set; } = new();
        public ManageSuppliers(ISuppliersServices suppliersServices)
        {
            _suppliersServices = suppliersServices;
            InitializeComponent();
        }

        private void ManageSuppliers_Load(object sender, EventArgs e)
        {
            var items = _suppliersServices.GetList();
            foreach (var item in items)
            {
                var node = new TreeNode(item.Name)
                {
                    Tag = item,
                    Checked = SuppliersId.Contains(item.Id)
                };
                treeView1.Nodes.Add(node);
            }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var results = (from TreeNode node in treeView1.Nodes where node.Checked select (Models.Supplier)node.Tag).ToList();
            OnInformationChange.Invoke(this, results); 
            Close();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
