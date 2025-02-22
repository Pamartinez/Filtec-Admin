namespace Filtec.Formula.Calculator.Suppliers
{
    partial class Supplier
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Supplier));
            panel1 = new Panel();
            comboBox_Hasta = new ComboBox();
            comboBox_Desde = new ComboBox();
            label7 = new Label();
            label1 = new Label();
            customNumericUpDown_Hasta = new CustomControllers.WindowsForm.CustomNumericUpDown.CustomNumericUpDown();
            customNumericUpDown_Desde = new CustomControllers.WindowsForm.CustomNumericUpDown.CustomNumericUpDown();
            numericUpDown_Hasta = new NumericUpDown();
            numericUpDown_Desde = new NumericUpDown();
            label6 = new Label();
            txt_Name = new TextBox();
            txt_Description = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgw_Suppliers = new CustomControllers.WindowsForm.DataGridView.CustomDataGridView();
            SuppliersName = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            CreateDateTime = new CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn();
            UpdateDateTime = new CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn();
            groupBox4 = new GroupBox();
            btn_BorrarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_ActualizarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_AgregarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            tabPage2 = new TabPage();
            tags_list = new Prices.Calculation.Controller.AutoCompleteBox();
            imageList1 = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)customNumericUpDown_Hasta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)customNumericUpDown_Desde).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Hasta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Desde).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Suppliers).BeginInit();
            groupBox4.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tags_list).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(comboBox_Hasta);
            panel1.Controls.Add(comboBox_Desde);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(customNumericUpDown_Hasta);
            panel1.Controls.Add(customNumericUpDown_Desde);
            panel1.Controls.Add(numericUpDown_Hasta);
            panel1.Controls.Add(numericUpDown_Desde);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txt_Name);
            panel1.Controls.Add(txt_Description);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(26, 17);
            panel1.Name = "panel1";
            panel1.Size = new Size(848, 318);
            panel1.TabIndex = 18;
            // 
            // comboBox_Hasta
            // 
            comboBox_Hasta.FormattingEnabled = true;
            comboBox_Hasta.Items.AddRange(new object[] { "AM", "PM" });
            comboBox_Hasta.Location = new Point(395, 110);
            comboBox_Hasta.Name = "comboBox_Hasta";
            comboBox_Hasta.Size = new Size(92, 40);
            comboBox_Hasta.TabIndex = 23;
            comboBox_Hasta.Text = "PM";
            // 
            // comboBox_Desde
            // 
            comboBox_Desde.FormattingEnabled = true;
            comboBox_Desde.Items.AddRange(new object[] { "AM", "PM" });
            comboBox_Desde.Location = new Point(395, 59);
            comboBox_Desde.Name = "comboBox_Desde";
            comboBox_Desde.Size = new Size(92, 40);
            comboBox_Desde.TabIndex = 23;
            comboBox_Desde.Text = "AM";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(267, 115);
            label7.Name = "label7";
            label7.Size = new Size(19, 32);
            label7.TabIndex = 22;
            label7.Text = ":";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(267, 63);
            label1.Name = "label1";
            label1.Size = new Size(19, 32);
            label1.TabIndex = 22;
            label1.Text = ":";
            // 
            // customNumericUpDown_Hasta
            // 
            customNumericUpDown_Hasta.DigitCount = 2;
            customNumericUpDown_Hasta.Location = new Point(294, 111);
            customNumericUpDown_Hasta.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            customNumericUpDown_Hasta.Name = "customNumericUpDown_Hasta";
            customNumericUpDown_Hasta.Size = new Size(77, 39);
            customNumericUpDown_Hasta.TabIndex = 21;
            // 
            // customNumericUpDown_Desde
            // 
            customNumericUpDown_Desde.DigitCount = 2;
            customNumericUpDown_Desde.Location = new Point(294, 60);
            customNumericUpDown_Desde.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            customNumericUpDown_Desde.Name = "customNumericUpDown_Desde";
            customNumericUpDown_Desde.Size = new Size(77, 39);
            customNumericUpDown_Desde.TabIndex = 21;
            // 
            // numericUpDown_Hasta
            // 
            numericUpDown_Hasta.Location = new Point(184, 111);
            numericUpDown_Hasta.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numericUpDown_Hasta.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_Hasta.Name = "numericUpDown_Hasta";
            numericUpDown_Hasta.Size = new Size(77, 39);
            numericUpDown_Hasta.TabIndex = 20;
            numericUpDown_Hasta.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // numericUpDown_Desde
            // 
            numericUpDown_Desde.Location = new Point(184, 60);
            numericUpDown_Desde.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numericUpDown_Desde.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_Desde.Name = "numericUpDown_Desde";
            numericUpDown_Desde.Size = new Size(77, 39);
            numericUpDown_Desde.TabIndex = 20;
            numericUpDown_Desde.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // label6
            // 
            label6.ImageAlign = ContentAlignment.MiddleRight;
            label6.ImeMode = ImeMode.NoControl;
            label6.Location = new Point(66, 14);
            label6.Name = "label6";
            label6.Size = new Size(112, 32);
            label6.TabIndex = 10;
            label6.Text = "Nombre:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(184, 11);
            txt_Name.Margin = new Padding(3, 5, 3, 5);
            txt_Name.MaxLength = 255;
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(488, 39);
            txt_Name.TabIndex = 11;
            txt_Name.TabStop = false;
            // 
            // txt_Description
            // 
            txt_Description.Location = new Point(184, 161);
            txt_Description.Margin = new Padding(3, 5, 3, 5);
            txt_Description.MaxLength = 2000;
            txt_Description.Multiline = true;
            txt_Description.Name = "txt_Description";
            txt_Description.Size = new Size(625, 146);
            txt_Description.TabIndex = 17;
            txt_Description.TabStop = false;
            // 
            // label3
            // 
            label3.ImeMode = ImeMode.NoControl;
            label3.Location = new Point(73, 114);
            label3.Name = "label3";
            label3.Size = new Size(105, 32);
            label3.TabIndex = 12;
            label3.Text = "Hasta:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.ImeMode = ImeMode.NoControl;
            label2.Location = new Point(73, 63);
            label2.Name = "label2";
            label2.Size = new Size(105, 32);
            label2.TabIndex = 12;
            label2.Text = "De:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.ImeMode = ImeMode.NoControl;
            label4.Location = new Point(4, 218);
            label4.Name = "label4";
            label4.Size = new Size(175, 32);
            label4.TabIndex = 16;
            label4.Text = "Descripción:";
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
            btn_Close.Location = new Point(914, 128);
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
            btn_Add.Location = new Point(914, 28);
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
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.ImageList = imageList1;
            tabControl1.Location = new Point(26, 341);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1511, 861);
            tabControl1.TabIndex = 17;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgw_Suppliers);
            tabPage1.Controls.Add(groupBox4);
            tabPage1.ImageKey = "communicate.png";
            tabPage1.Location = new Point(4, 55);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1503, 802);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Contactos";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgw_Suppliers
            // 
            dgw_Suppliers.AllowUserToAddRows = false;
            dgw_Suppliers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Suppliers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgw_Suppliers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgw_Suppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Suppliers.Columns.AddRange(new DataGridViewColumn[] { SuppliersName, Email, Phone, CreateDateTime, UpdateDateTime });
            dgw_Suppliers.EnableHeadersVisualStyles = false;
            dgw_Suppliers.Location = new Point(15, 181);
            dgw_Suppliers.MultiSelect = false;
            dgw_Suppliers.Name = "dgw_Suppliers";
            dgw_Suppliers.ReadOnly = true;
            dgw_Suppliers.RowHeadersWidth = 72;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Suppliers.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgw_Suppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Suppliers.Size = new Size(1472, 603);
            dgw_Suppliers.TabIndex = 5;
            dgw_Suppliers.TabStop = false;
            // 
            // SuppliersName
            // 
            SuppliersName.DataPropertyName = "Name";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            SuppliersName.DefaultCellStyle = dataGridViewCellStyle3;
            SuppliersName.HeaderText = "Name";
            SuppliersName.MinimumWidth = 9;
            SuppliersName.Name = "SuppliersName";
            SuppliersName.ReadOnly = true;
            SuppliersName.Width = 117;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Correo";
            Email.MinimumWidth = 8;
            Email.Name = "Email";
            Email.ReadOnly = true;
            Email.Width = 150;
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "Telefono";
            Phone.MinimumWidth = 8;
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            Phone.Width = 150;
            // 
            // CreateDateTime
            // 
            CreateDateTime.DataPropertyName = "CreateDateTime";
            CreateDateTime.HeaderText = "Creado";
            CreateDateTime.MinimumWidth = 8;
            CreateDateTime.Name = "CreateDateTime";
            CreateDateTime.ReadOnly = true;
            CreateDateTime.Width = 126;
            // 
            // UpdateDateTime
            // 
            UpdateDateTime.DataPropertyName = "UpdateDateTime";
            UpdateDateTime.HeaderText = "Actualizado";
            UpdateDateTime.MinimumWidth = 8;
            UpdateDateTime.Name = "UpdateDateTime";
            UpdateDateTime.ReadOnly = true;
            UpdateDateTime.Width = 173;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_BorrarDescuento);
            groupBox4.Controls.Add(btn_ActualizarDescuento);
            groupBox4.Controls.Add(btn_AgregarDescuento);
            groupBox4.Location = new Point(15, 9);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(922, 153);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            // 
            // btn_BorrarDescuento
            // 
            btn_BorrarDescuento.BackColor = Color.OrangeRed;
            btn_BorrarDescuento.BackgroundColor = Color.OrangeRed;
            btn_BorrarDescuento.BorderColor = Color.PaleVioletRed;
            btn_BorrarDescuento.BorderRadius = 10;
            btn_BorrarDescuento.BorderSize = 0;
            btn_BorrarDescuento.Enabled = false;
            btn_BorrarDescuento.FlatStyle = FlatStyle.Flat;
            btn_BorrarDescuento.ForeColor = Color.White;
            btn_BorrarDescuento.Image = Properties.Resources.delete_icon;
            btn_BorrarDescuento.ImageAlign = ContentAlignment.MiddleLeft;
            btn_BorrarDescuento.Location = new Point(606, 48);
            btn_BorrarDescuento.Margin = new Padding(4);
            btn_BorrarDescuento.Name = "btn_BorrarDescuento";
            btn_BorrarDescuento.Padding = new Padding(12, 0, 0, 0);
            btn_BorrarDescuento.Size = new Size(261, 77);
            btn_BorrarDescuento.TabIndex = 26;
            btn_BorrarDescuento.TabStop = false;
            btn_BorrarDescuento.Text = "Borrar";
            btn_BorrarDescuento.TextColor = Color.White;
            btn_BorrarDescuento.UseVisualStyleBackColor = false;
            // 
            // btn_ActualizarDescuento
            // 
            btn_ActualizarDescuento.BackColor = Color.Orange;
            btn_ActualizarDescuento.BackgroundColor = Color.Orange;
            btn_ActualizarDescuento.BorderColor = Color.PaleVioletRed;
            btn_ActualizarDescuento.BorderRadius = 10;
            btn_ActualizarDescuento.BorderSize = 0;
            btn_ActualizarDescuento.Enabled = false;
            btn_ActualizarDescuento.FlatStyle = FlatStyle.Flat;
            btn_ActualizarDescuento.ForeColor = Color.White;
            btn_ActualizarDescuento.Image = Properties.Resources.edit_icon;
            btn_ActualizarDescuento.ImageAlign = ContentAlignment.MiddleLeft;
            btn_ActualizarDescuento.Location = new Point(316, 48);
            btn_ActualizarDescuento.Margin = new Padding(4);
            btn_ActualizarDescuento.Name = "btn_ActualizarDescuento";
            btn_ActualizarDescuento.Padding = new Padding(12, 0, 0, 0);
            btn_ActualizarDescuento.Size = new Size(261, 77);
            btn_ActualizarDescuento.TabIndex = 25;
            btn_ActualizarDescuento.TabStop = false;
            btn_ActualizarDescuento.Text = "Actualizar";
            btn_ActualizarDescuento.TextColor = Color.White;
            btn_ActualizarDescuento.UseVisualStyleBackColor = false;
            // 
            // btn_AgregarDescuento
            // 
            btn_AgregarDescuento.BackColor = Color.DeepSkyBlue;
            btn_AgregarDescuento.BackgroundColor = Color.DeepSkyBlue;
            btn_AgregarDescuento.BorderColor = Color.PaleVioletRed;
            btn_AgregarDescuento.BorderRadius = 10;
            btn_AgregarDescuento.BorderSize = 0;
            btn_AgregarDescuento.FlatStyle = FlatStyle.Flat;
            btn_AgregarDescuento.ForeColor = Color.White;
            btn_AgregarDescuento.Image = Properties.Resources.add_icon;
            btn_AgregarDescuento.ImageAlign = ContentAlignment.MiddleLeft;
            btn_AgregarDescuento.Location = new Point(26, 48);
            btn_AgregarDescuento.Margin = new Padding(4);
            btn_AgregarDescuento.Name = "btn_AgregarDescuento";
            btn_AgregarDescuento.Padding = new Padding(12, 0, 0, 0);
            btn_AgregarDescuento.Size = new Size(261, 77);
            btn_AgregarDescuento.TabIndex = 24;
            btn_AgregarDescuento.TabStop = false;
            btn_AgregarDescuento.Text = "Agregar";
            btn_AgregarDescuento.TextColor = Color.White;
            btn_AgregarDescuento.UseVisualStyleBackColor = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tags_list);
            tabPage2.ImageKey = "search.png";
            tabPage2.Location = new Point(4, 55);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(10, 11, 10, 11);
            tabPage2.Size = new Size(1503, 802);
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
            tags_list.Size = new Size(1483, 780);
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
            imageList1.Images.SetKeyName(1, "communicate.png");
            // 
            // Supplier
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1563, 1210);
            Controls.Add(panel1);
            Controls.Add(tabControl1);
            Controls.Add(btn_Add);
            Controls.Add(btn_Close);
            Name = "Supplier";
            Text = "Proveedor";
            Load += Supplier_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)customNumericUpDown_Hasta).EndInit();
            ((System.ComponentModel.ISupportInitialize)customNumericUpDown_Desde).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Hasta).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Desde).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Suppliers).EndInit();
            groupBox4.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tags_list).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn CreateDateTime;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn UpdateDateTime;
        private Panel panel1;
        private Label label6;
        private TextBox txt_Name;
        private TextBox txt_Description;
        private Label label2;
        private Label label4;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private CustomControllers.WindowsForm.DataGridView.CustomDataGridView dgw_Suppliers;
        private GroupBox groupBox4;
        private TabPage tabPage2;
        private Prices.Calculation.Controller.AutoCompleteBox tags_list;
        private ImageList imageList1;
        private NumericUpDown numericUpDown_Desde;
        private ComboBox comboBox_Desde;
        private Label label1;
        private CustomControllers.WindowsForm.CustomNumericUpDown.CustomNumericUpDown customNumericUpDown_Desde;
        private ComboBox comboBox_Hasta;
        private Label label7;
        private CustomControllers.WindowsForm.CustomNumericUpDown.CustomNumericUpDown customNumericUpDown_Hasta;
        private NumericUpDown numericUpDown_Hasta;
        private Label label3;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_BorrarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_ActualizarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_AgregarDescuento;
        private DataGridViewTextBoxColumn SuppliersName;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Phone;
    }
}