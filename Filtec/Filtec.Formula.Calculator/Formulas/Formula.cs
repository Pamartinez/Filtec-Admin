using System.ComponentModel;
using Data.Interface;
using Filtec.Formula.Calculator.Properties;
using Library;
using Prices.Calculation;
using Prices.Calculation.Formulas;
using Prices.Calculation.Models;
using Prices.Calculation.Services;
using Services;
using Services.Interface;
using Telerik.Windows.Diagrams.Core;
using IFormDependencyInjectionInvoker = Filtec.Formula.Calculator.Services.IFormDependencyInjectionInvoker;

namespace Filtec.Formula.Calculator.Formulas
{
    public partial class Formula : BaseForm
    {
        private BindingList<MaterialItem> _dataSourceMateriales;
        private SortableBindingList<DiscountItem> _dataSourceDescuentoItems;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;

        private readonly IFormulasService _formulasService;
        private readonly ISearchTagsHandler _searchTagsHandler;
        private readonly Dictionary<string, string> _unitTypes;
        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;
        public event EventHandler<Prices.Calculation.Models.Formula> OnInformationChange;
        public Prices.Calculation.Models.Formula? FormulaItem { get; set; }

        public Formula(IFormDependencyInjectionInvoker dependencyInjectionInvoker,
            IUnitOfTypesService unitOfTypesService, IFormulasService formulasService, ISearchTagsHandler searchTagsHandler)
        {
            InitializeComponent();
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _formulasService = formulasService;
            _searchTagsHandler = searchTagsHandler;
            txt_PriceBruto.PlaceholderText = 0.ToCurrency();
            _unitTypes = unitOfTypesService.GetUnitTypes();
            _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
            Unidades.DoWork += Unidades_DoWork;
            HastaColumn.DoWork += HastaColumnOnDoWork;
            Price.DoWork += PriceOnDoWork;

            tags_list.SearchTagsHandler = searchTagsHandler;
        }

        private void Formula_Load(object sender, EventArgs e)
        {
            tags_list.SetAutoCompleteDataSource();
            numericUpDown_unidades.Maximum = Decimal.MaxValue;

            cb_Type.DataSource = new BindingSource(_unitTypes, null);

            if (FormulaItem is not null)
            {
                btn_Add.Text = Resources.Update;
                btn_Add.BackgroundColor = Color.Orange;
                btn_Add.Image = Resources.edit_icon;
                var formula = FormulaItem;
                txt_Name.Text = formula.Name;


                if (FormulaItem.SearchTagsIds.Any())
                {
                    var tags = _searchTagsHandler.GetList(FormulaItem.SearchTagsIds);
                    tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

                    if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
                    {
                        tags_list.Text += tags_list.Delimiter;
                    }
                }


                numericUpDown_impuesto.Value = formula.Tax.ToType<decimal>();
                numericUpDown_redondeo.Value = formula.Round;
                txt_ganancia.Text = formula.Revenue.ToString();
                numericUpDown_unidades.Value = formula.Amount;

                cb_Type.SelectedValue = formula.UnitOf;
                cb_Units.SelectedValue = formula.UnitSymbol;

                if (formula.IsProfitPercentage)
                {
                    radioButton_Procentaje.Checked = true;
                }
                else
                {
                    radioButton_Neto.Checked = true;
                }


                _dataSourceMateriales = new BindingList<MaterialItem>(formula.Materials);
                _dataSourceDescuentoItems = new SortableBindingList<DiscountItem>(formula.Discounts);
               
                txt_PriceVenta.Text = FormulaItem.SalePrice.ToCurrency();
                txt_PriceBruto.Text = FormulaItem.GrossPrice.ToCurrency();
                txt_precio_unidad.Text = FormulaItem.UnitPrice.ToCurrency();
            }
            else
            {
                _dataSourceMateriales = new BindingList<MaterialItem>();
                _dataSourceDescuentoItems = new SortableBindingList<DiscountItem>();
            }

            dgw_Discounts.DataSource = _dataSourceDescuentoItems;
            _dataSourceMateriales.ListChanged += DataSourceMaterialesOnListChanged;

            dgw_Ingredients.DataSource = _dataSourceMateriales;
            btn_edit_product.Enabled = btn_delete_product.Enabled = _dataSourceMateriales.Any();
            btn_BorrarDescuento.Enabled = btn_ActualizarDescuento.Enabled = _dataSourceDescuentoItems.Any();

            numericUpDown_impuesto.ValueChanged += numericUpDown1_ValueChanged;
            numericUpDown_unidades.ValueChanged += numericUpDown1_ValueChanged;
            txt_ganancia.TextChanged += numericUpDown1_ValueChanged;
            radioButton_Procentaje.CheckedChanged += numericUpDown1_ValueChanged;
            numericUpDown_redondeo.ValueChanged += numericUpDown1_ValueChanged;
        }

        private void DataSourceMaterialesOnListChanged(object o, ListChangedEventArgs listChangedEventArgs)
        {
            CalculatePrices();
        }

