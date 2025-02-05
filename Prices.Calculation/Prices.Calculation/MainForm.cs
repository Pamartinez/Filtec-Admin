using Prices.Calculation.Formulas;
using Prices.Calculation.Materials;
using Prices.Calculation.SearchTags;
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

        private void imageButtonMiddleCenter1_Click(object sender, EventArgs e)
        {
            ShowForm<SearchTagsList>();
        }

        private void MdiChild_CheckedChanged(object sender, EventArgs e)
        {
            var size = new Size(1809, 1250);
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
                size = new Size(700, 320);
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

