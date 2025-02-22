using Prices.Calculation.Formulas;
using Prices.Calculation.Materials;
using Prices.Calculation.SearchTags;
using Prices.Calculation.Services;

namespace Prices.Calculation
{
    public partial class MainForm : Form
    {
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;
        private readonly IIconSetUp _iconSetUp;
        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(IFormDependencyInjectionInvoker dependencyInjectionInvoker, IIconSetUp iconSetUp) : this()
        {
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _iconSetUp = iconSetUp;
            this.Icon = _iconSetUp.GetIcon();
        }

        public virtual void btn_Materials_Click(object sender, EventArgs e)
        {
            ShowForm<MaterialsList>();
        }

        private void btn_Recipe_Click(object sender, EventArgs e)
        {
            ShowForm<FormulaList>();
        }

        private void btn_SearchTags_Click(object sender, EventArgs e)
        {
            ShowForm<SearchTagsList>();
        }

        public virtual Size SmallSize { get; } = new(700, 320);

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

        public virtual void ButtonEnable(bool enable)
        {
            btn_SearchTags.Enabled = btn_Recipe.Enabled = btn_Materials.Enabled = enable;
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
    }
}

