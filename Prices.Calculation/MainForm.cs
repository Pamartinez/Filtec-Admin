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

        private void button1_Click(object sender, EventArgs e)
        {
            var form = _dependencyInjectionInvoker.GetForm<MaterialsList>();
        }
    }
}
