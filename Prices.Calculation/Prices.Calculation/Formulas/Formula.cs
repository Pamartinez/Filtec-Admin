using System.ComponentModel;
using Data.Interface;
using Library;
using Models;
using Prices.Calculation.Helpers;
using Prices.Calculation.Properties;
using Prices.Calculation.Services;
using Services;
using Services.Interface;
using static System.Decimal;
using Producto = Models.Producto;

namespace Prices.Calculation.Formulas
{
    public partial class Formula : BaseForm
    {
        private BindingList<Producto> _dataSource;
        private SortableBindingList<DescuentoItem> _dataSourceDescuentoItems;
        private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;

        private readonly IFormulasService _formulasService;
        private readonly ISearchTagsHandler _searchTagsHandler;
        private readonly Dictionary<string, string> _unitTypes;
        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;
        public event EventHandler<Models.Formula> OnInformationChange;
        public Models.Formula? FormulaItem { get; set; }

        public Formula(IFormDependencyInjectionInvoker dependencyInjectionInvoker,
            IUnitOfTypesService unitOfTypesService, IFormulasService formulasService, ISearchTagsHandler searchTagsHandler)
        {
            InitializeComponent();
            _dependencyInjectionInvoker = dependencyInjectionInvoker;
            _formulasService = formulasService;
            _searchTagsHandler = searchTagsHandler;
            txt_PriceBruto.PlaceholderText = 0.ToString("C");
            _unitTypes = unitOfTypesService.GetUnitTypes();
            _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
            Unidades.DoWork += Unidades_DoWork;
            HastaColumn.DoWork += HastaColumnOnDoWork;
            PriceColumn.DoWork += PriceColumn_DoWork;
            DescuentoColumn.DoWork += DescuentoColumnOnDoWork;
            Price.DoWork+=PriceOnDoWork;
            tags_list.SearchTagsHandler = searchTagsHandler;
        }

        private void Formula_Load(object sender, EventArgs e)
        {
            tags_list.SetAutoCompleteDataSource();
            numericUpDown_unidades.Maximum = MaxValue;

            cb_Type.DataSource = new BindingSource(_unitTypes, null);

            if (FormulaItem != null)
            {
                btn_Add.Text = Resources.Update;
                var formula = FormulaItem;
                txt_Name.Text = formula.Name;

                _dataSource = new BindingList<Producto>(new List<Producto>(formula.Productos));
                _dataSourceDescuentoItems = new SortableBindingList<DescuentoItem>(new List<DescuentoItem>(formula.Descuentos));
                dataGridView1.DataSource = _dataSourceDescuentoItems;

                if (FormulaItem.SearchTagsIds.Any())
                {
                  var tags =  _searchTagsHandler.GetList(FormulaItem.SearchTagsIds);
                  tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

                  if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
                  {
                      tags_list.Text += tags_list.Delimiter;
                  }
                }


                numericUpDown_impuesto.Value = formula.Impuesto.ToType<decimal>();
                numericUpDown_redondeo.Value = formula.Round;
                txt_ganancia.Text = formula.Ganancia.ToString();
                numericUpDown_unidades.Value = formula.Cantidad;

                cb_Type.SelectedValue = formula.UnitOf;
                cb_Units.SelectedValue = formula.UnitSymbol;

                if (formula.IsGananciaPorcentaje)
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
                _dataSource = new BindingList<Producto>();
                _dataSourceDescuentoItems = new SortableBindingList<DescuentoItem>();
                dataGridView1.DataSource = _dataSourceDescuentoItems;
            }

            _dataSource.ListChanged += DataSourceOnListChanged;

            dgw_Ingredients.DataSource = _dataSource;
            btn_edit_product.Enabled = btn_delete_product.Enabled = _dataSource.Any();
            btn_BorrarDescuento.Enabled = btn_ActualizarDescuento.Enabled = _dataSourceDescuentoItems.Any();

            numericUpDown_impuesto.ValueChanged += numericUpDown1_ValueChanged;
            numericUpDown_unidades.ValueChanged += numericUpDown1_ValueChanged;
            txt_ganancia.TextChanged += numericUpDown1_ValueChanged;
            radioButton_Procentaje.CheckedChanged += numericUpDown1_ValueChanged;
            numericUpDown_redondeo.ValueChanged += numericUpDown1_ValueChanged;
        }

        private void DataSourceOnListChanged(object o, ListChangedEventArgs listChangedEventArgs)
        {
            CalculatePrices();
        }

