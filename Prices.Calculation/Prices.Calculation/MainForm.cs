using Prices.Calculation.Formulas;
using Prices.Calculation.Materials;
using Prices.Calculation.SearchTags;
using Prices.Calculation.Services;

namespace Prices.Calculation
{
    public partial class MainForm : Form
    {
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(IFormDependencyInjectionInvoker dependencyInjectionInvoker) : this()
        {
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
        }

        private void btn_Materials_Click(object sender, EventArgs e)
        {
            ShowForm<MaterialsList> ();
        }

        private void btn_Recipe_Click(object sender, EventArgs e)
        {
            ShowForm<FormulaList>();
        }

        private void imageButtonMiddleCenter1_Click(object sender, EventArgs e)
        {
            ShowForm<SearchTagsList>();
        } 
        
        private void btn_Exportar_Click(object sender, EventArgs e)
        {
            //if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            //{
            //    var result = ExportToExcelHelper.ExportProduct(new ExportConfiguration
            //    {
            //        SavePath = saveFileDialog1.FileName,
            //        Sheets =
            //        [
            //            new()
            //            {
            //                Items = _dataSource.ToList<IProduct>(),
            //                Name = "Sheet1111"
            //            }
            //        ]
            //    }, _unitOfTypesServices);

            //    if (result)
            //    {
            //        MessageBox.Show("Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
        }

        public virtual Size SmallSize { get; } = new(700, 320);

        private void MdiChild_CheckedChanged(object sender, EventArgs e)
        {
            var size = new Size(2127, 1385);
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
                size = SmallSize;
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

