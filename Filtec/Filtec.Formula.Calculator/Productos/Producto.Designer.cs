using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.Buttons;
using CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn;
namespace Filtec.Formula.Calculator.Productos
{
    partial class Producto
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Producto));
            groupBox1 = new GroupBox();
            cb_Units = new ComboBox();
            label8 = new Label();
            cb_Type = new ComboBox();
            label9 = new Label();
            txt_Price = new CustomControllers.WindowsForm.NumericTextBox();
            label7 = new Label();
            numericUpDown_impuesto = new NumericUpDown();
            label3 = new Label();
            numericUpDown_unidades = new NumericUpDown();
            txt_precio_unidad = new TextBox();
            txt_PriceVenta = new TextBox();
            label4 = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            txt_ganancia = new CustomControllers.WindowsForm.NumericTextBox();
            radioButton_Procentaje = new RadioButton();
            radioButton_Neto = new RadioButton();
            label1 = new Label();
            numericUpDown_redondeo = new NumericUpDown();
            btn_Close = new ImageButtonMiddleLeft();
            btn_Add = new ImageButtonMiddleLeft();
            label6 = new Label();
            label5 = new Label();
            txt_Name = new TextBox();
            tabControl1 = new TabControl();
            tabPage2 = new TabPage();
            dataGridView1 = new CustomDataGridView();
            DesdeColumn = new DataGridViewTextBoxColumn();
            HastaColumn = new DataGridViewTextBoxCustomColumn();
            DescuentoColumn = new DataGridViewTextBoxCustomColumn();
            PriceColumn = new DataGridViewTextBoxCustomColumn();
            groupBox4 = new GroupBox();
            btn_BorrarDescuento = new ImageButtonMiddleLeft();
            btn_ActualizarDescuento = new ImageButtonMiddleLeft();
            btn_AgregarDescuento = new ImageButtonMiddleLeft();
            tabPage3 = new TabPage();
            tags_list = new CustomControllers.WindowsForm.CustomRadAutoCompleteBox();
            imageList1 = new ImageList(components);
            errorProvider1 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_impuesto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_unidades).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).BeginInit();
            tabControl1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox4.SuspendLayout();
            tabPage3.SuspendLayout();
            tags_list.BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cb_Units);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(cb_Type);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txt_Price);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(numericUpDown_impuesto);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(numericUpDown_unidades);
            groupBox1.Controls.Add(txt_precio_unidad);
            groupBox1.Controls.Add(txt_PriceVenta);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(numericUpDown_redondeo);
            groupBox1.Controls.Add(btn_Close);
            groupBox1.Controls.Add(btn_Add);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txt_Name);
            groupBox1.Location = new Point(18, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1525, 398);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // cb_Units
            // 
            cb_Units.DisplayMember = "Value";
            cb_Units.FormattingEnabled = true;
            cb_Units.Location = new Point(601, 104);
            cb_Units.Margin = new Padding(3, 4, 3, 4);
            cb_Units.Name = "cb_Units";
            cb_Units.Size = new Size(290, 40);
            cb_Units.TabIndex = 41;
            cb_Units.TabStop = false;
            cb_Units.ValueMember = "Key";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(475, 107);
            label8.Name = "label8";
            label8.Size = new Size(114, 32);
            label8.TabIndex = 40;
            label8.Text = "Cantidad:";
            // 
            // cb_Type
            // 
            cb_Type.DisplayMember = "Value";
            cb_Type.FormattingEnabled = true;
            cb_Type.Location = new Point(100, 100);
            cb_Type.Margin = new Padding(3, 4, 3, 4);
            cb_Type.Name = "cb_Type";
            cb_Type.Size = new Size(289, 40);
            cb_Type.TabIndex = 39;
            cb_Type.TabStop = false;
            cb_Type.ValueMember = "Key";
            cb_Type.SelectedIndexChanged += cb_Type_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(35, 104);
            label9.Name = "label9";
            label9.Size = new Size(66, 32);
            label9.TabIndex = 38;
            label9.Text = "Tipo:";
            // 
            // txt_Price
            // 
            txt_Price.BackColor = SystemColors.Window;
            txt_Price.DecimalPlaces = 0;
            txt_Price.ForeColor = Color.FromArgb(64, 64, 64);
            txt_Price.Location = new Point(828, 36);
            txt_Price.Name = "txt_Price";
            txt_Price.Size = new Size(341, 39);
            txt_Price.TabIndex = 37;
            txt_Price.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(362, 196);
            label7.Name = "label7";
            label7.Size = new Size(230, 32);
            label7.TabIndex = 36;
            label7.Text = "Porcentaje Inpuesto:";
            // 
            // numericUpDown_impuesto
            // 
            numericUpDown_impuesto.Location = new Point(612, 194);
            numericUpDown_impuesto.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_impuesto.Name = "numericUpDown_impuesto";
            numericUpDown_impuesto.Size = new Size(130, 39);
            numericUpDown_impuesto.TabIndex = 35;
            numericUpDown_impuesto.TabStop = false;
            numericUpDown_impuesto.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(374, 305);
            label3.Name = "label3";
            label3.Size = new Size(213, 32);
            label3.TabIndex = 34;
            label3.Text = "Cantidad Articulos:";
            // 
            // numericUpDown_unidades
            // 
            numericUpDown_unidades.Location = new Point(612, 303);
            numericUpDown_unidades.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_unidades.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_unidades.Name = "numericUpDown_unidades";
            numericUpDown_unidades.Size = new Size(130, 39);
            numericUpDown_unidades.TabIndex = 33;
            numericUpDown_unidades.TabStop = false;
            numericUpDown_unidades.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txt_precio_unidad
            // 
            txt_precio_unidad.BackColor = SystemColors.Window;
            txt_precio_unidad.ForeColor = Color.FromArgb(64, 64, 64);
            txt_precio_unidad.Location = new Point(969, 305);
            txt_precio_unidad.Name = "txt_precio_unidad";
            txt_precio_unidad.ReadOnly = true;
            txt_precio_unidad.Size = new Size(313, 39);
            txt_precio_unidad.TabIndex = 32;
            txt_precio_unidad.TabStop = false;
            // 
            // txt_PriceVenta
            // 
            txt_PriceVenta.BackColor = SystemColors.Window;
            txt_PriceVenta.ForeColor = Color.FromArgb(64, 64, 64);
            txt_PriceVenta.Location = new Point(968, 254);
            txt_PriceVenta.Name = "txt_PriceVenta";
            txt_PriceVenta.ReadOnly = true;
            txt_PriceVenta.Size = new Size(313, 39);
            txt_PriceVenta.TabIndex = 32;
            txt_PriceVenta.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(791, 307);
            label4.Name = "label4";
            label4.Size = new Size(167, 32);
            label4.TabIndex = 31;
            label4.Text = "Precio Unidad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(805, 257);
            label2.Name = "label2";
            label2.Size = new Size(151, 32);
            label2.TabIndex = 31;
            label2.Text = "Precio Venta:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txt_ganancia);
            groupBox3.Controls.Add(radioButton_Procentaje);
            groupBox3.Controls.Add(radioButton_Neto);
            groupBox3.Location = new Point(7, 171);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(297, 173);
            groupBox3.TabIndex = 30;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ganancia";
            // 
            // txt_ganancia
            // 
            txt_ganancia.DecimalPlaces = 0;
            txt_ganancia.Location = new Point(31, 105);
            txt_ganancia.Name = "txt_ganancia";
            txt_ganancia.Size = new Size(238, 39);
            txt_ganancia.TabIndex = 30;
            txt_ganancia.TabStop = false;
            txt_ganancia.Text = "10";
            // 
            // radioButton_Procentaje
            // 
            radioButton_Procentaje.AutoSize = true;
            radioButton_Procentaje.Checked = true;
            radioButton_Procentaje.Location = new Point(23, 52);
            radioButton_Procentaje.Name = "radioButton_Procentaje";
            radioButton_Procentaje.Size = new Size(150, 36);
            radioButton_Procentaje.TabIndex = 28;
            radioButton_Procentaje.TabStop = true;
            radioButton_Procentaje.Text = "Porcentaje";
            radioButton_Procentaje.UseVisualStyleBackColor = true;
            // 
            // radioButton_Neto
            // 
            radioButton_Neto.AutoSize = true;
            radioButton_Neto.Location = new Point(179, 52);
            radioButton_Neto.Name = "radioButton_Neto";
            radioButton_Neto.Size = new Size(92, 36);
            radioButton_Neto.TabIndex = 29;
            radioButton_Neto.Text = "Neto";
            radioButton_Neto.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(461, 251);
            label1.Name = "label1";
            label1.Size = new Size(128, 32);
            label1.TabIndex = 27;
            label1.Text = "Redondeo:";
            // 
            // numericUpDown_redondeo
            // 
            numericUpDown_redondeo.Location = new Point(612, 248);
            numericUpDown_redondeo.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown_redondeo.Name = "numericUpDown_redondeo";
            numericUpDown_redondeo.Size = new Size(130, 39);
            numericUpDown_redondeo.TabIndex = 26;
            numericUpDown_redondeo.TabStop = false;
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
            btn_Close.Location = new Point(1237, 131);
            btn_Close.Margin = new Padding(4);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(12, 0, 0, 0);
            btn_Close.Size = new Size(261, 77);
            btn_Close.TabIndex = 21;
            btn_Close.TabStop = false;
            btn_Close.Text = "Cancel";
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            btn_Close.Click += btn_Close_Click;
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
            btn_Add.Location = new Point(1237, 32);
            btn_Add.Margin = new Padding(4);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(12, 0, 0, 0);
            btn_Add.Size = new Size(261, 77);
            btn_Add.TabIndex = 20;
            btn_Add.TabStop = false;
            btn_Add.Text = "Salvar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_Add_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 39);
            label6.Name = "label6";
            label6.Size = new Size(83, 32);
            label6.TabIndex = 22;
            label6.Text = "Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(663, 39);
            label5.Name = "label5";
            label5.Size = new Size(161, 32);
            label5.TabIndex = 24;
            label5.Text = "Price Compra:";
            // 
            // txt_Name
            // 
            txt_Name.BackColor = SystemColors.Window;
            txt_Name.ForeColor = Color.FromArgb(64, 64, 64);
            txt_Name.Location = new Point(100, 36);
            txt_Name.Margin = new Padding(3, 4, 3, 4);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(495, 39);
            txt_Name.TabIndex = 23;
            txt_Name.TabStop = false;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.ImageList = imageList1;
            tabControl1.Location = new Point(18, 426);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1525, 1053);
            tabControl1.TabIndex = 2;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Controls.Add(groupBox4);
            tabPage2.ImageKey = "deal.png";
            tabPage2.Location = new Point(4, 41);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1517, 1008);
            tabPage2.TabIndex = 2;
            tabPage2.Text = "Descuento por Volumen";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { DesdeColumn, HastaColumn, DescuentoColumn, PriceColumn });
            dataGridView1.Location = new Point(21, 179);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 72;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1473, 813);
            dataGridView1.TabIndex = 3;
            dataGridView1.TabStop = false;
            // 
            // DesdeColumn
            // 
            DesdeColumn.DataPropertyName = "Desde";
            DesdeColumn.HeaderText = "Desde";
            DesdeColumn.MinimumWidth = 8;
            DesdeColumn.Name = "DesdeColumn";
            DesdeColumn.ReadOnly = true;
            DesdeColumn.Width = 117;
            // 
            // HastaColumn
            // 
            HastaColumn.HeaderText = "Hasta";
            HastaColumn.MinimumWidth = 9;
            HastaColumn.Name = "HastaColumn";
            HastaColumn.ReadOnly = true;
            HastaColumn.Resizable = DataGridViewTriState.True;
            HastaColumn.Width = 109;
            // 
            // DescuentoColumn
            // 
            DescuentoColumn.HeaderText = "Descuento";
            DescuentoColumn.MinimumWidth = 9;
            DescuentoColumn.Name = "DescuentoColumn";
            DescuentoColumn.ReadOnly = true;
            DescuentoColumn.Resizable = DataGridViewTriState.True;
            DescuentoColumn.Width = 164;
            // 
            // PriceColumn
            // 
            PriceColumn.HeaderText = "Price";
            PriceColumn.MinimumWidth = 9;
            PriceColumn.Name = "PriceColumn";
            PriceColumn.ReadOnly = true;
            PriceColumn.Resizable = DataGridViewTriState.True;
            PriceColumn.Width = 101;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_BorrarDescuento);
            groupBox4.Controls.Add(btn_ActualizarDescuento);
            groupBox4.Controls.Add(btn_AgregarDescuento);
            groupBox4.Location = new Point(21, 7);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(910, 153);
            groupBox4.TabIndex = 2;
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
            btn_BorrarDescuento.Location = new Point(599, 48);
            btn_BorrarDescuento.Margin = new Padding(4);
            btn_BorrarDescuento.Name = "btn_BorrarDescuento";
            btn_BorrarDescuento.Padding = new Padding(12, 0, 0, 0);
            btn_BorrarDescuento.Size = new Size(261, 77);
            btn_BorrarDescuento.TabIndex = 23;
            btn_BorrarDescuento.TabStop = false;
            btn_BorrarDescuento.Text = "Borrar";
            btn_BorrarDescuento.TextColor = Color.White;
            btn_BorrarDescuento.UseVisualStyleBackColor = false;
            btn_BorrarDescuento.Click += btn_BorrarDescuento_Click;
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
            btn_ActualizarDescuento.TabIndex = 22;
            btn_ActualizarDescuento.TabStop = false;
            btn_ActualizarDescuento.Text = "Actualizar";
            btn_ActualizarDescuento.TextColor = Color.White;
            btn_ActualizarDescuento.UseVisualStyleBackColor = false;
            btn_ActualizarDescuento.Click += btn_ActualizarDescuento_Click;
            // 
            // btn_AgregarDescuento
            // 
            btn_AgregarDescuento.BackColor = Color.LimeGreen;
            btn_AgregarDescuento.BackgroundColor = Color.LimeGreen;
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
            btn_AgregarDescuento.TabIndex = 21;
            btn_AgregarDescuento.TabStop = false;
            btn_AgregarDescuento.Text = "Agregar";
            btn_AgregarDescuento.TextColor = Color.White;
            btn_AgregarDescuento.UseVisualStyleBackColor = false;
            btn_AgregarDescuento.Click += btn_AgregarDescuento_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(tags_list);
            tabPage3.ImageKey = "tags_icon.png";
            tabPage3.Location = new Point(4, 41);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(10);
            tabPage3.Size = new Size(1517, 1008);
            tabPage3.TabIndex = 1;
            tabPage3.Text = "Etiquetas de busqueda";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tags_list
            // 
            tags_list.AutoCompleteOnly = false;
            tags_list.AutoCompleteSuggestMode = Telerik.WinControls.UI.SuggestMode.StartWiths;
            tags_list.BackColor = SystemColors.ControlLightLight;
            tags_list.Dock = DockStyle.Fill;
            tags_list.Location = new Point(10, 10);
            tags_list.Margin = new Padding(0);
            tags_list.Multiline = true;
            tags_list.Name = "tags_list";
            // 
            // 
            // 
            tags_list.RootElement.ControlBounds = new Rectangle(10, 10, 164, 26);
            tags_list.ShowClearButton = true;
            tags_list.Size = new Size(1497, 988);
            tags_list.TabIndex = 1;
            tags_list.TabStop = false;
            tags_list.ThemeName = "Fluent";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "list_icon.png");
            imageList1.Images.SetKeyName(1, "tags_icon.png");
            imageList1.Images.SetKeyName(2, "deal.png");
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Producto
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1557, 1478);
            Controls.Add(tabControl1);
            Controls.Add(groupBox1);
            Name = "Producto";
            Text = "Producto";
            Load += Producto_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_impuesto).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_unidades).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox4.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tags_list.EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private CustomControllers.WindowsForm.NumericTextBox txt_Price;
        private Label label7;
        private NumericUpDown numericUpDown_impuesto;
        private Label label3;
        private NumericUpDown numericUpDown_unidades;
        private TextBox txt_precio_unidad;
        private TextBox txt_PriceVenta;
        private Label label4;
        private Label label2;
        private GroupBox groupBox3;
        private CustomControllers.WindowsForm.NumericTextBox txt_ganancia;
        private RadioButton radioButton_Procentaje;
        private RadioButton radioButton_Neto;
        private Label label1;
        private NumericUpDown numericUpDown_redondeo;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private Label label6;
        private Label label5;
        private TextBox txt_Name;
        private TabControl tabControl1;
        private TabPage tabPage2;
        private CustomDataGridView dataGridView1;
        private GroupBox groupBox4;
        private ImageButtonMiddleLeft btn_BorrarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_ActualizarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_AgregarDescuento;
        private TabPage tabPage3;
        private CustomControllers.WindowsForm.CustomRadAutoCompleteBox tags_list;
        private ImageList imageList1;
        private ErrorProvider errorProvider1;
        private ComboBox cb_Units;
        private Label label8;
        private ComboBox cb_Type;
        private Label label9;
        private DataGridViewTextBoxColumn DesdeColumn;
        private DataGridViewTextBoxCustomColumn HastaColumn;
        private DataGridViewTextBoxCustomColumn DescuentoColumn;
        private DataGridViewTextBoxCustomColumn PriceColumn;
    }
}