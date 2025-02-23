using Data.Interface;
using Filtec.Services.Interface;
using Library;
using Prices.Calculation;
using Prices.Calculation.Helpers;
using Prices.Calculation.Properties;

namespace Filtec.Formula.Calculator.Suppliers
{
    public partial class Supplier : BaseForm
    {
        private readonly ISuppliersServices _suppliersServices;
        private readonly ISearchTagsHandler _searchTagsHandler;
        public event EventHandler<Models.Supplier> OnInformationChange;
        public Models.Supplier? Item { get; set; }
        private SortableBindingList<Models.SupplierContact> _dataSourceSuppliers;

        public Supplier(ISuppliersServices suppliersServices, ISearchTagsHandler searchTagsHandler)
        {
            _suppliersServices = suppliersServices;
            _searchTagsHandler = searchTagsHandler;
            InitializeComponent();
            tags_list.SearchTagsHandler = searchTagsHandler;
        }

        private void Supplier_Load(object sender, EventArgs e)
        {
            tags_list.SetAutoCompleteDataSource();
            if (Item is not null)
            {
                var supplier = Item;
                txt_Name.Text = supplier.Name;
                txt_Description.Text = supplier.Description;

                SetTimes(supplier.StartWorkingHours, numericUpDown_Desde, customNumericUpDown_Desde, comboBox_Desde);
                SetTimes(supplier.EndWorkingHours, numericUpDown_Hasta, customNumericUpDown_Hasta, comboBox_Hasta);

                btn_Add.Text = PublicResources.Update;
                btn_Add.BackgroundColor = Color.Orange; 
                btn_Add.Image = Properties.Resources.edit_icon;

                var tags = _searchTagsHandler.GetList(Item.SearchTagsIds);
                tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

                if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
                {
                    tags_list.Text += tags_list.Delimiter;
                }

                _dataSourceSuppliers = new SortableBindingList<Models.SupplierContact>(Item.SupplierContact);
            }
            else
            {
                _dataSourceSuppliers = new SortableBindingList<Models.SupplierContact>();
            }

            dgw_Contacts.DataSource = _dataSourceSuppliers;
            btn_BorrarSupplierContact.Enabled = btn_ActualizarSupplierContact.Enabled = _dataSourceSuppliers.Any();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var valid = true;
            superValidator1.Clear();
            superValidator1.Validate(txt_Name, PublicResources.Error_Name, ref valid);

            if (valid)
            {
                var model = new Models.Supplier
                {
                    Id = Item?.Id ?? Guid.Empty,
                    Name = txt_Name.Text,
                    Description = txt_Description.Text,
                    StartWorkingHours = GetTimeSpan(numericUpDown_Desde, customNumericUpDown_Desde, comboBox_Desde),
                    EndWorkingHours = GetTimeSpan(numericUpDown_Hasta, customNumericUpDown_Hasta, comboBox_Hasta),
                    SupplierContact = _dataSourceSuppliers.ToList(),
                    SearchTagsIds = tags_list.GetAllTagsIds(),
                    CreateDateTime = Item?.CreateDateTime ?? DateTime.UtcNow
                };

                if (Item is not null)
                {
                    var result = _suppliersServices.Update(model);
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
                    var result = _suppliersServices.Add(model);
                    if (result)
                    {
                        OnInformationChange?.Invoke(this, model);
                        var result2 = MessageBox.Show(PublicResources.AddAnotherOne, PublicResources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (result2 == DialogResult.Yes)
                        {
                            txt_Name.Text = "";
                            txt_Description.Text = "";
                            _dataSourceSuppliers.Clear();
                            tags_list.Clear();

                            SetTimes(new TimeSpan(8, 0, 0), numericUpDown_Desde, customNumericUpDown_Desde, comboBox_Desde);
                            SetTimes(new TimeSpan(17, 0, 0), numericUpDown_Hasta, customNumericUpDown_Hasta, comboBox_Hasta);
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

        private TimeSpan GetTimeSpan(NumericUpDown hour, NumericUpDown minutes, ComboBox time)
        {
            var timeSpan = new TimeSpan((time.SelectedItem == "AM" ? 0 : 12) + (int)hour.Value, (int)minutes.Value, 0);
            return timeSpan;
        }

        private void SetTimes(TimeSpan timeSpan, NumericUpDown hour, NumericUpDown minutes, ComboBox time)
        {
            var hours = timeSpan.Hours;
            var period = hours >= 12 ? "PM" : "AM";
            hours = (hours % 12 == 0) ? 12 : hours % 12;

            hour.Value = hours;
            minutes.Value = timeSpan.Minutes;
            time.SelectedItem = period;
        }

        private void btn_AgregarSupplierContact_Click(object sender, EventArgs e)
        {
            var form = new Contacts();
            form.OnInformationChange += (o, item) =>
            {
                _dataSourceSuppliers.Add(item);
                btn_ActualizarSupplierContact.Enabled = btn_BorrarSupplierContact.Enabled = true;
            };
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void btn_ActualizarSupplierContact_Click(object sender, EventArgs e)
        {
            var selectedRow = dgw_Contacts.CurrentRow;
            if (selectedRow is not null)
            {
                var rowIndex = selectedRow.Index;

                var form = new Contacts();
                var result = _dataSourceSuppliers[rowIndex];
                form.SupplierContact = result;

                form.OnInformationChange += (o, item) =>
                {
                    item.IsUpdate = Item is not null;
                    _dataSourceSuppliers[rowIndex] = item;
                };

                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
        }

        private void btn_BorrarSupplierContact_Click(object sender, EventArgs e)
        {
            var selectedRow = dgw_Contacts.CurrentRow;
            if (selectedRow is not null)
            {
                var rowIndex = selectedRow.Index;
                _dataSourceSuppliers.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show(PublicResources.SelectRowForDelete);
            }

            btn_BorrarSupplierContact.Enabled = btn_ActualizarSupplierContact.Enabled = _dataSourceSuppliers.Any();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}