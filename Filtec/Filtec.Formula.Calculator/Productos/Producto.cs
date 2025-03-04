using Library;
using Filtec.Formula.Calculator.Properties;
using Filtec.Formula.Calculator.Services;
using Filtec.Models;
using Filtec.Services;
using Filtec.Services.Interface;
using Filtec.Formula.Calculator.ConfigurationModel;
using Microsoft.Extensions.Options;

namespace Filtec.Formula.Calculator.Productos;

public partial class Producto : BaseForm
{
    private readonly IProductosService _productosService;
    private readonly ISearchTagsServices searchTagsServices;
    public event EventHandler<Product> OnInformationChange;
    public Product? ProductoItem { get; set; }
    private readonly Dictionary<string, string> _unitTypes;
    private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;

    public Producto(IProductosService productosService, IUnitOfTypesService unitOfTypesService, ISearchTagsServices searchTagsServices,
        ISuppliersServices suppliersServices, IFormDependencyInjectionInvoker dependencyInjectionInvoker, IOptions<NumberConfiguration> options)
    {
        InitializeComponent();
        _productosService = productosService;
        this.searchTagsServices = searchTagsServices;
        _typeSymbols = unitOfTypesService.GetUnitTypesSymbols();
        _unitTypes = unitOfTypesService.GetUnitTypes();
        tags_list.SearchTagsServices = searchTagsServices;

        supplierComponent1.DependencyInjectionInvoker = dependencyInjectionInvoker;
        supplierComponent1.SuppliersServices = suppliersServices;
        volumeDiscountComponent1.DependencyInjectionInvoker = dependencyInjectionInvoker;
        txt_Amount.DecimalPlaces = txt_PriceBruto.DecimalPlaces = txt_ganancia.DecimalPlaces = options.Value.DecimalPlaces;
        txt_PriceVenta.PlaceholderText = txt_precio_unidad.PlaceholderText = txt_PriceBruto.PlaceholderText = 0.ToCurrency(options.Value.DecimalPlaces);
    }

    private void Producto_Load(object sender, EventArgs e)
    {
        tags_list.SetAutoCompleteDataSource();
        cb_Type.DataSource = new BindingSource(_unitTypes, null);

        if (ProductoItem is not null)
        {
            var item = ProductoItem;
            txt_Name.Text = item.Name;
            btn_Add.Text = Resources.Update;
            btn_Add.BackgroundColor = Color.Orange;
            btn_Add.Image = Resources.edit_icon;
            txt_PriceBruto.Value = item.GrossPrice;

            var tags = searchTagsServices.GetList(ProductoItem.SearchTagsIds);
            tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

            if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
            {
                tags_list.Text += tags_list.Delimiter;
            }

            numericUpDown_impuesto.Value = item.Tax.ToType<decimal>();
            numericUpDown_redondeo.Value = item.Round;
            txt_ganancia.Value = item.Revenue;
            txt_Amount.Value = item.Amount;
            cb_Type.SelectedValue = item.UnitOf;
            cb_Units.SelectedValue = item.UnitSymbol; 
            txt_PriceVenta.Text = item.SalePrice.ToCurrency();
            txt_precio_unidad.Text = item.UnitPrice.ToCurrency();

            if (item.IsProfitPercentage)
            {
                radioButton_Procentaje.Checked = true;
            }
            else
            {
                radioButton_Neto.Checked = true;
            }
            supplierComponent1.SetData([..item.Suppliers]);
            volumeDiscountComponent1.SetData([..item.Discounts], item);
        }
        else
        {
            supplierComponent1.SetData(new List<Guid>());
            volumeDiscountComponent1.SetData(new List<DiscountItem>(), null);
        }


        numericUpDown_impuesto.ValueChanged += numericUpDown1_ValueChanged;
        txt_Amount.TextChanged += numericUpDown1_ValueChanged;
        txt_ganancia.TextChanged += numericUpDown1_ValueChanged;
        radioButton_Procentaje.CheckedChanged += numericUpDown1_ValueChanged;
        numericUpDown_redondeo.ValueChanged += numericUpDown1_ValueChanged;
        txt_PriceBruto.TextChanged += numericUpDown1_ValueChanged;
        txt_Name.Focus();

    }
    private void numericUpDown1_ValueChanged(object sender, EventArgs e)
    {
        if (txt_Amount.Value == 0 || txt_PriceBruto.Value == 00)
        {
            return;
        }

        var temp = new Product
        {
            Round = numericUpDown_redondeo.Value.ToType<int>(),
            Revenue = txt_ganancia.Value,
            Tax = numericUpDown_impuesto.Value.ToType<int>(),
            Amount = txt_Amount.Value,
            IsProfitPercentage = radioButton_Procentaje.Checked,
            GrossPrice = txt_PriceBruto.Value
        };

        temp.SetCalculatePrices();

        volumeDiscountComponent1.UpdateDiscounts(temp);

        txt_PriceVenta.Text = temp.SalePrice.ToCurrency();
        txt_precio_unidad.Text = temp.UnitPrice.ToCurrency();
    }

    private void btn_Close_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void btn_Add_Click(object sender, EventArgs e)
    {
        var valid = true;
        superValidator1.Clear();
        superValidator1.Validate(txt_Name, Resources.Error_Name, ref valid);
        superValidator1.Validate(txt_PriceBruto,1, Resources.Error_Price, ref valid);
        if (valid)
        {

            var product = new Product
            {
                Id = ProductoItem?.Id ?? Guid.Empty,
                Name = txt_Name.Text,
                Round = numericUpDown_redondeo.Value.ToType<int>(),
                Revenue = txt_ganancia.Value,
                IsProfitPercentage = radioButton_Procentaje.Checked,
                Amount = txt_Amount.Value,
                Tax = numericUpDown_impuesto.Value.ToType<int>(),
                GrossPrice = txt_PriceBruto.Value,
                UnitOf = cb_Type.SelectedValue.ToString(),
                UnitSymbol = cb_Units.SelectedValue.ToString(),
                CreateDateTime = ProductoItem?.CreateDateTime ?? DateTime.UtcNow,
                Suppliers = supplierComponent1.GetSuppliersIds(),
                SearchTagsIds = tags_list.GetAllTagsIds(),
                Discounts = volumeDiscountComponent1.GetDiscountItem(),
            };

            product.SetCalculatePrices();

            if (ProductoItem is not null)
            {
                product.LogicalIdNumber = ProductoItem.LogicalIdNumber;
                var result = _productosService.Update(product);
                if (result)
                {
                    OnInformationChange?.Invoke(this, product);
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
                var result = _productosService.Add(product);
                if (result)
                {
                    OnInformationChange?.Invoke(this, product);
                    var result2 = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result2 == DialogResult.Yes)
                    {
                        supplierComponent1.SetData(new List<Guid>());
                        volumeDiscountComponent1.SetData(new List<DiscountItem>(), null);
                        txt_Name.Text = "";
                        txt_PriceBruto.Text = "";
                        txt_PriceVenta.Text = "";
                        txt_precio_unidad.Text = "";
                        txt_ganancia.Text = "";
                        radioButton_Procentaje.Checked = true;
                        numericUpDown_impuesto.Value = 1;
                        numericUpDown_redondeo.Value = 0;
                        txt_Amount.Text = "";
                        tags_list.Clear();
                    }
                    else
                    {
                        Close();
                    }
                }
                else
                {
                    MessageBox.Show(Resources.ErrorUpdate, Resources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
}