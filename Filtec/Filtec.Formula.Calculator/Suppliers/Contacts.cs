using Filtec.Formula.Calculator.Properties;
using Filtec.Models;
using Library;
using Microsoft.IdentityModel.Tokens;
using Prices.Calculation;
using Prices.Calculation.Models;
using Prices.Calculation.Properties;

namespace Filtec.Formula.Calculator.Suppliers
{
    public partial class Contacts : BaseForm
    {
        public SupplierContact? SupplierContact { get; set; }
        public event EventHandler<SupplierContact> OnInformationChange;

        public Contacts()
        {
            InitializeComponent();
        }

        private void Contacts_Load(object sender, EventArgs e)
        {

            if (SupplierContact is not null)
            {
                txt_Name.Text = SupplierContact.Name;
                txt_Phone.Text = SupplierContact.Phone;
                txt_Email.Text = SupplierContact.Email;

                btn_Add.Text = PublicResources.Update;
                btn_Add.BackgroundColor = Color.Orange;
                btn_Add.Image = Resources.edit_icon;
            }
        }

        private void BtnAddClick(object sender, EventArgs e)
        {
            var valid = true;
            superValidator1.Clear();
            superValidator1.Validate(txt_Name,  PublicResources.Error_Name, ref valid);
            if (txt_Email.Text.IsNullOrEmpty() && txt_Phone.Text.IsNullOrEmpty())
            {
                superValidator1.Validate(txt_Email, "Ingrese un telefono or email.", ref valid);
                superValidator1.Validate(txt_Phone, "Ingrese un telefono or email.", ref valid);
            }

            if (!txt_Email.Text.IsNullOrEmpty())
            {
                superValidator1.ValidateEmail(txt_Email, "El correo no tiene el formato correcto.", ref valid);
            }

            if (valid)
            {
                var descuento = new SupplierContact
                {
                    Name = txt_Name.Text,
                    Phone = txt_Phone.Text,
                    Email = txt_Email.Text
                };

                OnInformationChange?.Invoke(this, descuento);

                if (SupplierContact is not null)
                {
                    MessageBox.Show(PublicResources.SuccessUpdate, PublicResources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    var result = MessageBox.Show(PublicResources.AddAnotherOne, PublicResources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        txt_Email.Text= txt_Phone.Text= txt_Name.Text = "";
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
