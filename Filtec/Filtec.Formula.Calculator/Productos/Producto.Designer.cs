using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.Buttons;
using CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn;
using Prices.Calculation.Controller;
using CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn;
using CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxPercentageColumn;
using CustomControllers.WindowsForm.TextBoxs;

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
            DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle26 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle27 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle28 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Producto));
            groupBox1 = new GroupBox();
            cb_Units = new ComboBox();
            label8 = new Label();
            cb_Type = new ComboBox();
            label9 = new Label();
            txt_PriceBruto = new NumericTextBox();
            label7 = new Label();
            numericUpDown_impuesto = new NumericUpDown();
            label3 = new Label();
            numericUpDown_unidades = new NumericUpDown();
            txt_precio_unidad = new TextBox();
            txt_PriceVenta = new TextBox();
            label4 = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            txt_ganancia = new NumericTextBox();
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
            dgw_Discounts = new CustomDataGridView();
            DesdeColumn = new DataGridViewTextBoxColumn();
            HastaColumn = new DataGridViewTextBoxCustomColumn();
            DescuentoColumn = new DataGridViewTextBoxPercentageColumn();
            PriceColumn = new DataGridViewTextBoxCurrencyColumn();
            groupBox4 = new GroupBox();
            btn_BorrarDescuento = new ImageButtonMiddleLeft();
            btn_ActualizarDescuento = new ImageButtonMiddleLeft();
            btn_AgregarDescuento = new ImageButtonMiddleLeft();
            tabPage3 = new TabPage();
            tags_list = new AutoCompleteBox();
            imageList1 = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_impuesto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_unidades).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).BeginInit();
            tabControl1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Discounts).BeginInit();
            groupBox4.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tags_list).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cb_Units);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(cb_Type);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txt_PriceBruto);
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
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // cb_Units
            // 
            cb_Units.DisplayMember = "Value";
            cb_Units.FormattingEnabled = true;
            cb_Units.Location = new Point(653, 104);
            cb_Units.Margin = new Padding(3, 4, 3, 4);
            cb_Units.Name = "cb_Units";
            cb_Units.Size = new Size(290, 40);
            cb_Units.TabIndex = 45;
            cb_Units.TabStop = false;
            cb_Units.ValueMember = "Key";
            // 
            // label8
            // 
            label8.Location = new Point(527, 107);
            label8.Name = "label8";
            label8.Size = new Size(114, 32);
            label8.TabIndex = 44;
            label8.Text = "Cantidad:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cb_Type
            // 
            cb_Type.DisplayMember = "Value";
            cb_Type.FormattingEnabled = true;
            cb_Type.Location = new Point(121, 100);
            cb_Type.Margin = new Padding(3, 4, 3, 4);
            cb_Type.Name = "cb_Type";
            cb_Type.Size = new Size(289, 40);
            cb_Type.TabIndex = 46;
            cb_Type.TabStop = false;
            cb_Type.ValueMember = "Key";
            cb_Type.SelectedIndexChanged += cb_Type_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.Location = new Point(33, 104);
            label9.Name = "label9";
            label9.Size = new Size(82, 32);
            label9.TabIndex = 42;
            label9.Text = "Tipo:";
            label9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_PriceBruto
            // 
            txt_PriceBruto.BackColor = SystemColors.Window;
            txt_PriceBruto.DecimalPlaces = 0;
            txt_PriceBruto.ForeColor = Color.FromArgb(64, 64, 64);
            txt_PriceBruto.Location = new Point(828, 36);
            txt_PriceBruto.Name = "txt_PriceBruto";
            txt_PriceBruto.Size = new Size(341, 39);
            txt_PriceBruto.TabIndex = 37;
            txt_PriceBruto.TabStop = false;
            // 
            // label7
            // 
            label7.Location = new Point(328, 196);
            label7.Name = "label7";
            label7.Size = new Size(296, 32);
            label7.TabIndex = 36;
            label7.Text = "Porcentaje de impuestos:";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numericUpDown_impuesto
            // 
            numericUpDown_impuesto.Location = new Point(631, 194);
            numericUpDown_impuesto.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_impuesto.Name = "numericUpDown_impuesto";
            numericUpDown_impuesto.Size = new Size(130, 39);
            numericUpDown_impuesto.TabIndex = 35;
            numericUpDown_impuesto.TabStop = false;
            numericUpDown_impuesto.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label3
            // 
            label3.Location = new Point(387, 306);
            label3.Name = "label3";
            label3.Size = new Size(237, 32);
            label3.TabIndex = 34;
            label3.Text = "Cantidad producida:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numericUpDown_unidades
            // 
            numericUpDown_unidades.Location = new Point(631, 303);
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
            txt_precio_unidad.Location = new Point(970, 302);
            txt_precio_unidad.Name = "txt_precio_unidad";
            txt_precio_unidad.ReadOnly = true;
            txt_precio_unidad.Size = new Size(264, 39);
            txt_precio_unidad.TabIndex = 32;
            txt_precio_unidad.TabStop = false;
            // 
            // txt_PriceVenta
            // 
            txt_PriceVenta.BackColor = SystemColors.Window;
            txt_PriceVenta.ForeColor = Color.FromArgb(64, 64, 64);
            txt_PriceVenta.Location = new Point(972, 246);
            txt_PriceVenta.Name = "txt_PriceVenta";
            txt_PriceVenta.ReadOnly = true;
            txt_PriceVenta.Size = new Size(264, 39);
            txt_PriceVenta.TabIndex = 32;
            txt_PriceVenta.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(791, 306);
            label4.Name = "label4";
            label4.Size = new Size(173, 32);
            label4.TabIndex = 31;
            label4.Text = "Precio unitario:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Location = new Point(767, 251);
            label2.Name = "label2";
            label2.Size = new Size(199, 32);
            label2.TabIndex = 31;
            label2.Text = "Precio de Venta:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txt_ganancia);
            groupBox3.Controls.Add(radioButton_Procentaje);
            groupBox3.Controls.Add(radioButton_Neto);
            groupBox3.Location = new Point(25, 169);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(287, 173);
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
            radioButton_Procentaje.Location = new Point(24, 53);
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
            radioButton_Neto.Location = new Point(184, 53);
            radioButton_Neto.Name = "radioButton_Neto";
            radioButton_Neto.Size = new Size(92, 36);
            radioButton_Neto.TabIndex = 29;
            radioButton_Neto.Text = "Neto";
            radioButton_Neto.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.Location = new Point(496, 251);
            label1.Name = "label1";
            label1.Size = new Size(128, 32);
            label1.TabIndex = 27;
            label1.Text = "Redondeo:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numericUpDown_redondeo
            // 
            numericUpDown_redondeo.Location = new Point(631, 248);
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
            btn_Close.Text = "Cancelar";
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
            label6.Location = new Point(0, 39);
            label6.Name = "label6";
            label6.Size = new Size(115, 32);
            label6.TabIndex = 22;
            label6.Text = "Nombre:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Location = new Point(645, 39);
            label5.Name = "label5";
            label5.Size = new Size(173, 32);
            label5.TabIndex = 24;
            label5.Text = "Precio Bruto:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_Name
            // 
            txt_Name.BackColor = SystemColors.Window;
            txt_Name.ForeColor = Color.FromArgb(64, 64, 64);
            txt_Name.Location = new Point(121, 36);
            txt_Name.Margin = new Padding(3, 4, 3, 4);
            txt_Name.MaxLength = 255;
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
            tabControl1.TabIndex = 1;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgw_Discounts);
            tabPage2.Controls.Add(groupBox4);
            tabPage2.ImageKey = "deals.png";
            tabPage2.Location = new Point(4, 55);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1517, 994);
            tabPage2.TabIndex = 2;
            tabPage2.Text = "Descuento por volumen";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgw_Discounts
            // 
            dgw_Discounts.AllowUserToAddRows = false;
            dgw_Discounts.AllowUserToDeleteRows = false;
            dataGridViewCellStyle25.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Discounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle25;
            dataGridViewCellStyle26.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle26.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle26.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle26.ForeColor = Color.White;
            dataGridViewCellStyle26.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle26.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle26.WrapMode = DataGridViewTriState.False;
            dgw_Discounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle26;
            dgw_Discounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Discounts.Columns.AddRange(new DataGridViewColumn[] { DesdeColumn, HastaColumn, DescuentoColumn, PriceColumn });
            dataGridViewCellStyle27.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle27.BackColor = Color.White;
            dataGridViewCellStyle27.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle27.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle27.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle27.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle27.WrapMode = DataGridViewTriState.False;
            dgw_Discounts.DefaultCellStyle = dataGridViewCellStyle27;
            dgw_Discounts.EnableHeadersVisualStyles = false;
            dgw_Discounts.Location = new Point(21, 179);
            dgw_Discounts.MultiSelect = false;
            dgw_Discounts.Name = "dgw_Discounts";
            dgw_Discounts.ReadOnly = true;
            dgw_Discounts.RowHeadersWidth = 72;
            dataGridViewCellStyle28.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Discounts.RowsDefaultCellStyle = dataGridViewCellStyle28;
            dgw_Discounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Discounts.Size = new Size(1472, 797);
            dgw_Discounts.TabIndex = 3;
            dgw_Discounts.TabStop = false;
            // 
            // DesdeColumn
            // 
            DesdeColumn.DataPropertyName = "From";
            DesdeColumn.HeaderText = "Desde";
            DesdeColumn.MinimumWidth = 9;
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
            DescuentoColumn.DataPropertyName = "Discount";
            DescuentoColumn.HeaderText = "Descuento";
            DescuentoColumn.MinimumWidth = 9;
            DescuentoColumn.Name = "DescuentoColumn";
            DescuentoColumn.ReadOnly = true;
            DescuentoColumn.Resizable = DataGridViewTriState.True;
            DescuentoColumn.Width = 164;
            // 
            // PriceColumn
            // 
            PriceColumn.DataPropertyName = "Price";
            PriceColumn.HeaderText = "Precio";
            PriceColumn.MinimumWidth = 9;
            PriceColumn.Name = "PriceColumn";
            PriceColumn.ReadOnly = true;
            PriceColumn.Resizable = DataGridViewTriState.True;
            PriceColumn.Width = 115;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_BorrarDescuento);
            groupBox4.Controls.Add(btn_ActualizarDescuento);
            groupBox4.Controls.Add(btn_AgregarDescuento);
            groupBox4.Location = new Point(21, 7);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(910, 137);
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
            btn_BorrarDescuento.Location = new Point(606, 48);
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
            tabPage3.ImageKey = "search.png";
            tabPage3.Location = new Point(4, 55);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(10);
            tabPage3.Size = new Size(1517, 994);
            tabPage3.TabIndex = 1;
            tabPage3.Text = "Etiquetas de busqueda";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tags_list
            // 
            tags_list.AutoCompleteDisplayMember = "Name";
            tags_list.AutoCompleteOnly = false;
            tags_list.AutoCompleteValueMember = "Id";
            tags_list.Dock = DockStyle.Fill;
            tags_list.Location = new Point(10, 10);
            tags_list.Margin = new Padding(0);
            tags_list.Multiline = true;
            tags_list.Name = "tags_list";
            // 
            // 
            // 
            tags_list.RootElement.ControlBounds = new Rectangle(10, 10, 164, 26);
            tags_list.SearchTagsHandler = null;
            tags_list.ShowClearButton = true;
            tags_list.Size = new Size(1497, 974);
            tags_list.TabIndex = 1;
            tags_list.TabStop = false;
            tags_list.ThemeName = "Fluent";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "search.png");
            imageList1.Images.SetKeyName(1, "deals.png");
            // 
            // Producto
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1563, 1493);
            Controls.Add(tabControl1);
            Controls.Add(groupBox1);
            Margin = new Padding(5);
            Name = "Producto";
            Text = "Producto";
            Load += Producto_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_impuesto).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_unidades).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Discounts).EndInit();
            groupBox4.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tags_list).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private NumericTextBox txt_PriceBruto;
        private Label label7;
        private NumericUpDown numericUpDown_impuesto;
        private Label label3;
        private NumericUpDown numericUpDown_unidades;
        private TextBox txt_precio_unidad;
        private TextBox txt_PriceVenta;
        private Label label4;
        private Label label2;
        private GroupBox groupBox3;
        private NumericTextBox txt_ganancia;
        private RadioButton radioButton_Procentaje;
        private RadioButton radioButton_Neto;
        private Label label1;
        private NumericUpDown numericUpDown_redondeo;
        private ImageButtonMiddleLeft btn_Close;
        private ImageButtonMiddleLeft btn_Add;
        private Label label6;
        private Label label5;
        private TextBox txt_Name;
        private TabControl tabControl1;
        private TabPage tabPage2;
        private CustomDataGridView dgw_Discounts;
        private GroupBox groupBox4;
        private ImageButtonMiddleLeft btn_BorrarDescuento;
        private ImageButtonMiddleLeft btn_ActualizarDescuento;
        private ImageButtonMiddleLeft btn_AgregarDescuento;
        private TabPage tabPage3;
        private AutoCompleteBox tags_list;
        private ComboBox cb_Units;
        private Label label8;
        private ComboBox cb_Type;
        private Label label9;
        private DataGridViewTextBoxColumn DesdeColumn;
        private DataGridViewTextBoxCustomColumn HastaColumn;
        private DataGridViewTextBoxPercentageColumn DescuentoColumn;
        private DataGridViewTextBoxCurrencyColumn PriceColumn;
        private ImageList imageList1;
    }
}