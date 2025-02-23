using System.ComponentModel;

namespace CustomControllers.WindowsForm
{
    public class WaitControl : Component
    {
        private readonly IContainer components;
        private AlphaGradientPanel _panel;
        public WaitControl()
        {
            _panel = null;
            components = null;
            InitializeComponent();
            _panel = new AlphaGradientPanel
            {
                Gradient = false,
                Corners = Corner.None,
                ImagePosition = ImagePosition.Center,
                ImageAlpha = 100,
                AnimateImage = true,
                ImageSize = new Size(32, 32),
                Dock = DockStyle.Fill,
                Image = Properties.Resources.picture_Image
            };

            var color = new ColorWithAlpha { Alpha = 127, Color = Color.Transparent, Parent = _panel };
            _panel.Colors.Add(color);
        }

        public WaitControl(IContainer container) : this()
        {
            container.Add(this);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components is not null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
        }

        private void MakeInVisible()
        {
            _selectControl.Controls.Remove(_panel);
        }

        private void MakeVisible()
        {
            _selectControl.Controls.Add(_panel);
           // _selectControl.Refresh();
            _panel.BringToFront();
        }

        private Control _selectControl;

        public Control SelectControl
        {
            get { return _selectControl; }
            set { _selectControl = value; }
        }

        private bool _visible;

        public bool Visible
        {
            get { return _visible; }
            set
            {
                _visible = value;
                if (_selectControl is not null)
                {
                    if (value)
                        MakeVisible();
                    else
                        MakeInVisible();
                }
            }
        }

        //public AlphaGradientPanel Panel
        //{
        //    get { return _panel; }
        //}
    }
}
