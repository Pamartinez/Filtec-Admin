using Library;
using Prices.Calculation;
using Services.Interface;
using Prices.Calculation.Helpers;
using Prices.Calculation.VolumeDiscount;
using Services;
using static System.Decimal;
using Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;
using Prices.Calculation.Models;
using Prices.Calculation.Properties;
using Telerik.Windows.Diagrams.Core;

namespace Filtec.Formula.Calculator.Productos
{
    public partial class Producto : BaseForm
    {
        private SortableBindingList<DiscountItem> _dataSourceDescuentoItems;
        private readonly IProductosService _productosService;
        private readonly ISearchTagsHandler _searchTagsHandler;
        public event EventHandler<Product> OnInformationChange;
        public Product? ProductoItem { get; set; }
        private readonly Dictionary<string, string> _unitTypes;
        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;

        public Producto(IProductosService productosService, IUnitOfTypesService unitOfTypesService, ISearchTagsHandler searchTagsHandler)
        {
            _productosService = productosService;
            _searchTagsHandler = searchTagsHandler;
            InitializeComponent();
            HastaColumn.DoWork += HastaColumnOnDoWork; 
            _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
            _unitTypes = unitOfTypesService.GetUnitTypes();
            tags_list.SearchTagsHandler = searchTagsHandler;
        }

        private void Producto_Load(object sender, EventArgs e)
        {
            tags_list.SetAutoCompleteDataSource();
            numericUpDown_unidades.Maximum = MaxValue;
            cb_Type.DataSource = new BindingSource(_unitTypes, null);

            if (ProductoItem is not null)
            {
                var producto = ProductoItem;
                txt_Name.Text = producto.Name;
                btn_Add.Text = PublicResources.Update;
                btn_Add.BackgroundColor = Color.Orange;
                btn_Add.Image = Properties.Resources.edit_icon;
                txt_PriceBruto.Text = producto.GrossPrice.ToString();

                var tags = _searchTagsHandler.GetList(ProductoItem.SearchTagsIds);
                tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

                if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
                {
                    tags_list.Text += tags_list.Delimiter;
                }

                numericUpDown_impuesto.Value = producto.Tax.ToType<decimal>();
                numericUpDown_redondeo.Value = producto.Round;
                txt_ganancia.Text = producto.Revenue.ToString();
                numericUpDown_unidades.Value = producto.Amount;
                cb_Type.SelectedValue = producto.UnitOf;
                cb_Units.SelectedValue = producto.UnitSymbol; 
                txt_PriceVenta.Text = producto.SalePrice.ToCurrency();
                txt_precio_unidad.Text = producto.UnitPrice.ToCurrency();

                if (producto.IsProfitPercentage)
                {
                    radioButton_Procentaje.Checked = true;
                }
                else
                {
                    radioButton_Neto.Checked = true;
                }

                _dataSourceDescuentoItems = new SortableBindingList<DiscountItem>(producto.Discounts);
            }
            else
            {
                _dataSourceDescuentoItems = new SortableBindingList<DiscountItem>();
            }


            dgw_Discounts.DataSource = _dataSourceDescuentoItems;
            btn_BorrarDescuento.Enabled = btn_ActualizarDescuento.Enabled = _dataSourceDescuentoItems.Any();

            numericUpDown_impuesto.ValueChanged += numericUpDown1_ValueChanged;
            numericUpDown_unidades.ValueChanged += numericUpDown1_ValueChanged;
            txt_ganancia.TextChanged += numericUpDown1_ValueChanged;
            radioButton_Procentaje.CheckedChanged += numericUpDown1_ValueChanged;
            numericUpDown_redondeo.ValueChanged += numericUpDown1_ValueChanged;
            txt_PriceBruto.TextChanged += numericUpDown1_ValueChanged;

        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CalculatePrices();
        }

        private void CalculatePrices()
        {
            var temp = new Product
            {
                Round = numericUpDown_redondeo.Value.ToType<int>(),
                Revenue = txt_ganancia.Text.ToType<decimal>(),
                Tax = numericUpDown_impuesto.Value.ToType<int>(),
                Amount = numericUpDown_unidades.Value.ToType<int>(),
                IsProfitPercentage = radioButton_Procentaje.Checked,
                GrossPrice = txt_PriceBruto.Value
            };

            temp.SetCalculatePrices();

            UpdateDiscounts(temp);

            txt_PriceVenta.Text = temp.SalePrice.ToCurrency();
            txt_precio_unidad.Text = temp.UnitPrice.ToCurrency();
        }

