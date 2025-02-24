using Data.Interface;
using Filtec.Formula.Calculator.Properties;
using Library;
using Prices.Calculation;
using Prices.Calculation.Models;
using Services.Interface;
using Telerik.WinControls.Data;

namespace Filtec.Formula.Calculator.Formulas
{
    public partial class Items : BaseForm
    {
        public MaterialItem? Ingredient { get; set; }

        private readonly IMaterialesService materialesService;
        private readonly Dictionary<string, string> _unitOfTypeList;
        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;
        private readonly IConverterService _converterService;
        private readonly ISearchTagsServices _searchTagsHandler;
        private decimal currentPrice = 0;
        public Items(IMaterialesService materialesService, IUnitOfTypesService unitOfTypesService, IConverterService converterService, ISearchTagsServices searchTagsHandler)
        {
            this.materialesService = materialesService;
            _converterService = converterService;
            _searchTagsHandler = searchTagsHandler;
            _unitOfTypeList = unitOfTypesService.GetUnitTypes();
            _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
            InitializeComponent();
        }

        private void Items_Load(object sender, EventArgs e)
        {
            txt_Price.PlaceholderText = 0.ToCurrency();
            LoadData();
            if (Ingredient is not null)
            {
                groupBox_search_by_tag.Enabled = cb_Ingredients.Enabled = false;
                cb_Ingredients.SelectedValue = Ingredient.MaterialId;
                txt_Amount.Text = Ingredient.Amount.ToType<string>();
                cb_Units.SelectedValue = Ingredient.UnitSymbol;
                currentPrice = Ingredient.Price;
                txt_Price.Text = currentPrice.ToRoundUp(Ingredient.Round).ToCurrency();
                btn_Add.Text = Properties.Resources.Update;
                btn_Add.BackgroundColor = Color.Orange;
                btn_Add.Image = Resources.edit_icon;
                numericUpDown_redondeo.Value = Ingredient.Round;
            }
            else
            {
                var tags = materialesService.GetAllTags();
                var source = _searchTagsHandler.GetList(tags);
                filter_Tags.AutoCompleteDataSource = new BindingSource(source, string.Empty);
                filter_Tags.Items.CollectionChanged += OnItemsCollectionChanged;
            }
        }

        private void LoadData()
        {
            var tags = filter_Tags.Items.Select(item => Guid.Parse(item.Value.ToString())).ToList();
            var products = materialesService.GetList(tags);
            cb_Ingredients.DataSource = new BindingSource(products, null);
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            NewMethod();
        }

        private void NewMethod()
        {
            waitControl1.Visible = true;
            Task.Run(() =>
            {
              btn_search.Invoke(() =>
                {
                    LoadData();
                    waitControl1.Visible = false;
                });
            });
        }

        private void OnItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
        {
            if (checkBox1.Checked)
            {
                NewMethod();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            btn_search.Enabled = !checkBox1.Checked;
        }

        private void cb_Ingredients_SelectedIndexChanged(object sender, EventArgs e)
        {
            var currentRow = cb_Ingredients.SelectedItem;

            if (currentRow is not null && currentRow is Material)
            {
                var cells = currentRow as Material;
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
                var ingredient = cb_Ingredients.SelectedItem as Material;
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
            superValidator1.Clear();
            superValidator1.Validate(cb_Ingredients, Resources.Error_Name, ref valid);
            superValidator1.Validate(txt_Amount, 1, Resources.Error_Amount, ref valid);
            superValidator1.Validate(cb_Ingredients, Resources.Error_Material, ref valid);

            if (valid)
            {
                if (cb_Ingredients.SelectedItem is Material productItem)
                {
                    var ingredient = new MaterialItem
                    {
                        Name = productItem.Name,
                        MaterialId = productItem.Id,
                        UnitOf = productItem.UnitOf,
                        UnitSymbol = cb_Units.SelectedValue.ToString(),
                        Amount = txt_Amount.GetDecimalValue(),
                        Price = txt_Price.Text.CurrencyToDecimal(),
                        Round = numericUpDown_redondeo.Value.ToType<int>()
                    };

                    OnInformationChange?.Invoke(this, ingredient);


                    if (Ingredient is not null)
                    {
                        MessageBox.Show(Resources.SuccessUpdate, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    else
                    {
                        var result = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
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


        public event EventHandler<MaterialItem> OnInformationChange;
    }
}
