using Library;
using Models;
using Prices.Calculation;
using Services.Interface;
using Prices.Calculation.Helpers;
using Prices.Calculation.VolumeDiscount;
using Services;
using static System.Decimal;
using Data.Interface;

namespace Filtec.Formula.Calculator.Productos
{
    public partial class Producto : BaseForm
    {
        private SortableBindingList<DescuentoItem> _dataSourceDescuentoItems;
        private readonly IProductosService _productosService;
        private readonly ISearchTagsHandler _searchTagsHandler;
        public event EventHandler<ProductoItem> OnInformationChange;
        public ProductoItem? ProductoItem { get; set; }
        private readonly Dictionary<string, string> _unitTypes;
        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;

        public Producto(IProductosService productosService, IUnitOfTypesService unitOfTypesService, ISearchTagsHandler searchTagsHandler)
        {
            _productosService = productosService;
            _searchTagsHandler = searchTagsHandler;
            InitializeComponent();
            HastaColumn.DoWork += HastaColumnOnDoWork; 
            PriceColumn.DoWork += PriceColumn_DoWork;
            DescuentoColumn.DoWork += DescuentoColumnOnDoWork;
            _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
            _unitTypes = unitOfTypesService.GetUnitTypes();
            tags_list.SearchTagsHandler = searchTagsHandler;
        }

        private void Producto_Load(object sender, EventArgs e)
        {
            numericUpDown_unidades.Maximum = MaxValue;
            cb_Type.DataSource = new BindingSource(_unitTypes, null);

            if (ProductoItem != null)
            {
                var producto = ProductoItem;
                txt_Name.Text = producto.Name;
                txt_Price.Text = producto.PrecioBruto.ToString();

                _dataSourceDescuentoItems = new SortableBindingList<DescuentoItem>(new List<DescuentoItem>(producto.Descuentos));
                dataGridView1.DataSource = _dataSourceDescuentoItems;

                var tags = _searchTagsHandler.GetList(ProductoItem.SearchTagsIds);
                tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

                if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
                {
                    tags_list.Text += tags_list.Delimiter;
                }

                numericUpDown_impuesto.Value = producto.Impuesto.ToType<decimal>();
                numericUpDown_redondeo.Value = producto.Round;
                txt_ganancia.Text = producto.Ganancia.ToString();
                numericUpDown_unidades.Value = producto.Cantidad;
                cb_Type.SelectedValue = producto.UnitOf;
                cb_Units.SelectedValue = producto.UnitSymbol;

                if (producto.IsGananciaPorcentaje)
                {
                    radioButton_Procentaje.Checked = true;
                }
                else
                {
                    radioButton_Neto.Checked = true;
                }

                CalculatePrices();
            }
            else
            {
                _dataSourceDescuentoItems = new SortableBindingList<DescuentoItem>();
                dataGridView1.DataSource = _dataSourceDescuentoItems;
            }


            btn_BorrarDescuento.Enabled = btn_ActualizarDescuento.Enabled = _dataSourceDescuentoItems.Any();

            numericUpDown_impuesto.ValueChanged += numericUpDown1_ValueChanged;
            numericUpDown_unidades.ValueChanged += numericUpDown1_ValueChanged;
            txt_ganancia.TextChanged += numericUpDown1_ValueChanged;
            radioButton_Procentaje.CheckedChanged += numericUpDown1_ValueChanged;
            numericUpDown_redondeo.ValueChanged += numericUpDown1_ValueChanged;
            txt_Price.TextChanged += numericUpDown1_ValueChanged;

        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CalculatePrices();
        }

        private void CalculatePrices()
        {
            var temp = new Models.ProductoItem
            {
                Round = numericUpDown_redondeo.Value.ToType<int>(),
                Ganancia = txt_ganancia.Text.ToType<decimal>(),
                Impuesto = numericUpDown_impuesto.Value.ToType<int>(),
                Cantidad = numericUpDown_unidades.Value.ToType<int>(),
                IsGananciaPorcentaje = radioButton_Procentaje.Checked,
                PrecioBruto = txt_Price.Value
            };

            temp.SetCalculatePrices();

            txt_PriceVenta.Text = temp.PrecioVenta.ToCurrency();
           //txt_PriceBruto.Text = precios.PriceBruto.ToCurrency();
            txt_precio_unidad.Text = temp.PrecioPorUnidad.ToCurrency();
            dataGridView1.Refresh();
        }

