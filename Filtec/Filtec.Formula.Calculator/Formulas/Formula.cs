using System.ComponentModel;
using Filtec.Formula.Calculator.ConfigurationModel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Formula.Calculator.Services;
using Filtec.Formula.Calculator.VolumeDiscount;
using Filtec.Models;
using Filtec.Services;
using Filtec.Services.Interface;
using Library;
using Microsoft.Extensions.Options;

namespace Filtec.Formula.Calculator.Formulas;

public partial class Formula : BaseForm
{
    private BindingList<MaterialItem> _dataSourceMateriales;
    private readonly IFormDependencyInjectionInvoker _dependencyInjectionInvoker;

    private readonly IFormulasService _formulasService;
    private readonly ISearchTagsServices searchTagsServices;
    private readonly IUnitOfTypesService _unitOfTypesService;
    private readonly Dictionary<string, string> _unitTypes;
    private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;
    public event EventHandler<Models.Formula> OnInformationChange;
    public Models.Formula? FormulaItem { get; set; }

    public Formula(IFormDependencyInjectionInvoker dependencyInjectionInvoker,
        IUnitOfTypesService unitOfTypesService, IFormulasService formulasService, ISearchTagsServices searchTagsServices, IOptions<NumberConfiguration> options)
    {
        InitializeComponent();
        _dependencyInjectionInvoker = dependencyInjectionInvoker;
        _unitOfTypesService = unitOfTypesService;
        _formulasService = formulasService;
        this.searchTagsServices = searchTagsServices;
        txt_PriceBruto.PlaceholderText = 0.ToCurrency();
        _unitTypes = unitOfTypesService.GetUnitTypes();
        _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
        Unidades.DoWork += Unidades_DoWork;
        Price.DoWork += PriceOnDoWork;
        volumeDiscountComponent1.DependencyInjectionInvoker = dependencyInjectionInvoker;
        tags_list.SearchTagsServices = searchTagsServices;

        txt_Amount.DecimalPlaces = txt_ganancia.DecimalPlaces = options.Value.DecimalPlaces;
        txt_PriceVenta.PlaceholderText = txt_precio_unidad.PlaceholderText = txt_PriceBruto.PlaceholderText = 0.ToCurrency(options.Value.DecimalPlaces);
    }

    private void Formula_Load(object sender, EventArgs e)
    {
        tags_list.SetAutoCompleteDataSource();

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
                var tags = searchTagsServices.GetList(FormulaItem.SearchTagsIds);
                tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

                if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
                {
                    tags_list.Text += tags_list.Delimiter;
                }
            }


            numericUpDown_impuesto.Value = formula.Tax.ToType<decimal>();
            numericUpDown_redondeo.Value = formula.Round;
            txt_ganancia.Text = formula.Revenue.ToString();
            txt_Amount.Value = formula.Amount;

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


            _dataSourceMateriales = new BindingList<MaterialItem>([.. formula.Materials]);
            volumeDiscountComponent1.SetData([.. formula.Discounts], FormulaItem);

