using Filtec.Services.Interface;

namespace Filtec.Formula.Calculator.Suppliers;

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
        checkedListBox.DisplayMember = "Name";
        checkedListBox.ValueMember = "Id";

        foreach (var item in items)
        {
            checkedListBox.Items.Add(item, SuppliersId.Contains(item.Id));
        }

    }

    private void btn_Add_Click(object sender, EventArgs e)
    {
        var results = checkedListBox.CheckedItems.OfType<Models.Supplier>().ToList();
        OnInformationChange.Invoke(this, results); 
        Close();
    }

    private void btn_Close_Click(object sender, EventArgs e)
    {
        Close();
    }
}