        private void btn_AgregarDescuento_Click(object sender, EventArgs e)
        {
            var form = new VolumeDiscount();
            var last = _dataSourceDescuentoItems.LastOrDefault();
            if (last != null)
            {
                form.Incrementar(last);
            }
            form.OnInformationChange += (o, ingredient) =>
            {
                _dataSourceDescuentoItems.Add(ingredient);
                _dataSourceDescuentoItems.ApplySort(p => p.Desde);
                btn_AgregarDescuento.Enabled = btn_BorrarDescuento.Enabled = true;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void btn_ActualizarDescuento_Click(object sender, EventArgs e)
        {
            var selectedRow = dataGridView1.CurrentRow;
            if (selectedRow != null)
            {
                var rowIndex = selectedRow.Index;

                var form = new VolumeDiscount();
                var result = _dataSourceDescuentoItems[rowIndex];
                form.Descuento = result;

                form.OnInformationChange += (o, descuento) =>
                {
                    _dataSourceDescuentoItems[rowIndex] = descuento;
                    _dataSourceDescuentoItems.ApplySort(p => p.Desde);
                };


                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_BorrarDescuento_Click(object sender, EventArgs e)
        {
            var selectedRow = dataGridView1.CurrentRow;
            if (selectedRow != null)
            {
                var rowIndex = selectedRow.Index;
                _dataSourceDescuentoItems.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show(@"Seleccione una fila para eliminar.");
            }

            btn_BorrarDescuento.Enabled = btn_ActualizarDescuento.Enabled = _dataSourceDescuentoItems.Any();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var valid = true;
            superValidator1.Clear();
            superValidator1.Validate(txt_Name, "El nombre es requerido.", ref valid);
            superValidator1.Validate(txt_Price,1, "El precio es obligatorio. No puede ser 0", ref valid);
            if (valid)
            {

                var formula = new ProductoItem
                {
                    Id = ProductoItem?.Id ?? Guid.Empty,
                    Name = txt_Name.Text,
                    Round = numericUpDown_redondeo.Value.ToType<int>(),
                    Ganancia = txt_ganancia.GetDecimalValue(),
                    IsGananciaPorcentaje = radioButton_Procentaje.Checked,
                    Cantidad = numericUpDown_unidades.Value.ToType<int>(),
                    Impuesto = numericUpDown_impuesto.Value.ToType<int>(),
                    PrecioBruto = txt_Price.GetDecimalValue(),
                    UnitOf = ((KeyValuePair<string, Dictionary<string, string>>)cb_Type.SelectedItem).Key,
                    UnitSymbol = cb_Units.SelectedValue.ToString()
                };

                formula.SearchTagsIds = tags_list.GetAllTagsIds();

                formula.Descuentos = _dataSourceDescuentoItems.ToList();

                if (ProductoItem != null)
                {
                    _productosService.Update(formula);
                    OnInformationChange?.Invoke(this, formula);
                    MessageBox.Show(@"El registro fue actualizado exitosamente.", @"Confirmación", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    _productosService.Add(formula);
                    OnInformationChange?.Invoke(this, formula);
                    var result = MessageBox.Show( @"Desea agregar otro?", @"Confirmación", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        btn_ActualizarDescuento.Enabled = btn_BorrarDescuento.Enabled = false;
                        txt_Name.Text = "";
                        txt_Price.Text = "";
                        txt_PriceVenta.Text = "";
                        txt_precio_unidad.Text = "";
                        txt_ganancia.Text = @"10";
                        radioButton_Procentaje.Checked = true;
                        numericUpDown_impuesto.Value = 1;
                        numericUpDown_redondeo.Value = 0;
                        numericUpDown_unidades.Value = 1;
                        _dataSourceDescuentoItems.Clear();
                        tags_list.Clear();
                    }
                    else
                    {
                        Close();
                    }
                }
            }
        }

        private object? PriceColumn_DoWork(object arg)
        {
            if (arg is not DescuentoItem item) return null;

            var price = txt_precio_unidad.Text.CurrencyToDecimal();
            var descuento = item.Descuento;
            var value = price * (1 - descuento / 100);
            var result = value.ToRoundUp(numericUpDown_redondeo.Value.ToType<int>());
            return result.ToCurrency();
        }

        private object? HastaColumnOnDoWork(object arg)
        {
            if (arg is not DescuentoItem item) return null;
            return item.Hasta == null ? "∞" : item.Hasta.ToString();
        }

        private object? DescuentoColumnOnDoWork(object arg)
        {
            if (arg is not DescuentoItem item) return null;
            return item.Descuento + "%";
        }

        private void cb_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_Type.SelectedItem != null)
            {
                var value = _typeSymbols[cb_Type.SelectedValue.ToString()];
                cb_Units.DataSource = new BindingSource(value, null);
            }
        }
    }
}
