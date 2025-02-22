using Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;
using Library;
using Prices.Calculation;
using Prices.Calculation.Helpers;
using Prices.Calculation.Models;
using Prices.Calculation.Properties;
using Services.Interface;

namespace Filtec.Formula.Calculator.Materials;

public partial class FiltecMaterial : BaseForm
{
    private readonly ISearchTagsHandler _searchTagsHandler;
    private readonly IMaterialsWithSuppliersServices _materialsWithSuppliersServices;
    public event EventHandler<Material> OnInformationChange;
    public Material? MaterialItem { get; set; }
    private readonly Dictionary<string, string> _unitTypes;
    private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;
    private SortableBindingList<Supplier> _dataSourceSuppliers;

    public FiltecMaterial(ISearchTagsHandler searchTagsHandler, IUnitOfTypesService unitOfTypesService, IMaterialsWithSuppliersServices materialsWithSuppliersServices)
    {
        _searchTagsHandler = searchTagsHandler;
        _materialsWithSuppliersServices = materialsWithSuppliersServices;
        InitializeComponent();
        txt_Price.PlaceholderText = 0.ToCurrency();
        _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
        _unitTypes = unitOfTypesService.GetUnitTypes();
        tags_list.SearchTagsHandler = searchTagsHandler;
    }

    private void FiltecMaterial_Load(object sender, EventArgs e)
    {
        cb_Type.DataSource = new BindingSource(_unitTypes, null);

        if (MaterialItem is not null)
        {
            var product = MaterialItem;
            txt_Name.Text = product.Name;
            txt_Amount.Text = product.Amount.ToString();
            txt_Price.Text = product.Price.ToString();
            cb_Type.SelectedValue = product.UnitOf;
            cb_Units.SelectedValue = product.UnitSymbol;
            btn_Add.Text = PublicResources.Update;

            var tags = _searchTagsHandler.GetList(MaterialItem.SearchTagsIds);
            tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

            if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
            {
                tags_list.Text += tags_list.Delimiter;
            }
        }
        else
        {
            _dataSourceSuppliers = new SortableBindingList<Supplier>();
        }
    }

    private void cb_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cb_Type.SelectedItem is not null)
        {
            var value = _typeSymbols[cb_Type.SelectedValue.ToString()];
            cb_Units.DataSource = new BindingSource(value, null);
        }
    }

    private void btn_Add_Click(object sender, EventArgs e)
    {
        var valid = true;
        superValidator1.Clear();
        superValidator1.Validate(txt_Name, PublicResources.Error_Name, ref valid);
        superValidator1.Validate(txt_Amount, 1, PublicResources.Error_Amount, ref valid);
        superValidator1.Validate(txt_Price, 1, PublicResources.Error_Price, ref valid);
        superValidator1.Validate(cb_Type, PublicResources.Error_Type, ref valid);
        superValidator1.Validate(cb_Units, PublicResources.Error_Units, ref valid);

        if (valid)
        {
            var model = new Material
            {
                Id = MaterialItem?.Id ?? Guid.Empty,
                Name = txt_Name.Text,
                UnitOf = cb_Type.SelectedValue.ToString(),
                UnitSymbol = cb_Units.SelectedValue.ToString(),
                Amount = txt_Amount.GetDecimalValue(),
                Price = txt_Price.Text.CurrencyToDecimal(),
                SearchTagsIds = tags_list.GetAllTagsIds(),
                Suppliers = new List<Guid>()
            };


            if (MaterialItem is not null)
            {
                var result = _materialsWithSuppliersServices.Update(model);
                if (result)
                {
                    OnInformationChange?.Invoke(this, model);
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
                var result = _materialsWithSuppliersServices.Add(model);
                if (result)
                {
                    OnInformationChange?.Invoke(this, model);
                    var result2 = MessageBox.Show(PublicResources.AddAnotherOne, PublicResources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result2 == DialogResult.Yes)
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
                else
                {
                    MessageBox.Show(PublicResources.ErrorInsert, PublicResources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}