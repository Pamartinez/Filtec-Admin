using CustomControllers.WindowsForm.Buttons;
using Filtec.Formula.Calculator.Properties;
using Filtec.Formula.Calculator.Services;
using Filtec.Services.Interface;

namespace Filtec.Formula.Calculator.Materials;

public partial class UnionList : BaseForm
{
    private readonly IFormulasService _formulasService;
    private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
    public UnionList(IFormulasService formulasService, IFormDependencyInjectionInvoker dependencyInjectionInvoker)
    {
        _formulasService = formulasService;
        _dependencyInjectionInvoker = dependencyInjectionInvoker;
        InitializeComponent();
    }

    public Guid MaterialId { get; set; }

    private void UnionList_Load(object sender, EventArgs e)
    {
        var items = _formulasService.GetByMaterialId(MaterialId);
        foreach (var item in items)
        {
            var btn_Edit = new ImageButtonMiddleLeft();
            btn_Edit.BackColor = Color.Orange;
            btn_Edit.BackgroundColor = Color.Orange;
            btn_Edit.Text = item.Name;
            btn_Edit.Image = Resources.edit_icon;
            btn_Edit.Tag = item;
            btn_Edit.Size = new Size(592, 77);
            flowLayoutPanel1.Controls.Add(btn_Edit);
            btn_Edit.Click += Btn_Edit_Click;

        }
    }

    private void Btn_Edit_Click(object? sender, EventArgs e)
    {
        var button = (Button)sender;
        var item = (Models.Formula)button.Tag;
        var form = _dependencyInjectionInvoker.GetForm<Formulas.Formula>();
        form.FormulaItem = item;
        form.OnInformationChange += (o, ingredient) =>
        {
            flowLayoutPanel1.Controls.Remove(button);
        };
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog(this);
    }

    private void btn_Close_Click(object sender, EventArgs e)
    {
        Close();
    }
}