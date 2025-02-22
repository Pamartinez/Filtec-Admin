using CustomControllers.WindowsForm.TextBoxs;
using Prices.Calculation.Controller;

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
            if (disposing && (components is not null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Material));
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label5 = new Label();
            txt_Price = new NumericTextBox();
            txt_Amount = new NumericTextBox();
            label4 = new Label();
            cb_Units = new ComboBox();
            label3 = new Label();
            cb_Type = new ComboBox();
            label2 = new Label();
            txt_Name = new TextBox();
            label6 = new Label();
            tabPage2 = new TabPage();
            tags_list = new AutoCompleteBox();
            imageList1 = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tags_list).BeginInit();
            SuspendLayout();
            // 
            // btn_Add
            // 
            btn_Add.BackColor = SystemColors.Highlight;
            btn_Add.BackgroundColor = SystemColors.Highlight;
            btn_Add.BorderColor = Color.PaleVioletRed;
            btn_Add.BorderRadius = 10;
            btn_Add.BorderSize = 0;
            resources.ApplyResources(btn_Add, "btn_Add");
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Properties.Resources.save_icon;
            btn_Add.Name = "btn_Add";
            btn_Add.TabStop = false;
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btnSalvar_Click;
            // 
            // btn_Close
            // 
            btn_Close.BackColor = Color.Firebrick;
            btn_Close.BackgroundColor = Color.Firebrick;
            btn_Close.BorderColor = Color.PaleVioletRed;
            btn_Close.BorderRadius = 10;
            btn_Close.BorderSize = 0;
            resources.ApplyResources(btn_Close, "btn_Close");
            btn_Close.ForeColor = Color.White;
            btn_Close.Image = Properties.Resources.exit_icon;
            btn_Close.Name = "btn_Close";
            btn_Close.TabStop = false;
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            btn_Close.Click += btn_Close_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            resources.ApplyResources(tabControl1, "tabControl1");
            tabControl1.ImageList = imageList1;
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(txt_Price);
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
            resources.ApplyResources(tabPage1, "tabPage1");
            tabPage1.Name = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            // 
            // txt_Price
            // 
            txt_Price.DecimalPlaces = 0;
            resources.ApplyResources(txt_Price, "txt_Price");
            txt_Price.Name = "txt_Price";
            txt_Price.TabStop = false;
            // 
            // txt_Amount
            // 
            txt_Amount.DecimalPlaces = 0;
            resources.ApplyResources(txt_Amount, "txt_Amount");
            txt_Amount.Name = "txt_Amount";
            txt_Amount.TabStop = false;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // cb_Units
            // 
            cb_Units.DisplayMember = "Value";
            cb_Units.FormattingEnabled = true;
            resources.ApplyResources(cb_Units, "cb_Units");
            cb_Units.Name = "cb_Units";
            cb_Units.TabStop = false;
            cb_Units.ValueMember = "Key";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // cb_Type
            // 
            cb_Type.DisplayMember = "Value";
            cb_Type.FormattingEnabled = true;
            resources.ApplyResources(cb_Type, "cb_Type");
            cb_Type.Name = "cb_Type";
            cb_Type.TabStop = false;
            cb_Type.ValueMember = "Key";
            cb_Type.SelectedIndexChanged += cb_Type_SelectedIndexChanged;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // txt_Name
            // 
            resources.ApplyResources(txt_Name, "txt_Name");
            txt_Name.Name = "txt_Name";
            txt_Name.TabStop = false;
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tags_list);
            resources.ApplyResources(tabPage2, "tabPage2");
            tabPage2.Name = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tags_list
            // 
            tags_list.AutoCompleteDisplayMember = "Name";
            tags_list.AutoCompleteOnly = false;
            tags_list.AutoCompleteValueMember = "Id";
            resources.ApplyResources(tags_list, "tags_list");
            tags_list.Multiline = true;
            tags_list.Name = "tags_list";
            tags_list.SearchTagsHandler = null;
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
            // Material
            // 
            resources.ApplyResources(this, "$this");
            Controls.Add(tabControl1);
            Name = "Material";
            Load += Material_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tags_list).EndInit();
            ResumeLayout(false);
        }

        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private TabControl tabControl1;
        private TabPage tabPage1;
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
        private AutoCompleteBox tags_list;
        private NumericTextBox txt_Price;
    }
}