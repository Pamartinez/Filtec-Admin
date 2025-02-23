using Data.Interface;
using Filtec.Formula.Calculator.Suppliers;
using Filtec.Services.Interface;
using Library;
using Prices.Calculation;
using Prices.Calculation.Models;
using Prices.Calculation.Properties;
using Prices.Calculation.Services;
using Services.Interface;
using IFormDependencyInjectionInvoker = Filtec.Formula.Calculator.Services.IFormDependencyInjectionInvoker;

namespace Filtec.Formula.Calculator.Materials;

public partial class FiltecMaterial : BaseForm
{
    private readonly ISearchTagsHandler _searchTagsHandler;
    private readonly IMaterialsWithSuppliersServices _materialsWithSuppliersServices;
    private readonly ISuppliersServices _suppliersServices;
    public event EventHandler<Material> OnInformationChange;
    public Material? MaterialItem { get; set; }
    private readonly Dictionary<string, string> _unitTypes;
    private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;
    private SortableBindingList<Models.Supplier> _dataSourceSuppliers;
    private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;

    public FiltecMaterial(ISearchTagsHandler searchTagsHandler, IUnitOfTypesService unitOfTypesService, IMaterialsWithSuppliersServices materialsWithSuppliersServices, ISuppliersServices suppliersServices, IFormDependencyInjectionInvoker dependencyInjectionInvoker)
    {
        _searchTagsHandler = searchTagsHandler;
        _materialsWithSuppliersServices = materialsWithSuppliersServices;
        _suppliersServices = suppliersServices;
        _dependencyInjectionInvoker = dependencyInjectionInvoker;
        InitializeComponent();
        txt_Price.PlaceholderText = 0.ToCurrency();
        _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
        _unitTypes = unitOfTypesService.GetUnitTypes();
        tags_list.SearchTagsHandler = searchTagsHandler;
    }

    private void FiltecMaterial_Load(object sender, EventArgs e)
    {
        tags_list.SetAutoCompleteDataSource();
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
            btn_Add.BackgroundColor = Color.Orange;
            btn_Add.Image = Properties.Resources.edit_icon;

            var tags = _searchTagsHandler.GetList(MaterialItem.SearchTagsIds);
            tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

            if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
            {
                tags_list.Text += tags_list.Delimiter;
            }

            var suppliers = _suppliersServices.GeList(MaterialItem.Suppliers);
            _dataSourceSuppliers = new SortableBindingList<Models.Supplier>(suppliers);
        }
        else
        {
            _dataSourceSuppliers = new SortableBindingList<Models.Supplier>();
        }

        btn_BorrarSuppliers.Enabled = btn_DetailsSuppliers.Enabled = _dataSourceSuppliers.Any();
        dgw_Suppliers.DataSource = _dataSourceSuppliers;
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
                Suppliers = _dataSourceSuppliers.Select(p => p.Id).ToList(),
                CreateDateTime = MaterialItem?.CreateDateTime ?? DateTime.UtcNow,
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

    private void btn_AgregarDescuento_Click(object sender, EventArgs e)
    {
        var form = _dependencyInjectionInvoker.GetForm<ManageSuppliers>();
        form.OnInformationChange += (o, items) =>
        {
            _dataSourceSuppliers.Clear();
            foreach (var item in items)
            {
                _dataSourceSuppliers.Add(item);
            }
            btn_BorrarSuppliers.Enabled = btn_DetailsSuppliers.Enabled = _dataSourceSuppliers.Any();
        };
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog(this);
    }

    private void btn_BorrarSuppliers_Click(object sender, EventArgs e)
    {
        var selectedRow = dgw_Suppliers.CurrentRow;
        if (selectedRow is not null)
        {
            var rowIndex = selectedRow.Index;
            _dataSourceSuppliers.RemoveAt(rowIndex);
        }
        else
        {
            MessageBox.Show(PublicResources.SelectRowForDelete);
        }

        btn_BorrarSuppliers.Enabled = btn_DetailsSuppliers.Enabled = _dataSourceSuppliers.Any();
    }

    private void btn_DetailsSuppliers_Click(object sender, EventArgs e)
    {
        var currentRow = dgw_Suppliers.CurrentRow;
        if (currentRow is { DataBoundItem: Models.Supplier item })
        {
            var form = _dependencyInjectionInvoker.GetForm<Supplier>();
            form.Item = item;
            form.OnInformationChange += (o, ingredient) =>
            {
                var rowIndex = dgw_Suppliers.CurrentRow.Index;
                _dataSourceSuppliers[rowIndex] = ingredient;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }
    }
}