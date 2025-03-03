using Filtec.Formula.Calculator.Properties;
using Filtec.Services.Interface;
using Library;
using System.Globalization;
using System.Windows.Forms;

namespace Filtec.Formula.Calculator.Suppliers;

public partial class Supplier : BaseForm
{
    private readonly ISuppliersServices _suppliersServices;
    private readonly ISearchTagsServices searchTagsServices;
    public event EventHandler<Models.Supplier> OnInformationChange;
    public Models.Supplier? Item { get; set; }
    private SortableBindingList<Models.SupplierContact> _dataSourceSuppliers;

    public Supplier(ISuppliersServices suppliersServices, ISearchTagsServices searchTagsServices)
    {
        InitializeComponent();
        _suppliersServices = suppliersServices;
        this.searchTagsServices = searchTagsServices;
        tags_list.SearchTagsServices = searchTagsServices;
    }

    private void Supplier_Load(object sender, EventArgs e)
    {
        tags_list.SetAutoCompleteDataSource();


        dasy_OfWeek.DisplayMember = "Name";
        dasy_OfWeek.ValueMember = "Id";


        if (Item is not null)
        {
            var supplier = Item;
            txt_Name.Text = supplier.Name;
            txt_Description.Text = supplier.Description;

            SetTimes(supplier.StartWorkingHours, dtp_StartWrokingHours);
            SetTimes(supplier.EndWorkingHours, dtp_EndWorkingHours);

            btn_Add.Text = Resources.Update;
            btn_Add.BackgroundColor = Color.Orange;
            btn_Add.Image = Resources.edit_icon;

            var tags = searchTagsServices.GetList(Item.SearchTagsIds);
            tags_list.Text = string.Join(tags_list.Delimiter.ToString(), tags.Select(p => p.Name));

            if (tags_list.Text.IsNotNullOrWhiteSpaceOrEmpty())
            {
                tags_list.Text += tags_list.Delimiter;
            }

            _dataSourceSuppliers = new SortableBindingList<Models.SupplierContact>(Item.SupplierContact);
            SetWorkingDays(Item.DaysOfWeek.Split(',').Select(d => (DayOfWeek)Enum.Parse(typeof(DayOfWeek), d)).ToList());
        }
        else
        {
            SetTimes(new TimeSpan(8, 0, 0), dtp_StartWrokingHours);
            SetTimes(new TimeSpan(17, 0, 0), dtp_EndWorkingHours);
            _dataSourceSuppliers = new SortableBindingList<Models.SupplierContact>();
            SetWorkingDays([DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday]);
        }
        
        dgw_Contacts.DataSource = _dataSourceSuppliers;
        btn_BorrarSupplierContact.Enabled = btn_ActualizarSupplierContact.Enabled = _dataSourceSuppliers.Any();
    }

    private void SetWorkingDays(List<DayOfWeek> dayOfWeeks)
    {
        foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
        {
            var dayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(day));
            dasy_OfWeek.Items.Add(new
            {
                Name = dayName,
                Id = day
            }, dayOfWeeks.Contains(day));
        }
    }

    private void btn_Add_Click(object sender, EventArgs e)
    {
        var valid = true;
        superValidator1.Clear();
        superValidator1.Validate(txt_Name, Resources.Error_Name, ref valid);
        superValidator1.Validate(dasy_OfWeek,1,"Ingrese los dias de la semana.", ref valid);

        if (valid)
        {
            var selectedDays = dasy_OfWeek.CheckedItems.OfType<dynamic>().Select(itemData => itemData.Id).Select(day => (DayOfWeek)day).ToList();
            var model = new Models.Supplier
            {
                Id = Item?.Id ?? Guid.Empty,
                Name = txt_Name.Text,
                Description = txt_Description.Text,
                StartWorkingHours = GetTimeSpan(dtp_StartWrokingHours),
                EndWorkingHours = GetTimeSpan(dtp_EndWorkingHours),
                SupplierContact = _dataSourceSuppliers.ToList(),
                SearchTagsIds = tags_list.GetAllTagsIds(),
                CreateDateTime = Item?.CreateDateTime ?? DateTime.UtcNow,
                DaysOfWeek = string.Join(',', selectedDays)
            };
       
            if (Item is not null)
            {
                var result = _suppliersServices.Update(model);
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
                var result = _suppliersServices.Add(model);
                if (result)
                {
                    OnInformationChange?.Invoke(this, model);
                    var result2 = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result2 == DialogResult.Yes)
                    {
                        txt_Name.Text = "";
                        txt_Description.Text = "";
                        _dataSourceSuppliers.Clear();
                        tags_list.Clear();

                        SetTimes(new TimeSpan(8, 0, 0), dtp_StartWrokingHours);
                        SetTimes(new TimeSpan(17, 0, 0), dtp_EndWorkingHours);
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

 
    private TimeSpan GetTimeSpan(DateTimePicker dateTimePicker)
    {
        var timeSpan = dateTimePicker.Value.TimeOfDay;
        return timeSpan;
    }

    private void SetTimes(TimeSpan timeSpan, DateTimePicker dateTimePicker)
    {

        dateTimePicker.Value = DateTime.Today.Add(timeSpan);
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
            MessageBox.Show(Resources.SelectRowForDelete);
        }

        btn_BorrarSupplierContact.Enabled = btn_ActualizarSupplierContact.Enabled = _dataSourceSuppliers.Any();
    }

    private void btn_Close_Click(object sender, EventArgs e)
    {
        Close();
    }
}