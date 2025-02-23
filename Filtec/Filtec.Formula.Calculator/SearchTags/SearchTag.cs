using Filtec.Formula.Calculator.Properties;
using Prices.Calculation;
using Services.Interface;

namespace Filtec.Formula.Calculator.SearchTags
{
    public partial class SearchTag : BaseForm
    {
        public event EventHandler<Prices.Calculation.Models.SearchTag> OnInformationChange;
        private readonly ISearchTagsServices _searchTagsServices;
        public Prices.Calculation.Models.SearchTag? SearchTagItem { get; internal set; }

        public SearchTag(ISearchTagsServices searchTagsServices)
        {
            this._searchTagsServices = searchTagsServices;
            InitializeComponent();
        }

        private void SearchTag_Load(object sender, EventArgs e)
        {
            if (SearchTagItem is not null)
            {
                txt_Name.Text = SearchTagItem.Name;
                btn_Add.Text = Properties.Resources.Update;
                btn_Add.BackgroundColor = Color.Orange;
                btn_Add.Image = Resources.edit_icon;
            }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            var valid = true;
            superValidator1.Clear();
            superValidator1.Validate(txt_Name, Resources.Error_Name, ref valid);

            if (valid)
            {
                var model = new Prices.Calculation.Models.SearchTag
                {
                    Id = SearchTagItem?.Id ?? Guid.Empty,
                    Name = txt_Name.Text,
                    CreateDateTime = SearchTagItem?.CreateDateTime ?? DateTime.UtcNow
                };

                if (SearchTagItem is not null)
                {
                    _searchTagsServices.Update(model);
                    OnInformationChange?.Invoke(this, model);
                    MessageBox.Show(Resources.SuccessUpdate, Resources.Confirmation, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    _searchTagsServices.Add(model);
                    OnInformationChange?.Invoke(this, model);
                    var result = MessageBox.Show(Resources.AddAnotherOne, Resources.Confirmation, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        txt_Name.Text = "";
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
