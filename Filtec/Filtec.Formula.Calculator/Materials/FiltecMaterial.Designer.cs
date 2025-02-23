using CustomControllers.WindowsForm.TextBoxs;
using Filtec.Formula.Calculator.Suppliers;

namespace Filtec.Formula.Calculator.Materials
{
    partial class FiltecMaterial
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FiltecMaterial));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgw_Suppliers = new CustomControllers.WindowsForm.DataGridView.CustomDataGridView();
            SuppliersName = new DataGridViewTextBoxColumn();
            Contatctos = new DataGridViewTextBoxColumn();
            groupBox4 = new GroupBox();
            btn_DetailsSuppliers = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_BorrarSuppliers = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_AgregarSuppliers = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            tabPage2 = new TabPage();
            tags_list = new Prices.Calculation.Controller.AutoCompleteBox();
            imageList1 = new ImageList(components);
            label5 = new Label();
            txt_Price = new NumericTextBox();
            txt_Amount = new NumericTextBox();
            label4 = new Label();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            cb_Units = new ComboBox();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            label3 = new Label();
            cb_Type = new ComboBox();
            label2 = new Label();
            txt_Name = new TextBox();
            label6 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Suppliers).BeginInit();
            groupBox4.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tags_list).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.ImageList = imageList1;
            tabControl1.Location = new Point(21, 327);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(961, 861);
            tabControl1.TabIndex = 15;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgw_Suppliers);
            tabPage1.Controls.Add(groupBox4);
            tabPage1.ImageKey = "Suppliers_48x48.png";
            tabPage1.Location = new Point(4, 55);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(953, 802);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Proveedores";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgw_Suppliers
            // 
            dgw_Suppliers.AllowUserToAddRows = false;
            dgw_Suppliers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Suppliers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgw_Suppliers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgw_Suppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Suppliers.Columns.AddRange(new DataGridViewColumn[] { SuppliersName, Contatctos });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle9.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgw_Suppliers.DefaultCellStyle = dataGridViewCellStyle9;
            dgw_Suppliers.EnableHeadersVisualStyles = false;
            dgw_Suppliers.Location = new Point(15, 181);
            dgw_Suppliers.MultiSelect = false;
            dgw_Suppliers.Name = "dgw_Suppliers";
            dgw_Suppliers.ReadOnly = true;
            dgw_Suppliers.RowHeadersWidth = 72;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Suppliers.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgw_Suppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Suppliers.Size = new Size(922, 603);
            dgw_Suppliers.TabIndex = 5;
            dgw_Suppliers.TabStop = false;
            // 
            // SuppliersName
            // 
            SuppliersName.DataPropertyName = "Name";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            SuppliersName.DefaultCellStyle = dataGridViewCellStyle8;
            SuppliersName.HeaderText = "Name";
            SuppliersName.MinimumWidth = 9;
            SuppliersName.Name = "SuppliersName";
            SuppliersName.ReadOnly = true;
            SuppliersName.Width = 117;
            // 
            // Contatctos
            // 
            Contatctos.DataPropertyName = "ContactsCount";
            Contatctos.HeaderText = "Contatctos";
            Contatctos.MinimumWidth = 8;
            Contatctos.Name = "Contatctos";
            Contatctos.ReadOnly = true;
            Contatctos.Width = 150;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_DetailsSuppliers);
            groupBox4.Controls.Add(btn_BorrarSuppliers);
            groupBox4.Controls.Add(btn_AgregarSuppliers);
            groupBox4.Location = new Point(15, 9);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(922, 153);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            // 
            // btn_DetailsSuppliers
            // 
            btn_DetailsSuppliers.BackColor = Color.OliveDrab;
            btn_DetailsSuppliers.BackgroundColor = Color.OliveDrab;
            btn_DetailsSuppliers.BorderColor = Color.PaleVioletRed;
            btn_DetailsSuppliers.BorderRadius = 10;
            btn_DetailsSuppliers.BorderSize = 0;
            btn_DetailsSuppliers.FlatStyle = FlatStyle.Flat;
            btn_DetailsSuppliers.ForeColor = Color.White;
            btn_DetailsSuppliers.Image = Properties.Resources.info;
            btn_DetailsSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btn_DetailsSuppliers.Location = new Point(606, 48);
            btn_DetailsSuppliers.Margin = new Padding(4);
            btn_DetailsSuppliers.Name = "btn_DetailsSuppliers";
            btn_DetailsSuppliers.Padding = new Padding(12, 0, 0, 0);
            btn_DetailsSuppliers.Size = new Size(261, 77);
            btn_DetailsSuppliers.TabIndex = 24;
            btn_DetailsSuppliers.TabStop = false;
            btn_DetailsSuppliers.Text = "Detalles";
            btn_DetailsSuppliers.TextColor = Color.White;
            btn_DetailsSuppliers.UseVisualStyleBackColor = false;
            btn_DetailsSuppliers.Click += btn_DetailsSuppliers_Click;
            // 
            // btn_BorrarSuppliers
            // 
            btn_BorrarSuppliers.BackColor = Color.OrangeRed;
            btn_BorrarSuppliers.BackgroundColor = Color.OrangeRed;
            btn_BorrarSuppliers.BorderColor = Color.PaleVioletRed;
            btn_BorrarSuppliers.BorderRadius = 10;
            btn_BorrarSuppliers.BorderSize = 0;
            btn_BorrarSuppliers.Enabled = false;
            btn_BorrarSuppliers.FlatStyle = FlatStyle.Flat;
            btn_BorrarSuppliers.ForeColor = Color.White;
            btn_BorrarSuppliers.Image = Properties.Resources.delete_icon;
            btn_BorrarSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btn_BorrarSuppliers.Location = new Point(316, 48);
            btn_BorrarSuppliers.Margin = new Padding(4);
            btn_BorrarSuppliers.Name = "btn_BorrarSuppliers";
            btn_BorrarSuppliers.Padding = new Padding(12, 0, 0, 0);
            btn_BorrarSuppliers.Size = new Size(261, 77);
            btn_BorrarSuppliers.TabIndex = 23;
            btn_BorrarSuppliers.TabStop = false;
            btn_BorrarSuppliers.Text = "Borrar";
            btn_BorrarSuppliers.TextColor = Color.White;
            btn_BorrarSuppliers.UseVisualStyleBackColor = false;
            btn_BorrarSuppliers.Click += btn_BorrarSuppliers_Click;
            // 
            // btn_AgregarSuppliers
            // 
            btn_AgregarSuppliers.BackColor = Color.DeepSkyBlue;
            btn_AgregarSuppliers.BackgroundColor = Color.DeepSkyBlue;
            btn_AgregarSuppliers.BorderColor = Color.PaleVioletRed;
            btn_AgregarSuppliers.BorderRadius = 10;
            btn_AgregarSuppliers.BorderSize = 0;
            btn_AgregarSuppliers.FlatStyle = FlatStyle.Flat;
            btn_AgregarSuppliers.ForeColor = Color.White;
            btn_AgregarSuppliers.Image = Properties.Resources.add_icon;
            btn_AgregarSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btn_AgregarSuppliers.Location = new Point(26, 48);
            btn_AgregarSuppliers.Margin = new Padding(4);
            btn_AgregarSuppliers.Name = "btn_AgregarSuppliers";
            btn_AgregarSuppliers.Padding = new Padding(12, 0, 0, 0);
            btn_AgregarSuppliers.Size = new Size(261, 77);
            btn_AgregarSuppliers.TabIndex = 21;
            btn_AgregarSuppliers.TabStop = false;
            btn_AgregarSuppliers.Text = "Agregar";
            btn_AgregarSuppliers.TextColor = Color.White;
            btn_AgregarSuppliers.UseVisualStyleBackColor = false;
            btn_AgregarSuppliers.Click += btn_AgregarDescuento_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tags_list);
            tabPage2.ImageKey = "search.png";
            tabPage2.Location = new Point(4, 55);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(10, 11, 10, 11);
            tabPage2.Size = new Size(953, 802);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Etiquetas de Busqueda";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tags_list
            // 
            tags_list.AutoCompleteDisplayMember = "Name";
            tags_list.AutoCompleteOnly = false;
            tags_list.AutoCompleteValueMember = "Id";
            tags_list.Dock = DockStyle.Fill;
            tags_list.Location = new Point(10, 11);
            tags_list.Margin = new Padding(0);
            tags_list.Multiline = true;
            tags_list.Name = "tags_list";
            tags_list.SearchTagsHandler = null;
            tags_list.ShowClearButton = true;
            tags_list.Size = new Size(933, 780);
            tags_list.TabIndex = 0;
            tags_list.TabStop = false;
            tags_list.ThemeName = "Fluent";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "search.png");
            imageList1.Images.SetKeyName(1, "Suppliers_48x48.png");
            // 
            // label5
            // 
            label5.ImeMode = ImeMode.NoControl;
            label5.Location = new Point(44, 224);
            label5.Name = "label5";
            label5.Size = new Size(91, 32);
            label5.TabIndex = 18;
            label5.Text = "Precio:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_Price
            // 
            txt_Price.DecimalPlaces = 0;
            txt_Price.Location = new Point(147, 221);
            txt_Price.Margin = new Padding(3, 5, 3, 5);
            txt_Price.Name = "txt_Price";
            txt_Price.Size = new Size(301, 39);
            txt_Price.TabIndex = 19;
            txt_Price.TabStop = false;
            // 
            // txt_Amount
            // 
            txt_Amount.DecimalPlaces = 0;
            txt_Amount.Location = new Point(147, 169);
            txt_Amount.Margin = new Padding(3, 5, 3, 5);
            txt_Amount.Name = "txt_Amount";
            txt_Amount.Size = new Size(301, 39);
            txt_Amount.TabIndex = 17;
            txt_Amount.TabStop = false;
            // 
            // label4
            // 
            label4.ImeMode = ImeMode.NoControl;
            label4.Location = new Point(17, 172);
            label4.Name = "label4";
            label4.Size = new Size(118, 32);
            label4.TabIndex = 16;
            label4.Text = "Cantidad:";
            label4.TextAlign = ContentAlignment.MiddleRight;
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
            btn_Close.ImeMode = ImeMode.NoControl;
            btn_Close.Location = new Point(536, 169);
            btn_Close.Margin = new Padding(6);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(12, 0, 0, 0);
            btn_Close.Size = new Size(261, 78);
            btn_Close.TabIndex = 9;
            btn_Close.TabStop = false;
            btn_Close.Text = "Cancelar";
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            // 
            // cb_Units
            // 
            cb_Units.DisplayMember = "Value";
            cb_Units.FormattingEnabled = true;
            cb_Units.Location = new Point(147, 119);
            cb_Units.Margin = new Padding(3, 5, 3, 5);
            cb_Units.Name = "cb_Units";
            cb_Units.Size = new Size(301, 40);
            cb_Units.TabIndex = 15;
            cb_Units.TabStop = false;
            cb_Units.ValueMember = "Key";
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
            btn_Add.ImeMode = ImeMode.NoControl;
            btn_Add.Location = new Point(536, 78);
            btn_Add.Margin = new Padding(6);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(12, 0, 0, 0);
            btn_Add.Size = new Size(261, 78);
            btn_Add.TabIndex = 8;
            btn_Add.TabStop = false;
            btn_Add.Text = "Salvar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_Add_Click;
            // 
            // label3
            // 
            label3.ImeMode = ImeMode.NoControl;
            label3.Location = new Point(30, 124);
            label3.Name = "label3";
            label3.Size = new Size(111, 32);
            label3.TabIndex = 14;
            label3.Text = "Medida:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cb_Type
            // 
            cb_Type.DisplayMember = "Value";
            cb_Type.FormattingEnabled = true;
            cb_Type.Location = new Point(147, 66);
            cb_Type.Margin = new Padding(3, 5, 3, 5);
            cb_Type.Name = "cb_Type";
            cb_Type.Size = new Size(301, 40);
            cb_Type.TabIndex = 13;
            cb_Type.TabStop = false;
            cb_Type.ValueMember = "Key";
            cb_Type.SelectedIndexChanged += cb_Type_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.ImeMode = ImeMode.NoControl;
            label2.Location = new Point(30, 67);
            label2.Name = "label2";
            label2.Size = new Size(105, 32);
            label2.TabIndex = 12;
            label2.Text = "Tipo:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(147, 14);
            txt_Name.Margin = new Padding(3, 5, 3, 5);
            txt_Name.MaxLength = 255;
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(650, 39);
            txt_Name.TabIndex = 11;
            txt_Name.TabStop = false;
            // 
            // label6
            // 
            label6.ImageAlign = ContentAlignment.MiddleRight;
            label6.ImeMode = ImeMode.NoControl;
            label6.Location = new Point(23, 17);
            label6.Name = "label6";
            label6.Size = new Size(112, 32);
            label6.TabIndex = 10;
            label6.Text = "Nombre:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txt_Price);
            panel1.Controls.Add(txt_Name);
            panel1.Controls.Add(txt_Amount);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cb_Type);
            panel1.Controls.Add(btn_Close);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(cb_Units);
            panel1.Controls.Add(btn_Add);
            panel1.Location = new Point(21, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(848, 280);
            panel1.TabIndex = 16;
            // 
            // FiltecMaterial
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(999, 1210);
            Controls.Add(panel1);
            Controls.Add(tabControl1);
            Margin = new Padding(5);
            Name = "FiltecMaterial";
            Text = "Material";
            Load += FiltecMaterial_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Suppliers).EndInit();
            groupBox4.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tags_list).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn Contatctos;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private Label label5;
        private NumericTextBox txt_Price;
        private NumericTextBox txt_Amount;
        private Label label4;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private ComboBox cb_Units;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private Label label3;
        private ComboBox cb_Type;
        private Label label2;
        private TextBox txt_Name;
        private Label label6;
        private TabPage tabPage2;
        private Prices.Calculation.Controller.AutoCompleteBox tags_list;
        private Panel panel1;
        private ImageList imageList1;
        private CustomControllers.WindowsForm.DataGridView.CustomDataGridView dgw_Suppliers;
        private GroupBox groupBox4;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_BorrarSuppliers;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_AgregarSuppliers;
        private DataGridViewTextBoxColumn SuppliersName;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_DetailsSuppliers;
    }
}