        private void BtnAddProductClick(object sender, EventArgs e)
        {
            var form = _dependencyInjectionInvoker.GetForm<Items>();
            form.OnInformationChange += (o, ingredient) =>
            {
                _dataSourceMateriales.Add(ingredient);
                btn_edit_product.Enabled = btn_delete_product.Enabled = true;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void BtnEditProductClick(object sender, EventArgs e)
        {
            var selectedRow = dgw_Ingredients.CurrentRow;
            if (selectedRow is not null)
            {
                var rowIndex = selectedRow.Index;

                var form = _dependencyInjectionInvoker.GetForm<Items>();
                var result = _dataSourceMateriales[rowIndex];
                form.Ingredient = result;

                form.OnInformationChange += (o, ingredient) => { _dataSourceMateriales[rowIndex] = ingredient; };
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_delete_product_Click(object sender, EventArgs e)
        {
            var selectedRow = dgw_Ingredients.CurrentRow;
            if (selectedRow is not null)
            {
                var rowIndex = selectedRow.Index;
                _dataSourceMateriales.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show(Resources.SelectRowForDelete);
            }

            btn_edit_product.Enabled = btn_delete_product.Enabled = _dataSourceMateriales.Any();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CalculatePrices();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CalculatePrices()
        {
            var temp = new Prices.Calculation.Models.Formula
            {
                Round = numericUpDown_redondeo.Value.ToType<int>(),
                Revenue = txt_ganancia.Text.ToType<decimal>(),
                Tax = numericUpDown_impuesto.Value.ToType<int>(),
                Amount = numericUpDown_unidades.Value.ToType<int>(),
                IsProfitPercentage = radioButton_Procentaje.Checked,
                Materials = _dataSourceMateriales.ToList()
            };

            temp.SetCalculatePrices();

            txt_PriceVenta.Text = temp.SalePrice.ToCurrency();
            txt_PriceBruto.Text = temp.GrossPrice.ToCurrency();
            txt_precio_unidad.Text = temp.UnitPrice.ToCurrency();
            UpdateDiscounts(temp);
        }

        private void UpdateDiscounts(Prices.Calculation.Models.Formula temp)
        {
            _dataSourceDescuentoItems.ForEach(item =>
            {
                item.CalculatePriceDiscount(temp);
            });
            dgw_Discounts.Refresh();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var valid = true;
            superValidator1.Clear();
            superValidator1.Validate(txt_Name, Resources.Error_Name, ref valid);
            superValidator1.Validate(dgw_Ingredients, Resources.Error_Ingridients, ref valid);
            if (valid)
            {
                var formula = new Prices.Calculation.Models.Formula
                {
                    Id = FormulaItem?.Id ?? Guid.Empty,
                    Name = txt_Name.Text,
                    Round = numericUpDown_redondeo.Value.ToType<int>(),
                    Revenue = txt_ganancia.GetDecimalValue(),
                    IsProfitPercentage = radioButton_Procentaje.Checked,
                    Amount = numericUpDown_unidades.Value.ToType<int>(),
                    Tax = numericUpDown_impuesto.Value.ToType<int>(),
                    UnitOf = cb_Type.SelectedValue.ToString(),
                    UnitSymbol = cb_Units.SelectedValue.ToString(),
                    CreateDateTime = FormulaItem?.CreateDateTime ?? DateTime.UtcNow
                };


                formula.Materials = _dataSourceMateriales.ToList();
                formula.Discounts = _dataSourceDescuentoItems.ToList();
                formula.SearchTagsIds = tags_list.GetAllTagsIds();

                if (FormulaItem is not null)
                {
                    var result = _formulasService.Update(formula);

                    if (result)
                    {
                        OnInformationChange?.Invoke(this, formula);
                        MessageBox.Show(Resources.SuccessUpdate, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(Resources.ErrorUpdate, Resources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    var result = _formulasService.Add(formula);
                    if (result)
                    {
                        OnInformationChange?.Invoke(this, formula);
                        var result2 = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (result2 == DialogResult.Yes)
                        {
                            btn_edit_product.Enabled = btn_delete_product.Enabled = false;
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
                            _dataSourceMateriales.Clear();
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
                        MessageBox.Show(Resources.ErrorInsert, Resources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                   
                }
            }
        }

        private void btn_AgregarDescuento_Click(object sender, EventArgs e)
        {
            var form = new Prices.Calculation.VolumeDiscount.VolumeDiscount();
            var last = _dataSourceDescuentoItems.LastOrDefault();
            if (last is not null)
            {
                form.Incrementar(last);
            }
            form.OnInformationChange += (o, ingredient) =>
            {
                _dataSourceDescuentoItems.Add(ingredient);
                _dataSourceDescuentoItems.ApplySort(p => p.From);

                var temp = new Prices.Calculation.Models.Formula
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

                var form = new Prices.Calculation.VolumeDiscount.VolumeDiscount();
                var result = _dataSourceDescuentoItems[rowIndex];
                form.Descuento = result;

                form.OnInformationChange += (o, descuento) =>
                {
                    _dataSourceDescuentoItems[rowIndex] = descuento;
                    _dataSourceDescuentoItems.ApplySort(p => p.From); 
                    
                    var temp = new Prices.Calculation.Models.Formula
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
                MessageBox.Show(@"Seleccione una fila para eliminar.");
            }

            btn_BorrarDescuento.Enabled = btn_ActualizarDescuento.Enabled = _dataSourceDescuentoItems.Any();
        }

        private object? HastaColumnOnDoWork(object arg)
        {
            if (arg is not DiscountItem item) return null;
            return item.To == null ? "∞" : item.To.ToString();
        }

        private object? Unidades_DoWork(object arg)
        {
            if (arg is not MaterialItem item) return null;

            return _unitTypes.TryGetValue(item.UnitOf, out var unitType) ? unitType : null;
        }

        private object? PriceOnDoWork(object arg)
        {
            if (arg is not MaterialItem item) return null;
            return item.Price.ToRoundUp(item.Round).ToCurrency();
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