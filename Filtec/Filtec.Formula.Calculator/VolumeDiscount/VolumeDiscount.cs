using Filtec.Formula.Calculator.Properties;
using Library;
using Prices.Calculation;
using Prices.Calculation.Models;

namespace Filtec.Formula.Calculator.VolumeDiscount
{
    public partial class VolumeDiscount : BaseForm
    {
        public DiscountItem? Descuento { get; set; }

        public event EventHandler<DiscountItem> OnInformationChange;
        public VolumeDiscount()
        {
            InitializeComponent();
        }


        private void DescuentoPorVolumen_Load(object sender, EventArgs e)
        {
            if (Descuento is not null)
            {
                txt_desde.Text = Descuento.From.ToString();
                txt_hasta.Text = Descuento.To.ToType<string>();
                txt_descuento.Text = Descuento.Discount.ToString();
                checkBox1.Checked = Descuento.To is not null;
                btn_Add.Text = Properties.Resources.Update;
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
            superValidator1.Validate(txt_descuento, 0, Resources.Error_From, ref valid);

            if (valid)
            {
                var descuento = new DiscountItem
                {
                    From = txt_desde.GetInt32Value()
                };
                if (checkBox1.Checked)
                {
                    descuento.To = txt_hasta.GetInt32Value();
                }
                descuento.Discount = txt_descuento.GetInt32Value();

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
                txt_desde.Text = (descuento.To + 1).ToString();
                txt_hasta.Text = (descuento.To + txt_hastaAutoAumento.Value).ToString();
            }
            else
            {
                txt_desde.Text = (descuento.From + 1).ToString();
                txt_hasta.Text = (descuento.From + txt_hastaAutoAumento.Value).ToString();
            }

            txt_descuento.Text = (descuento.Discount + txt_descuentoAutoAumento.Value).ToString();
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
}
