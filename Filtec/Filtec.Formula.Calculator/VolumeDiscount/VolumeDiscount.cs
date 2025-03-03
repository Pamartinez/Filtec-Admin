using Filtec.Formula.Calculator.ConfigurationModel;
using Filtec.Formula.Calculator.Properties;
using Filtec.Models;
using Library;
using Microsoft.Extensions.Options;

namespace Filtec.Formula.Calculator.VolumeDiscount;

public partial class VolumeDiscount : BaseForm
{
    public DiscountItem? Descuento { get; set; }

    public event EventHandler<DiscountItem> OnInformationChange;
    public VolumeDiscount(IOptions<NumberConfiguration> options)
    {
        InitializeComponent();
        txt_descuento.DecimalPlaces = options.Value.DecimalPlaces;
    }

    private void DescuentoPorVolumen_Load(object sender, EventArgs e)
    {
        if (Descuento is not null)
        {
            txt_desde.Text = Descuento.From.ToString();
            txt_hasta.Text = Descuento.To.ToType<string>();
            txt_descuento.Value = Descuento.Discount;
            checkBox1.Checked = Descuento.To is not null;
            btn_Add.Text = Resources.Update;
            btn_Add.BackgroundColor = Color.Orange;
            btn_Add.Image = Resources.edit_icon;
        }
    }
    private void btn_save_Click(object sender, EventArgs e)
    {
        var valid = true;
        superValidator1.Clear();
        superValidator1.Validate(txt_desde, 1, Resources.Error_From, ref valid);
        superValidator1.Validate(txt_hasta, txt_desde.Value.ToType<int>() + 1, string.Format(Resources.Error_To, txt_desde.GetInt32Value() + 1), ref valid);
        superValidator1.Validate(txt_descuento, 0, @"El descuento es requerido", ref valid);

        if (valid)
        {
            var descuento = new DiscountItem
            {
                From = txt_desde.GetInt32Value(),
                Discount = txt_descuento.Value
            };

            if (checkBox1.Checked)
            {
                descuento.To = txt_hasta.GetInt32Value();
            }

            OnInformationChange?.Invoke(this, descuento);

            if (!checkBox1.Checked)
            {
                Close();
            }

            if (Descuento is not null)
            {
                MessageBox.Show(Resources.SuccessUpdate, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
            {
                var result = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    Incrementar(descuento);
                }
                else
                {
                    Close();
                }
            }
        }
    }

    public void Incrementar(DiscountItem? descuento)
    {
        if (descuento.To is not null)
        {
            txt_desde.Value = descuento.To.ToType<double>() + 1;
            txt_hasta.Value = descuento.To.ToType<double>() + txt_hastaAutoAumento.Value;
        }
        else
        {
            txt_desde.Value = descuento.From.ToType<double>() + 1;
            txt_hasta.Value = descuento.From.ToType<double>() + txt_hastaAutoAumento.Value;
        }

        txt_descuento.Value = descuento.Discount + txt_descuentoAutoAumento.Value;
    }

    private void btn_Close_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
        txt_hastaAutoAumento.Enabled = txt_hasta.Enabled = checkBox1.Checked;
    }
}