        private void UpdateDiscounts(Product temp)
        {
            _dataSourceDescuentoItems.ForEach(item =>
            {
                item.CalculatePriceDiscount(temp);
            });
            dgw_Discounts.Refresh();
        }

        private void btn_AgregarDescuento_Click(object sender, EventArgs e)
        {
            var form = new VolumeDiscount.VolumeDiscount();
            var last = _dataSourceDescuentoItems.LastOrDefault();
            if (last is not null)
            {
                form.Incrementar(last);
            }
            form.OnInformationChange += (o, ingredient) =>
            {
                _dataSourceDescuentoItems.Add(ingredient);
                _dataSourceDescuentoItems.ApplySort(p => p.From);

                var temp = new Product
                {
                    Round = numericUpDown_redondeo.Value.ToType<int>(),
                    UnitPrice = txt_precio_unidad.Text.CurrencyToDecimal()
                };
                UpdateDiscounts(temp);

                btn_AgregarDescuento.Enabled = btn_BorrarDescuento.Enabled = true;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void btn_ActualizarDescuento_Click(object sender, EventArgs e)
        {
            var selectedRow = dgw_Discounts.CurrentRow;
            if (selectedRow is not null)
            {
                var rowIndex = selectedRow.Index;

                var form = new VolumeDiscount.VolumeDiscount();
                var result = _dataSourceDescuentoItems[rowIndex];
                form.Descuento = result;

                form.OnInformationChange += (o, descuento) =>
                {
                    _dataSourceDescuentoItems[rowIndex] = descuento;
                    _dataSourceDescuentoItems.ApplySort(p => p.From);

                    var temp = new Product
                    {
                        Round = numericUpDown_redondeo.Value.ToType<int>(),
                        UnitPrice = txt_precio_unidad.Text.CurrencyToDecimal()
                    };
                    UpdateDiscounts(temp);
                };

                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_BorrarDescuento_Click(object sender, EventArgs e)
        {
            var selectedRow = dgw_Discounts.CurrentRow;
            if (selectedRow is not null)
            {
                var rowIndex = selectedRow.Index;
                _dataSourceDescuentoItems.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show(PublicResources.SelectRowForDelete);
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
            superValidator1.Validate(txt_Name, PublicResources.Error_Name, ref valid);
            superValidator1.Validate(txt_PriceBruto,1, PublicResources.Error_Price, ref valid);
            if (valid)
            {

                var formula = new Product
                {
                    Id = ProductoItem?.Id ?? Guid.Empty,
                    Name = txt_Name.Text,
                    Round = numericUpDown_redondeo.Value.ToType<int>(),
                    Revenue = txt_ganancia.GetDecimalValue(),
                    IsProfitPercentage = radioButton_Procentaje.Checked,
                    Amount = numericUpDown_unidades.Value.ToType<int>(),
                    Tax = numericUpDown_impuesto.Value.ToType<int>(),
                    GrossPrice = txt_PriceBruto.GetDecimalValue(),
                    UnitOf = cb_Type.SelectedValue.ToString(),
                    UnitSymbol = cb_Units.SelectedValue.ToString(),
                    CreateDateTime = ProductoItem?.CreateDateTime ?? DateTime.UtcNow
                };

                formula.SearchTagsIds = tags_list.GetAllTagsIds();

                formula.Discounts = _dataSourceDescuentoItems.ToList();

                if (ProductoItem is not null)
                {
                    var result = _productosService.Update(formula);
                    if (result)
                    {
                        OnInformationChange?.Invoke(this, formula);
                        MessageBox.Show(PublicResources.SuccessUpdate, PublicResources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(PublicResources.ErrorUpdate, PublicResources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    var result = _productosService.Add(formula);
                    if (result)
                    {
                        OnInformationChange?.Invoke(this, formula);
                        var result2 = MessageBox.Show(PublicResources.AddAnotherOne, PublicResources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (result2 == DialogResult.Yes)
                        {
                            btn_ActualizarDescuento.Enabled = btn_BorrarDescuento.Enabled = false;
                            txt_Name.Text = "";
                            txt_PriceBruto.Text = "";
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
                    else
                    {
                        MessageBox.Show(PublicResources.ErrorUpdate, PublicResources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private object? HastaColumnOnDoWork(object arg)
        {
            if (arg is not DiscountItem item) return null;
            return item.To == null ? "∞" : item.To.ToString();
        }

        private void cb_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_Type.SelectedItem is not null)
            {
                var value = _typeSymbols[cb_Type.SelectedValue.ToString()];
                cb_Units.DataSource = new BindingSource(value, null);
            }
        }
    }
}
