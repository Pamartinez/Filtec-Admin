using Filtec.Formula.Calculator.Export;
using Filtec.Formula.Calculator.Materials;
using Filtec.Formula.Calculator.Productos;
using Filtec.Formula.Calculator.Suppliers;
using Prices.Calculation.Formulas;
using Prices.Calculation.SearchTags;
using Prices.Calculation;
using Prices.Calculation.Services;
using FormulaList = Filtec.Formula.Calculator.Formulas.FormulaList;
using IFormDependencyInjectionInvoker = Filtec.Formula.Calculator.Services.IFormDependencyInjectionInvoker;
using SearchTagsList = Filtec.Formula.Calculator.SearchTags.SearchTagsList;

namespace Filtec.Formula.Calculator
{
    public partial class FiltecMainForm : Form
    {
        private readonly IExportServices _exportServices;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        public FiltecMainForm(IFormDependencyInjectionInvoker dependencyInjectionInvoker, IExportServices exportServices, IIconSetUp iconSetUp) 
        {
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _exportServices = exportServices;
            InitializeComponent();
        }

        public void btn_Materials_Click(object sender, EventArgs e)
        {
            ShowForm<FiltecMaterialsList>();
        }
        private void btn_Suppliers_Click(object sender, EventArgs e)
        {
            ShowForm<SuppliersList>();
        }

        private void btn_Formulas_Click(object sender, EventArgs e)
        {
            ShowForm<FormulaList>();
        }

        private void btn_Products_Click(object sender, EventArgs e)
        {
            ShowForm<ProductosLista>();
        }

        private void btn_SearchTags_Click(object sender, EventArgs e)
        {
            ShowForm<SearchTagsList>();
        }
        private void btn_Export_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            ButtonEnable(false);
            _exportServices.ExportAll();
            Cursor = Cursors.Default;
            ButtonEnable(true);
        }
        private void MdiChild_CheckedChanged(object sender, EventArgs e)
        {
            var size = new Size(1820, 1270);
            if (MdiChild.Checked)
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                IsMdiContainer = true;
                MaximizeBox = true;
            }
            else
            {
                FormBorderStyle = FormBorderStyle.FixedSingle;
                MaximizeBox = false;
                IsMdiContainer = false;
                size = new(1820, 320);
            }

            MinimumSize = size;
            ClientSize = size;
            Width = size.Width;
            Height = size.Height;

            CenterFormOnScreen();
        }

        private void CenterFormOnScreen()
        {
            StartPosition = FormStartPosition.Manual; // Ensure manual positioning
            Location = new Point(
                (Screen.PrimaryScreen.WorkingArea.Width - Width) / 2,
                (Screen.PrimaryScreen.WorkingArea.Height - Height) / 2
            );
        }

        public void ShowForm<T>() where T : BaseForm
        {
            Cursor = Cursors.WaitCursor;
            var doc = _dependencyInjectionInvoker.GetForm<T>();
            if (doc is not null)
            {
                ButtonEnable(false);
                var form = MdiChildren.FirstOrDefault(var => var.Text == doc.Text);
                if (form is not null)
                {
                    ButtonEnable(true);
                    Cursor = Cursors.Default;
                    form.Focus();
                    return;
                }

                try
                {
                    if (MdiChild.Checked)
                    {
                        doc.MdiParent = this;
                        doc.MinimizeBox = false;
                        doc.MaximizeBox = false;
                        doc.FormBorderStyle = FormBorderStyle.FixedToolWindow;
                        doc.Dock = DockStyle.Fill;
                        doc.Show();
                        doc.Update();
                        ButtonEnable(true);
                        Cursor = Cursors.Default;

                    }
                    else
                    {
                        doc.MaximizeBox = true;
                        ButtonEnable(true);
                        Cursor = Cursors.Default;
                        doc.ShowDialog();
                        doc.Activate();
                        doc.Focus();
                    }

                }
                catch (Exception ex)
                {
                }
            }
        }

        public void ButtonEnable(bool enable)
        {
            btn_SearchTags.Enabled = btn_Formulas.Enabled = btn_Materials.Enabled = btn_Suppliers.Enabled = btn_Products.Enabled = btn_Export.Enabled = enable;
        }
    }
}
