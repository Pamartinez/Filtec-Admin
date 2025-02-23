using Filtec.Formula.Calculator.Export;
using Filtec.Formula.Calculator.Materials;
using Filtec.Formula.Calculator.Productos;
using Filtec.Formula.Calculator.Suppliers;
using Prices.Calculation;
using Prices.Calculation.Services;

namespace Filtec.Formula.Calculator
{
    public partial class FiltecMainForm : MainForm
    {
        private readonly IExportServices _exportServices;
        public FiltecMainForm(IFormDependencyInjectionInvoker dependencyInjectionInvoker, IExportServices exportServices, IIconSetUp iconSetUp) :
            base(dependencyInjectionInvoker, iconSetUp)
        {
            _exportServices = exportServices;
            InitializeComponent();
        }

        public override Size SmallSize { get; } = new(935, 320);

        private void btn_Products_Click(object sender, EventArgs e)
        {
            ShowForm<ProductosLista>();
        }

        public override void btn_Materials_Click(object sender, EventArgs e)
        {
            ShowForm<FiltecMaterialsList>();
        }

        private void btn_Suppliers_Click(object sender, EventArgs e)
        {
            ShowForm<SuppliersList>();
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
            btn_Suppliers.Enabled = btn_Products.Enabled = btn_Export.Enabled = enable;
        }
    }
}