        private void BtnAddProductClick(object sender, EventArgs e)
        {
            var form = _dependencyInjectionInvoker.GetForm<Items>();
            form.OnInformationChange += (o, ingredient) =>
            {
                _dataSource.Add(ingredient);
                btn_edit_product.Enabled = btn_delete_product.Enabled = true;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void BtnEditProductClick(object sender, EventArgs e)
        {
            var selectedRow = dgw_Ingredients.CurrentRow;
            if (selectedRow != null)
            {
                var rowIndex = selectedRow.Index;

                var form = _dependencyInjectionInvoker.GetForm<Items>();
                var result = _dataSource[rowIndex];
                form.Ingredient = result;

                form.OnInformationChange += (o, ingredient) => { _dataSource[rowIndex] = ingredient; };
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_delete_product_Click(object sender, EventArgs e)
        {
            var selectedRow = dgw_Ingredients.CurrentRow;
            if (selectedRow != null)
            {
                var rowIndex = selectedRow.Index;
                _dataSource.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show(@"Seleccione una fila para eliminar.");
            }

            btn_edit_product.Enabled = btn_delete_product.Enabled = _dataSource.Any();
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

            var temp = new Models.Formula
            {
                Round = numericUpDown_redondeo.Value.ToType<int>(),
                Ganancia = txt_ganancia.Text.ToType<decimal>(),
                Impuesto = numericUpDown_impuesto.Value.ToType<int>(),
                Cantidad = numericUpDown_unidades.Value.ToType<int>(),
                IsGananciaPorcentaje = radioButton_Procentaje.Checked,
                Productos = _dataSource.ToList()
            };

            temp.SetCalculatePrices();

            txt_PriceVenta.Text = temp.PrecioVenta.ToCurrency();
            txt_PriceBruto.Text = temp.PrecioBruto.ToCurrency();
            txt_precio_unidad.Text = temp.PrecioPorUnidad.ToCurrency();
            dataGridView1.Refresh();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var valid = true;
            superValidator1.Clear();
            superValidator1.Validate(txt_Name, Resources.Error_Name, ref valid);
            superValidator1.Validate(dgw_Ingredients, Resources.Error_Ingridients, ref valid);
            if (valid)
            {
                var formula = new Models.Formula
                {
                    Id = FormulaItem?.Id ?? Guid.Empty,
                    Name = txt_Name.Text,
                    Round = numericUpDown_redondeo.Value.ToType<int>(),
                    Ganancia = txt_ganancia.GetDecimalValue(),
                    IsGananciaPorcentaje = radioButton_Procentaje.Checked,
                    Cantidad = numericUpDown_unidades.Value.ToType<int>(),
                    Impuesto = numericUpDown_impuesto.Value.ToType<int>(),
                    UnitOf = cb_Type.SelectedValue.ToString(),
                    UnitSymbol = cb_Units.SelectedValue.ToString(),
                };


                formula.Productos = _dataSource.ToList();
                formula.Descuentos = _dataSourceDescuentoItems.ToList();
                formula.SearchTagsIds = tags_list.GetAllTagsIds();

                if (FormulaItem != null)
                {
                    _formulasService.Update(formula);
                    OnInformationChange?.Invoke(this, formula);
                    MessageBox.Show(Resources.SuccessUpdate, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    _formulasService.Add(formula);
                    OnInformationChange?.Invoke(this, formula);
                    var result = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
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
                        _dataSource.Clear();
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

        private void btn_AgregarDescuento_Click(object sender, EventArgs e)
        {
            //var form = new DescuentoPorVolumen.DescuentoPorVolumen();
            //var last = _dataSourceDescuentoItems.LastOrDefault();
            //if (last != null)
            //{
            //    form.Incrementar(last);
            //}
            //form.OnInformationChange += (o, ingredient) =>
            //{
            //    _dataSourceDescuentoItems.Add(ingredient);
            //    _dataSourceDescuentoItems.ApplySort(p => p.Desde);
            //    btn_AgregarDescuento.Enabled = btn_BorrarDescuento.Enabled = true;
            //};
            //form.StartPosition = FormStartPosition.CenterParent;
            //form.ShowDialog(this);
        }

        private void btn_ActualizarDescuento_Click(object sender, EventArgs e)
        {
            //var selectedRow = dataGridView1.CurrentRow;
            //if (selectedRow != null)
            //{
            //    var rowIndex = selectedRow.Index;

            //    var form = new DescuentoPorVolumen.DescuentoPorVolumen();
            //    var result = _dataSourceDescuentoItems[rowIndex];
            //    form.Descuento = result;

            //    form.OnInformationChange += (o, descuento) =>
            //    {
            //        _dataSourceDescuentoItems[rowIndex] = descuento;
            //        _dataSourceDescuentoItems.ApplySort(p => p.Desde);
            //    };


            //    form.StartPosition = FormStartPosition.CenterParent;
            //    form.ShowDialog(this);
            //}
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

        private object? Unidades_DoWork(object arg)
        {
            if (arg is not Producto item) return null;

            return _unitTypes.TryGetValue(item.UnitOf, out var unitType) ? unitType: null;
        }

        private object? PriceOnDoWork(object arg)
        {
            if (arg is not Producto item) return null;
            return item.Price.ToRoundUp(item.Round).ToCurrency();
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