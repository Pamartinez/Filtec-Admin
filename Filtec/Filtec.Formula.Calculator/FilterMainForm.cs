using Filtec.Formula.Calculator.Export;
using Filtec.Formula.Calculator.Productos;
using Prices.Calculation;
using Prices.Calculation.Services;

namespace Filtec.Formula.Calculator
{
    public partial class FilterMainForm : MainForm
    {
        private readonly IExportServices _exportServices;
        public FilterMainForm(IFormDependencyInjectionInvoker dependencyInjectionInvoker, IExportServices exportServices) : base(dependencyInjectionInvoker)
        {
            _exportServices = exportServices;
            InitializeComponent();
        }

        public override Size SmallSize { get; } = new(935, 320);

        private void btn_Products_Click(object sender, EventArgs e)
        {
            ShowForm<ProductosLista>();
        }

        private void btn_Export_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            ButtonEnable(false);
            _exportServices.ExportAll();
            Cursor = Cursors.Default;
            ButtonEnable(true);
        }


        public override void ButtonEnable(bool enable)
        {
            base.ButtonEnable(enable);
            btn_Products.Enabled =  btn_Export.Enabled = enable;
        }
    }
}
