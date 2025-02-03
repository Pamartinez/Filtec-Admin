using Prices.Calculation.Formulas;
using Prices.Calculation.Materials;
using Prices.Calculation.Services;

namespace Prices.Calculation
{
    public partial class MainForm : Form
    {
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;

        public MainForm(IFormDependencyInjectionInvoker dependencyInjectionInvoker)
        {
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            InitializeComponent();
        }


        private void btn_Materials_Click(object sender, EventArgs e)
        {
            ShowForm<MaterialsList>();
        }

        private void btn_Recipe_Click(object sender, EventArgs e)
        {
            ShowForm<FormulaList>();
        }

        private void MdiChild_CheckedChanged(object sender, EventArgs e)
        {
            var size = new Size(1809, 1250);
            if (MdiChild.Checked)
            {
                IsMdiContainer = true;
            }
            else
            {
                IsMdiContainer = false;
                size = new Size(502, 320);
            }

            MinimumSize = size;
            ClientSize = size;
            Width = size.Width;
            Height = size.Height;

            CenterFormOnScreen();
        }

        private void CenterFormOnScreen()
        {
            this.StartPosition = FormStartPosition.Manual; // Ensure manual positioning
            this.Location = new Point(
                (Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2,
                (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2
               
            ); 
        }

        public void ShowForm<T>() where T : BaseForm
        {
            Cursor = Cursors.WaitCursor;
            var doc = _dependencyInjectionInvoker.GetForm<T>();
            if (doc != null)
            {
                var form = MdiChildren.FirstOrDefault(var => var.Text == doc.Text);
                if (form != null)
                {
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
                        Cursor = Cursors.Default;

                    }
                    else
                    {
                        doc.ShowDialog();
                        doc.Activate();
                        doc.Focus();
                    }
                }
                catch (Exception ex)
                {
                }
            }
            Cursor = Cursors.Default;
        }
    }
}

