using Data.Interface;
using Library;
using Models;
using Prices.Calculation.Formulas;
using Prices.Calculation.Properties;
using Services.Interface;

namespace Prices.Calculation.Materials
{
    public partial class Material : BaseForm
    {
        private readonly IMaterialesService _materialesService;
        private readonly ISearchTagsHandler _searchTagsHandler;
        public event EventHandler<MaterialItem> OnInformationChange;
        public MaterialItem? MaterialItem { get; internal set; }
        private readonly Dictionary<string, string> _unitTypes;
        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;

        public Material(IMaterialesService materialesHandler, IUnitOfTypesService unitOfTypesService, ISearchTagsHandler searchTagsHandler)
        {
            _materialesService = materialesHandler;
            _searchTagsHandler = searchTagsHandler;
            InitializeComponent();
            txt_Price.PlaceholderText = 0.ToCurrency();
            _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
            _unitTypes = unitOfTypesService.GetUnitTypes();
            tags_list.SearchTagsHandler = searchTagsHandler;
        }

        private void Material_Load(object sender, EventArgs e)
        {
            cb_Type.DataSource = new BindingSource(_unitTypes, null);

            if (MaterialItem != null)
            {
                var product = MaterialItem;
                txt_Name.Text = product.Name;
                txt_Amount.Text = product.Amount.ToString();
                txt_Price.Text = product.Price.ToString();
                cb_Type.SelectedValue = product.UnitOf;
                cb_Units.SelectedValue = product.UnitSymbol;
                btn_Add.Text = Resources.Update;

                var tags = _searchTagsHandler.GetList(MaterialItem.SearchTagsIds);
                tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

                if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
                {
                    tags_list.Text += tags_list.Delimiter;
                }
            }
        }

        private void cb_Type_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (cb_Type.SelectedItem != null)
            {
                var value = _typeSymbols[cb_Type.SelectedValue.ToString()];
                cb_Units.DataSource = new BindingSource(value, null);
            }
        }

        private void btnSalvar_Click(object sender, System.EventArgs e)
        {
            var valid = true;
            superValidator1.Clear();
            superValidator1.Validate(txt_Name,  Resources.Error_Name, ref valid);
            superValidator1.Validate(txt_Amount, 1, Resources.Error_Amount, ref valid);
            superValidator1.Validate(txt_Price, 1, Resources.Error_Price, ref valid);
            superValidator1.Validate(cb_Type, Resources.Error_Type, ref valid);
            superValidator1.Validate(cb_Units, Resources.Error_Units, ref valid);

            if (valid)
            {
                var model = new MaterialItem
                {
                    Id = MaterialItem?.Id ?? Guid.Empty,
                    Name = txt_Name.Text,
                    UnitOf = cb_Type.SelectedValue.ToString(),
                    UnitSymbol = cb_Units.SelectedValue.ToString(),
                    Amount = txt_Amount.GetDecimalValue(),
                    Price = txt_Price.Text.CurrencyToDecimal()
                };


                model.SearchTagsIds = tags_list.GetAllTagsIds();

                if (MaterialItem != null)
                {
                    _materialesService.Update(model);
                    OnInformationChange?.Invoke(this, model);
                    MessageBox.Show(Resources.SuccessUpdate, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    _materialesService.Add(model);
                    OnInformationChange?.Invoke(this, model);
                    var result = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        cb_Type.SelectedIndex = 0;
                        txt_Name.Text = "";
                        txt_Amount.Text = "";
                        txt_Price.Text = "";
                    }
                    else
                    {
                        Close();
                    }
                }
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
