using System.Resources;
using CustomControllers.WindowsForm;

namespace Filtec.Formula.Calculator.Materials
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
            btn_Add.BackColor = SystemColors.Highlight;
            btn_Add.BackgroundColor = SystemColors.Highlight;
            btn_Add.BorderColor = Color.PaleVioletRed;
            btn_Add.BorderRadius = 10;
            btn_Add.BorderSize = 0;
            btn_Add.FlatStyle = FlatStyle.Flat;
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Properties.Resources.save_icon;
            btn_Add.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Add.Location = new Point(146, 294);
            btn_Add.Margin = new Padding(6);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(12, 0, 0, 0);
            btn_Add.Size = new Size(261, 78);
            btn_Add.TabIndex = 8;
            btn_Add.TabStop = false;
            btn_Add.Text = "Salvar";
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
            btn_Close.FlatStyle = FlatStyle.Flat;
            btn_Close.ForeColor = Color.White;
            btn_Close.Image = Properties.Resources.exit_icon;
            btn_Close.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Close.Location = new Point(485, 294);
            btn_Close.Margin = new Padding(6);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(12, 0, 0, 0);
            btn_Close.Size = new Size(261, 78);
            btn_Close.TabIndex = 9;
            btn_Close.TabStop = false;
            btn_Close.Text = "Salir";
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            btn_Close.Click += btn_Close_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.ImageList = imageList1;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(803, 451);
            tabControl1.TabIndex = 14;
            // 
            // tabPage1
            // 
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
            tabPage1.ImageKey = "information_icon.png";
            tabPage1.Location = new Point(4, 55);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(795, 392);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Informacion";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // txt_Price
            // 
            txt_Price.DecimalPlaces = 0;
            txt_Price.Location = new Point(146, 233);
            txt_Price.Margin = new Padding(3, 5, 3, 5);
            txt_Price.Name = "txt_Price";
            txt_Price.Size = new Size(601, 39);
            txt_Price.TabIndex = 19;
            txt_Price.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(43, 236);
            label5.Name = "label5";
            label5.Size = new Size(84, 32);
            label5.TabIndex = 18;
            label5.Text = "Precio:";
            // 
            // txt_Amount
            // 
            txt_Amount.DecimalPlaces = 0;
            txt_Amount.Location = new Point(146, 181);
            txt_Amount.Margin = new Padding(3, 5, 3, 5);
            txt_Amount.Name = "txt_Amount";
            txt_Amount.Size = new Size(601, 39);
            txt_Amount.TabIndex = 17;
            txt_Amount.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 184);
            label4.Name = "label4";
            label4.Size = new Size(114, 32);
            label4.TabIndex = 16;
            label4.Text = "Cantidad:";
            // 
            // cb_Units
            // 
            cb_Units.DisplayMember = "Value";
            cb_Units.FormattingEnabled = true;
            cb_Units.Location = new Point(146, 131);
            cb_Units.Margin = new Padding(3, 5, 3, 5);
            cb_Units.Name = "cb_Units";
            cb_Units.Size = new Size(601, 40);
            cb_Units.TabIndex = 15;
            cb_Units.TabStop = false;
            cb_Units.ValueMember = "Key";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 136);
            label3.Name = "label3";
            label3.Size = new Size(100, 32);
            label3.TabIndex = 14;
            label3.Text = "Medida:";
            // 
            // cb_Type
            // 
            cb_Type.DisplayMember = "Value";
            cb_Type.FormattingEnabled = true;
            cb_Type.Location = new Point(146, 78);
            cb_Type.Margin = new Padding(3, 5, 3, 5);
            cb_Type.Name = "cb_Type";
            cb_Type.Size = new Size(601, 40);
            cb_Type.TabIndex = 13;
            cb_Type.TabStop = false;
            cb_Type.ValueMember = "Key";
            cb_Type.SelectedIndexChanged += cb_Type_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 79);
            label2.Name = "label2";
            label2.Size = new Size(66, 32);
            label2.TabIndex = 12;
            label2.Text = "Tipo:";
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(146, 26);
            txt_Name.Margin = new Padding(3, 5, 3, 5);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(601, 39);
            txt_Name.TabIndex = 11;
            txt_Name.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 29);
            label6.Name = "label6";
            label6.Size = new Size(107, 32);
            label6.TabIndex = 10;
            label6.Text = "Nombre:";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tags_list);
            tabPage2.ImageKey = "tags_icon.png";
            tabPage2.Location = new Point(4, 55);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(10, 11, 10, 11);
            tabPage2.Size = new Size(795, 392);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Etiquetas de busqueda";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tags_list
            // 
            tags_list.AutoCompleteOnly = false;
            tags_list.AutoCompleteSuggestMode = Telerik.WinControls.UI.SuggestMode.StartWiths;
            tags_list.Dock = DockStyle.Fill;
            tags_list.Location = new Point(10, 11);
            tags_list.Margin = new Padding(51955332, 51955332, 51955332, 51955332);
            tags_list.Multiline = true;
            tags_list.Name = "tags_list";
            tags_list.ShowClearButton = true;
            tags_list.Size = new Size(775, 370);
            tags_list.TabIndex = 0;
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
            // 
            // Material
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            ClientSize = new Size(803, 451);
            Controls.Add(tabControl1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Material";
            Text = "Material";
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