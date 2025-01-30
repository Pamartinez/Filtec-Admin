using CustomControllers.WindowsForm;

namespace Prices.Calculation.Materials
{
    partial class Material
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Material));
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButton();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButton();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            txt_Price = new NumericTextBox();
            label5 = new Label();
            txt_Amount = new NumericTextBox();
            label4 = new Label();
            cb_Units = new ComboBox();
            label3 = new Label();
            cb_Type = new ComboBox();
            label2 = new Label();
            txt_Name = new TextBox();
            label6 = new Label();
            tabPage2 = new TabPage();
            tags_list = new CustomRadAutoCompleteBox();
            imageList1 = new ImageList(components);
            errorProvider1 = new ErrorProvider(components);
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tags_list.BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btn_Add
            // 
            resources.ApplyResources(btn_Add, "btn_Add");
            btn_Add.BackColor = SystemColors.Highlight;
            btn_Add.BackgroundColor = SystemColors.Highlight;
            btn_Add.BorderColor = Color.PaleVioletRed;
            btn_Add.BorderRadius = 10;
            btn_Add.BorderSize = 0;
            errorProvider1.SetError(btn_Add, resources.GetString("btn_Add.Error"));
            btn_Add.ForeColor = Color.White;
            errorProvider1.SetIconAlignment(btn_Add, (ErrorIconAlignment)resources.GetObject("btn_Add.IconAlignment"));
            errorProvider1.SetIconPadding(btn_Add, (int)resources.GetObject("btn_Add.IconPadding"));
            btn_Add.Image = Properties.Resources.save_icon;
            btn_Add.Name = "btn_Add";
            btn_Add.TabStop = false;
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btnSalvar_Click;
            // 
            // btn_Close
            // 
            resources.ApplyResources(btn_Close, "btn_Close");
            btn_Close.BackColor = Color.Firebrick;
            btn_Close.BackgroundColor = Color.Firebrick;
            btn_Close.BorderColor = Color.PaleVioletRed;
            btn_Close.BorderRadius = 10;
            btn_Close.BorderSize = 0;
            errorProvider1.SetError(btn_Close, resources.GetString("btn_Close.Error"));
            btn_Close.ForeColor = Color.White;
            errorProvider1.SetIconAlignment(btn_Close, (ErrorIconAlignment)resources.GetObject("btn_Close.IconAlignment"));
            errorProvider1.SetIconPadding(btn_Close, (int)resources.GetObject("btn_Close.IconPadding"));
            btn_Close.Image = Properties.Resources.exit_icon;
            btn_Close.Name = "btn_Close";
            btn_Close.TabStop = false;
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            btn_Close.Click += btn_Close_Click;
            // 
            // tabControl1
            // 
            resources.ApplyResources(tabControl1, "tabControl1");
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            errorProvider1.SetError(tabControl1, resources.GetString("tabControl1.Error"));
            errorProvider1.SetIconAlignment(tabControl1, (ErrorIconAlignment)resources.GetObject("tabControl1.IconAlignment"));
            errorProvider1.SetIconPadding(tabControl1, (int)resources.GetObject("tabControl1.IconPadding"));
            tabControl1.ImageList = imageList1;
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            resources.ApplyResources(tabPage1, "tabPage1");
            tabPage1.Controls.Add(txt_Price);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(txt_Amount);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(btn_Close);
            tabPage1.Controls.Add(cb_Units);
            tabPage1.Controls.Add(btn_Add);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(cb_Type);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(txt_Name);
            tabPage1.Controls.Add(label6);
            errorProvider1.SetError(tabPage1, resources.GetString("tabPage1.Error"));
            errorProvider1.SetIconAlignment(tabPage1, (ErrorIconAlignment)resources.GetObject("tabPage1.IconAlignment"));
            errorProvider1.SetIconPadding(tabPage1, (int)resources.GetObject("tabPage1.IconPadding"));
            tabPage1.Name = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // txt_Price
            // 
            resources.ApplyResources(txt_Price, "txt_Price");
            txt_Price.DecimalPlaces = 0;
            errorProvider1.SetError(txt_Price, resources.GetString("txt_Price.Error"));
            errorProvider1.SetIconAlignment(txt_Price, (ErrorIconAlignment)resources.GetObject("txt_Price.IconAlignment"));
            errorProvider1.SetIconPadding(txt_Price, (int)resources.GetObject("txt_Price.IconPadding"));
            txt_Price.Name = "txt_Price";
            txt_Price.TabStop = false;
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            errorProvider1.SetError(label5, resources.GetString("label5.Error"));
            errorProvider1.SetIconAlignment(label5, (ErrorIconAlignment)resources.GetObject("label5.IconAlignment"));
            errorProvider1.SetIconPadding(label5, (int)resources.GetObject("label5.IconPadding"));
            label5.Name = "label5";
            // 
            // txt_Amount
            // 
            resources.ApplyResources(txt_Amount, "txt_Amount");
            txt_Amount.DecimalPlaces = 0;
            errorProvider1.SetError(txt_Amount, resources.GetString("txt_Amount.Error"));
            errorProvider1.SetIconAlignment(txt_Amount, (ErrorIconAlignment)resources.GetObject("txt_Amount.IconAlignment"));
            errorProvider1.SetIconPadding(txt_Amount, (int)resources.GetObject("txt_Amount.IconPadding"));
            txt_Amount.Name = "txt_Amount";
            txt_Amount.TabStop = false;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            errorProvider1.SetError(label4, resources.GetString("label4.Error"));
            errorProvider1.SetIconAlignment(label4, (ErrorIconAlignment)resources.GetObject("label4.IconAlignment"));
            errorProvider1.SetIconPadding(label4, (int)resources.GetObject("label4.IconPadding"));
            label4.Name = "label4";
            // 
            // cb_Units
            // 
            resources.ApplyResources(cb_Units, "cb_Units");
            cb_Units.DisplayMember = "Value";
            errorProvider1.SetError(cb_Units, resources.GetString("cb_Units.Error"));
            cb_Units.FormattingEnabled = true;
            errorProvider1.SetIconAlignment(cb_Units, (ErrorIconAlignment)resources.GetObject("cb_Units.IconAlignment"));
            errorProvider1.SetIconPadding(cb_Units, (int)resources.GetObject("cb_Units.IconPadding"));
            cb_Units.Name = "cb_Units";
            cb_Units.TabStop = false;
            cb_Units.ValueMember = "Key";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            errorProvider1.SetError(label3, resources.GetString("label3.Error"));
            errorProvider1.SetIconAlignment(label3, (ErrorIconAlignment)resources.GetObject("label3.IconAlignment"));
            errorProvider1.SetIconPadding(label3, (int)resources.GetObject("label3.IconPadding"));
            label3.Name = "label3";
            // 
            // cb_Type
            // 
            resources.ApplyResources(cb_Type, "cb_Type");
            cb_Type.DisplayMember = "Value";
            errorProvider1.SetError(cb_Type, resources.GetString("cb_Type.Error"));
            cb_Type.FormattingEnabled = true;
            errorProvider1.SetIconAlignment(cb_Type, (ErrorIconAlignment)resources.GetObject("cb_Type.IconAlignment"));
            errorProvider1.SetIconPadding(cb_Type, (int)resources.GetObject("cb_Type.IconPadding"));
            cb_Type.Name = "cb_Type";
            cb_Type.TabStop = false;
            cb_Type.ValueMember = "Key";
            cb_Type.SelectedIndexChanged += cb_Type_SelectedIndexChanged;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            errorProvider1.SetError(label2, resources.GetString("label2.Error"));
            errorProvider1.SetIconAlignment(label2, (ErrorIconAlignment)resources.GetObject("label2.IconAlignment"));
            errorProvider1.SetIconPadding(label2, (int)resources.GetObject("label2.IconPadding"));
            label2.Name = "label2";
            // 
            // txt_Name
            // 
            resources.ApplyResources(txt_Name, "txt_Name");
            errorProvider1.SetError(txt_Name, resources.GetString("txt_Name.Error"));
            errorProvider1.SetIconAlignment(txt_Name, (ErrorIconAlignment)resources.GetObject("txt_Name.IconAlignment"));
            errorProvider1.SetIconPadding(txt_Name, (int)resources.GetObject("txt_Name.IconPadding"));
            txt_Name.Name = "txt_Name";
            txt_Name.TabStop = false;
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            errorProvider1.SetError(label6, resources.GetString("label6.Error"));
            errorProvider1.SetIconAlignment(label6, (ErrorIconAlignment)resources.GetObject("label6.IconAlignment"));
            errorProvider1.SetIconPadding(label6, (int)resources.GetObject("label6.IconPadding"));
            label6.Name = "label6";
            // 
            // tabPage2
            // 
            resources.ApplyResources(tabPage2, "tabPage2");
            tabPage2.Controls.Add(tags_list);
            errorProvider1.SetError(tabPage2, resources.GetString("tabPage2.Error"));
            errorProvider1.SetIconAlignment(tabPage2, (ErrorIconAlignment)resources.GetObject("tabPage2.IconAlignment"));
            errorProvider1.SetIconPadding(tabPage2, (int)resources.GetObject("tabPage2.IconPadding"));
            tabPage2.Name = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tags_list
            // 
            resources.ApplyResources(tags_list, "tags_list");
            tags_list.AutoCompleteOnly = false;
            tags_list.AutoCompleteSuggestMode = Telerik.WinControls.UI.SuggestMode.StartWiths;
            errorProvider1.SetError(tags_list, resources.GetString("tags_list.Error"));
            errorProvider1.SetIconAlignment(tags_list, (ErrorIconAlignment)resources.GetObject("tags_list.IconAlignment"));
            errorProvider1.SetIconPadding(tags_list, (int)resources.GetObject("tags_list.IconPadding"));
            tags_list.Multiline = true;
            tags_list.Name = "tags_list";
            tags_list.ShowClearButton = true;
            tags_list.TabStop = false;
            tags_list.ThemeName = "Fluent";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth8Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "information_icon.png");
            imageList1.Images.SetKeyName(1, "tags_icon.png");
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            resources.ApplyResources(errorProvider1, "errorProvider1");
            // 
            // Material
            // 
            resources.ApplyResources(this, "$this");
            Controls.Add(tabControl1);
            Name = "Material";
            Load += Material_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tags_list.EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        private CustomControllers.WindowsForm.Buttons.ImageButton btn_Add;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_Close;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private NumericTextBox txt_Price;
        private Label label5;
        private NumericTextBox txt_Amount;
        private Label label4;
        private ComboBox cb_Units;
        private Label label3;
        private ComboBox cb_Type;
        private Label label2;
        private TextBox txt_Name;
        private Label label6;
        private TabPage tabPage2;
        private ImageList imageList1;
        private ErrorProvider errorProvider1;
        private CustomRadAutoCompleteBox tags_list;
    }
}