using Windows.Common.Helpers;
using Library;
using Models;
using Services;
using Services.Interface;
using Telerik.WinControls.Data;

namespace Filtec.Formula.Calculator.Formulas
{
    public partial class Items : FiltecBaseForm
    {
        public Producto? Ingredient { get; set; }

        private readonly IMaterialesService _materialesService;
        private readonly Dictionary<string, string> _unitOfTypeList;
        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;
        private readonly IConverterService _converterService;
        private decimal currentPrice = 0;
        public Items(IMaterialesService materialesService, IUnitOfTypesService unitOfTypesService, IConverterService converterService)
        {
            _materialesService = materialesService;
            _converterService = converterService;
            _unitOfTypeList = unitOfTypesService.GetUnitTypes();
            _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
            InitializeComponent();
        }

        private void Items_Load(object sender, EventArgs e)
        {
            txt_Price.PlaceholderText = 0.ToString("C");
            LoadData();
            if (Ingredient != null)
            {
                groupBox_search_by_tag.Enabled = cb_Ingredients.Enabled = false;
                cb_Ingredients.SelectedValue = Ingredient.ProductId;
                txt_Amount.Text = Ingredient.Amount.ToType<string>();
                cb_Units.SelectedValue = Ingredient.UnitSymbol;
                currentPrice = Ingredient.Price;
                txt_Price.Text = currentPrice.ToRoundUp(Ingredient.Round).ToCurrency();
                btn_save.Text = @"Actualizar";
                numericUpDown_redondeo.Value = Ingredient.Round;
            }
            else
            {
                filter_Tags.AutoCompleteDataSource = new BindingSource(_materialesService.GetAllTag(), string.Empty);
                filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;
            }

        }

        private void LoadData()
        {
            var tags = filter_Tags.Items.Select(item => item.Text).ToHashSet();
            var products = _materialesService.GetList(tags);
            cb_Ingredients.DataSource = new BindingSource(products, null);
        }

        private void OnItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            if (checkBox1.Checked)
            {
                waitControl1.Visible = true;
                LoadData();
                waitControl1.Visible = false;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            btn_search.Enabled = !checkBox1.Checked;
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            waitControl1.Visible = true;
            LoadData();
            waitControl1.Visible = false;
        }

        private void cb_Ingredients_SelectedIndexChanged(object sender, EventArgs e)
        {
            var currentRow = cb_Ingredients.SelectedItem;

            if (currentRow != null && currentRow is MaterialItem)
            {
                var cells = currentRow as MaterialItem;
                var unitsOfTypes = _unitOfTypeList[cells.UnitOf];
                var value = _typeSymbols[unitsOfTypes];
                cb_Units.DataSource = new BindingSource(value, null);
            }
        }

        private void cb_Units_SelectedIndexChanged(object sender, EventArgs e)
        {
            calculate_Price();
        }

        private void txt_Amount_KeyUp(object sender, KeyEventArgs e)
        {
            calculate_Price();
        }
        private void calculate_Price()
        {
            if (!string.IsNullOrEmpty(txt_Amount.Text))
            {
                var round = numericUpDown_redondeo.Value.ToType<int>();
                var ingredient = cb_Ingredients.SelectedItem as MaterialItem;
                currentPrice= _converterService
                    .GetPriceOfIngredient(ingredient, cb_Units.SelectedValue.ToString(), txt_Amount.GetDecimalValue());
                txt_Price.Text = currentPrice.ToRoundUp(round).ToCurrency();
            }
            else
            {
                txt_Price.Text = "";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var valid = true;
            errorProvider1.Clear();
            errorProvider1.Validate(cb_Ingredients, "El nombre es requerido.", ref valid);
            errorProvider1.Validate(txt_Amount, 1, "El monto es requerido. Tiene que ser mayor que 0.", ref valid);
            errorProvider1.Validate(cb_Ingredients, "El material es requerido.", ref valid);

            if (valid)
            {
                if (cb_Ingredients.SelectedItem is MaterialItem productItem)
                {
                    var ingredient = new Producto
                    {
                        Name = productItem.Name,
                        ProductId = productItem.Id,
                        UnitOf = productItem.UnitOf,
                        UnitSymbol = cb_Units.SelectedValue.ToString(),
                        Amount = txt_Amount.GetDecimalValue(),
                        Price = txt_Price.Text.CurrencyToDecimal(),
                        Round = numericUpDown_redondeo.Value.ToType<int>()
                    };

                    OnInformationChange?.Invoke(this, ingredient);


                    if (Ingredient != null)
                    {
                        MessageBox.Show(@"El material fue actualizado exitosamente.", "", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        Close();
                    }
                    else
                    {
                        var result = MessageBox.Show(@"Desea agregar otro?", "", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);
                        if (result == DialogResult.Yes)
                        {
                            cb_Ingredients.SelectedIndex = 0;
                            txt_Amount.Text = "";
                            cb_Units.SelectedIndex = 0;
                            txt_Price.Text = "";
                        }
                        else
                        {
                            Close();
                        }
                    }
                }
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }


        public event EventHandler<Producto> OnInformationChange;
    }
}
