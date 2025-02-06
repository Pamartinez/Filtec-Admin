using Filtec.Formula.Calculator.Productos;
using Prices.Calculation;
using Prices.Calculation.Services;

namespace Filtec.Formula.Calculator
{
    public partial class FilterMainForm : MainForm
    {
        public FilterMainForm(IFormDependencyInjectionInvoker dependencyInjectionInvoker) : base(dependencyInjectionInvoker)
        {
            InitializeComponent();
        }

        public override Size SmallSize { get; } = new(935, 320);

        private void imageButtonMiddleCenter2_Click(object sender, EventArgs e)
        {
            ShowForm<ProductosLista>();
        }
    }
}
