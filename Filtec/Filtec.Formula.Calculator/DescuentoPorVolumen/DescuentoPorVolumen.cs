using Library;
using Models;
using Prices.Calculation.Helpers;

namespace Filtec.Formula.Calculator.DescuentoPorVolumen
{
    public partial class DescuentoPorVolumen : FiltecBaseForm
    {
        public DescuentoItem? Descuento { get; set; }
        public DescuentoPorVolumen()
        {
            InitializeComponent();
        }


        private void DescuentoPorVolumen_Load(object sender, EventArgs e)
        {
            if (Descuento != null)
            {
                txt_desde.Text = Descuento.Desde.ToString();
                txt_hasta.Text = Descuento.Hasta.ToType<string>();
                txt_descuento.Text = Descuento.Descuento.ToString();
                checkBox1.Checked = Descuento.Hasta != null;
            }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            var valid = true;
            errorProvider1.Clear();
            errorProvider1.Validate(txt_desde, 1, "El valor es requerido. Tiene que ser mayor que 0.", ref valid);
            errorProvider1.Validate(txt_hasta, (txt_desde.Value.ToType<int>() + 1), $"El valor es requerido. Tiene que ser mayor que {(txt_desde.Value.ToType<int>() + 1)}.", ref valid);
            errorProvider1.Validate(txt_descuento, 0, "El valor es requerido. Tiene que ser mayor que 0.", ref valid);

            if (valid)
            {
                var descuento = new DescuentoItem
                {
                    Desde = txt_desde.Value
                };
                if (checkBox1.Checked)
                {
                    descuento.Hasta = txt_hasta.Value;
                }
                descuento.Descuento = txt_descuento.Value;

                OnInformationChange?.Invoke(this, descuento);

                if (!checkBox1.Checked)
                {
                    Close();
                }

                if (Descuento != null)
                {
                    MessageBox.Show(@"El descuento fue actualizado exitosamente.", "", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    var result = MessageBox.Show(@"Desea agregar otro?", "", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);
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

        public void Incrementar(DescuentoItem? descuento)
        {
            if (descuento.Hasta != null)
            {
                txt_desde.Text = (descuento.Hasta + 1).ToString();
                txt_hasta.Text = (descuento.Hasta + txt_hastaAutoAumento.Value).ToString();
            }
            else
            {
                txt_desde.Text = (descuento.Desde + 1).ToString();
                txt_hasta.Text = (descuento.Desde + txt_hastaAutoAumento.Value).ToString();
            }

            txt_descuento.Text = (descuento.Descuento + txt_descuentoAutoAumento.Value).ToString();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txt_hastaAutoAumento.Enabled = txt_hasta.Enabled = checkBox1.Checked;
        }

        public event EventHandler<DescuentoItem> OnInformationChange;
    }
}