            txt_PriceVenta.Text = FormulaItem.SalePrice.ToCurrency();
            txt_PriceBruto.Text = FormulaItem.GrossPrice.ToCurrency();
            txt_precio_unidad.Text = FormulaItem.UnitPrice.ToCurrency();
        }
        else
        {
            _dataSourceMateriales = new BindingList<MaterialItem>();
            volumeDiscountComponent1.SetData(new List<DiscountItem>(), null);
        }

        _dataSourceMateriales.ListChanged += DataSourceMaterialesOnListChanged;

        dgw_Ingredients.DataSource = _dataSourceMateriales;
        btn_edit_product.Enabled = btn_delete_product.Enabled = _dataSourceMateriales.Any();

        numericUpDown_impuesto.ValueChanged += numericUpDown1_ValueChanged;
        txt_Amount.TextChanged += numericUpDown1_ValueChanged;
        txt_ganancia.TextChanged += numericUpDown1_ValueChanged;
        radioButton_Procentaje.CheckedChanged += numericUpDown1_ValueChanged;
        numericUpDown_redondeo.ValueChanged += numericUpDown1_ValueChanged;
    }

    private void DataSourceMaterialesOnListChanged(object o, ListChangedEventArgs listChangedEventArgs)
    {
        CalculatePrices();
    }

    private void numericUpDown1_ValueChanged(object sender, EventArgs e)
    {
        CalculatePrices();
    }

    private void BtnAddProductClick(object sender, EventArgs e)
    {
        var form = _dependencyInjectionInvoker.GetForm<Items>();
        form.OnInformationChange += (o, ingredient) =>
        {

            var rowIndex = _dataSourceMateriales.ToList()
                .FindIndex(p => p.MaterialId == ingredient.MaterialId && p.UnitSymbol== ingredient.UnitSymbol);
            if (rowIndex > -1)
            {
                var item = _dataSourceMateriales[rowIndex];
                item.Amount += ingredient.Amount;
                item.Round = ingredient.Round;
                item.Price += ingredient.Price;
                _dataSourceMateriales.ResetItem(rowIndex);
            }
            else
            {
                _dataSourceMateriales.Add(ingredient);
            }

            
            btn_edit_product.Enabled = btn_delete_product.Enabled = _dataSourceMateriales.Any(); 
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

            form.OnInformationChange += (o, ingredient) =>
            {
                _dataSourceMateriales[rowIndex] = ingredient;
            };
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

    private void btn_Close_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void CalculatePrices()
    {
        var temp = new Models.Formula
        {
            Round = numericUpDown_redondeo.Value.ToType<int>(),
            Revenue = txt_ganancia.Value,
            Tax = numericUpDown_impuesto.Value.ToType<int>(),
            Amount = txt_Amount.Value,
            IsProfitPercentage = radioButton_Procentaje.Checked,
            Materials = _dataSourceMateriales.ToList()
        };

        temp.SetCalculatePrices();

        txt_PriceVenta.Text = temp.SalePrice.ToCurrency();
        txt_PriceBruto.Text = temp.GrossPrice.ToCurrency();
        txt_precio_unidad.Text = temp.UnitPrice.ToCurrency();
        volumeDiscountComponent1.UpdateDiscounts(temp);
    }

    private void btn_Add_Click(object sender, EventArgs e)
    {
        var valid = true;
        superValidator1.Clear();
        superValidator1.Validate(txt_Name, Resources.Error_Name, ref valid);
        superValidator1.Validate(dgw_Ingredients, @"Los materiales son requeridos.", ref valid);

        if (valid)
        {
            var model = new Models.Formula
            {
                Id = FormulaItem?.Id ?? Guid.Empty,
                Name = txt_Name.Text,
                Round = numericUpDown_redondeo.Value.ToType<int>(),
                Revenue = txt_ganancia.Value,
                IsProfitPercentage = radioButton_Procentaje.Checked,
                Amount = txt_Amount.Value,
                Tax = numericUpDown_impuesto.Value.ToType<int>(),
                UnitOf = cb_Type.SelectedValue.ToString(),
                UnitSymbol = cb_Units.SelectedValue.ToString(),
                CreateDateTime = FormulaItem?.CreateDateTime ?? DateTime.UtcNow
            };


            model.Materials = _dataSourceMateriales.ToList();
            model.Discounts = volumeDiscountComponent1.GetDiscountItem();
            model.SearchTagsIds = tags_list.GetAllTagsIds();
            model.SetCalculatePrices();

            if (FormulaItem is not null)
            {
                var result = _formulasService.Update(model);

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
                var result = _formulasService.Add(model);
                if (result)
                {
                    OnInformationChange?.Invoke(this, model);
                    var result2 = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result2 == DialogResult.Yes)
                    {
                        btn_edit_product.Enabled = btn_delete_product.Enabled = false;
                        txt_Name.Text = "";
                        txt_PriceBruto.Text = "";
                        txt_PriceVenta.Text = "";
                        txt_precio_unidad.Text = "";
                        txt_ganancia.Text = @"10";
                        radioButton_Procentaje.Checked = true;
                        numericUpDown_impuesto.Value = 1;
                        numericUpDown_redondeo.Value = 0;
                        txt_Amount.Text = "";
                        _dataSourceMateriales.Clear();
                        volumeDiscountComponent1.SetData(new List<DiscountItem>(), null);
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

    private object? Unidades_DoWork(object arg, DataGridViewTextBoxCell cel)
    {
        if (arg is not MaterialItem item) return null;
        return _unitOfTypesService.GetUnitOfSymbolDisplayName(item.UnitOf, item.UnitSymbol);
    }

    private object? PriceOnDoWork(object arg, DataGridViewTextBoxCell cel)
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