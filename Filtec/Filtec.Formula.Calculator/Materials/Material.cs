using Filtec.Formula.Calculator.ConfigurationModel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Formula.Calculator.Services;
using Filtec.Services.Interface;
using Library;
using Microsoft.Extensions.Options;

namespace Filtec.Formula.Calculator.Materials;

public partial class Material : BaseForm
{
    private readonly ISearchTagsServices _searchTagsServices;
    private readonly IMaterialesService materialesService;
    public event EventHandler<Models.Material> OnInformationChange;
    public Models.Material? MaterialItem { get; set; }
    private readonly Dictionary<string, string> _unitTypes;
    private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;

    public Material(ISearchTagsServices searchTagsServices, IUnitOfTypesService unitOfTypesService, 
        IMaterialesService materialesService, ISuppliersServices suppliersServices, 
        IFormDependencyInjectionInvoker dependencyInjectionInvoker, IOptions<NumberConfiguration> options)
    {
        InitializeComponent();
        
        txt_Amount.DecimalPlaces = txt_Price.DecimalPlaces = options.Value.DecimalPlaces;

        _searchTagsServices = searchTagsServices;
        this.materialesService = materialesService;
        _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
        _unitTypes = unitOfTypesService.GetUnitTypes();
        tags_list.SearchTagsServices = searchTagsServices;
        supplierComponent1.DependencyInjectionInvoker = dependencyInjectionInvoker;
        supplierComponent1.SuppliersServices = suppliersServices;
        txt_Price.PlaceholderText = 0.ToCurrency(options.Value.DecimalPlaces);
    }

    private void FiltecMaterial_Load(object sender, EventArgs e)
    {
        tags_list.SetAutoCompleteDataSource();
        cb_Type.DataSource = new BindingSource(_unitTypes, null);
       
        if (MaterialItem is not null)
        {
            var item = MaterialItem;
            txt_Name.Text = item.Name;
            txt_Amount.Value = item.Amount;
            txt_Price.Value = item.Price;
            cb_Type.SelectedValue = item.UnitOf;
            cb_Units.SelectedValue = item.UnitSymbol;
            btn_Add.Text = Resources.Update;
            btn_Add.BackgroundColor = Color.Orange;
            btn_Add.Image = Resources.edit_icon;

            var tags = _searchTagsServices.GetList(MaterialItem.SearchTagsIds);
            tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

            if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
            {
                tags_list.Text += tags_list.Delimiter;
            }

            supplierComponent1.SetData([..item.Suppliers]);
        }
        else
        {
            supplierComponent1.SetData(new List<Guid>());
        }
        txt_Name.Focus();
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
        superValidator1.Validate(txt_Name, Resources.Error_Name, ref valid);
        superValidator1.Validate(txt_Amount, 0, Resources.Error_Amount, ref valid);
        superValidator1.Validate(txt_Price, 1, Resources.Error_Price, ref valid);
        superValidator1.Validate(cb_Type, Resources.Error_Type, ref valid);
        superValidator1.Validate(cb_Units, Resources.Error_Units, ref valid);

        if (valid)
        {
            var model = new Models.Material
            {
                Id = MaterialItem?.Id ?? Guid.Empty,
                Name = txt_Name.Text,
                UnitOf = cb_Type.SelectedValue.ToString(),
                UnitSymbol = cb_Units.SelectedValue.ToString(),
                Amount = txt_Amount.Value,
                Price = txt_Price.Value,
                SearchTagsIds = tags_list.GetAllTagsIds(),
                Suppliers = supplierComponent1.GetSuppliersIds(),
                CreateDateTime = MaterialItem?.CreateDateTime ?? DateTime.UtcNow,
            };


            if (MaterialItem is not null)
            {
                model.LogicalIdNumber = MaterialItem.LogicalIdNumber;
                var result = materialesService.Update(model);
                if (result)
                {
                    OnInformationChange?.Invoke(this, model);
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
                var result = materialesService.Add(model);
                if (result)
                {
                    OnInformationChange?.Invoke(this, model);
                    var result2 = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result2 == DialogResult.Yes)
                    {
                        cb_Type.SelectedIndex = 0;
                        txt_Name.Text = "";
                        txt_Amount.Text = "";
                        txt_Price.Text = "";
                        supplierComponent1.SetData(new List<Guid>());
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

}