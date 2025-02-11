using CustomControllers.WindowsForm;
using CustomControllers.WindowsForm.DataGridView;
using Prices.Calculation.Controller;

namespace Prices.Calculation.Formulas
{
    partial class Formula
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Formula));
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgw_Ingredients = new CustomDataGridView();
            Nombre = new DataGridViewTextBoxColumn();
            Unidades = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            Amount = new DataGridViewTextBoxColumn();
            Price = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            groupBox2 = new GroupBox();
            btn_delete_product = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_edit_product = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_add_product = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            tabPage2 = new TabPage();
            dgw_Discounts = new CustomDataGridView();
            DesdeColumn = new DataGridViewTextBoxColumn();
            HastaColumn = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            DescuentoColumn = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PriceColumn = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn();
            groupBox4 = new GroupBox();
            btn_BorrarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_ActualizarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_AgregarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            tabPage3 = new TabPage();
            tags_list = new AutoCompleteBox();
            imageList1 = new ImageList(components);
            groupBox1 = new GroupBox();
            cb_Type = new ComboBox();
            cb_Units = new ComboBox();
            label8 = new Label();
            label9 = new Label();
            txt_PriceBruto = new TextBox();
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
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            label6 = new Label();
            label5 = new Label();
            txt_Name = new TextBox();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Ingredients).BeginInit();
            groupBox2.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Discounts).BeginInit();
            groupBox4.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tags_list).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_impuesto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_unidades).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.ImageList = imageList1;
            resources.ApplyResources(tabControl1, "tabControl1");
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgw_Ingredients);
            tabPage1.Controls.Add(groupBox2);
            resources.ApplyResources(tabPage1, "tabPage1");
            tabPage1.Name = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgw_Ingredients
            // 
            dgw_Ingredients.AllowUserToAddRows = false;
            dgw_Ingredients.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Ingredients.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgw_Ingredients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgw_Ingredients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgw_Ingredients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Ingredients.Columns.AddRange(new DataGridViewColumn[] { Nombre, Unidades, Amount, Price });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgw_Ingredients.DefaultCellStyle = dataGridViewCellStyle3;
            dgw_Ingredients.EnableHeadersVisualStyles = false;
            resources.ApplyResources(dgw_Ingredients, "dgw_Ingredients");
            dgw_Ingredients.MultiSelect = false;
            dgw_Ingredients.Name = "dgw_Ingredients";
            dgw_Ingredients.ReadOnly = true;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Ingredients.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgw_Ingredients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Ingredients.TabStop = false;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Name";
            resources.ApplyResources(Nombre, "Nombre");
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Unidades
            // 
            resources.ApplyResources(Unidades, "Unidades");
            Unidades.Name = "Unidades";
            Unidades.ReadOnly = true;
            Unidades.Resizable = DataGridViewTriState.True;
            // 
            // Amount
            // 
            Amount.DataPropertyName = "Amount";
            resources.ApplyResources(Amount, "Amount");
            Amount.Name = "Amount";
            Amount.ReadOnly = true;
            // 
            // Price
            // 
            Price.DataPropertyName = "Price";
            resources.ApplyResources(Price, "Price");
            Price.Name = "Price";
            Price.ReadOnly = true;
            Price.Resizable = DataGridViewTriState.True;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_delete_product);
            groupBox2.Controls.Add(btn_edit_product);
            groupBox2.Controls.Add(btn_add_product);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
            // 
            // btn_delete_product
            // 
            btn_delete_product.BackColor = Color.OrangeRed;
            btn_delete_product.BackgroundColor = Color.OrangeRed;
            btn_delete_product.BorderColor = Color.PaleVioletRed;
            btn_delete_product.BorderRadius = 10;
            btn_delete_product.BorderSize = 0;
            resources.ApplyResources(btn_delete_product, "btn_delete_product");
            btn_delete_product.ForeColor = Color.White;
            btn_delete_product.Image = Properties.Resources.delete_icon;
            btn_delete_product.Name = "btn_delete_product";
            btn_delete_product.TabStop = false;
            btn_delete_product.TextColor = Color.White;
            btn_delete_product.UseVisualStyleBackColor = false;
            btn_delete_product.Click += btn_delete_product_Click;
            // 
            // btn_edit_product
            // 
            btn_edit_product.BackColor = Color.Orange;
            btn_edit_product.BackgroundColor = Color.Orange;
            btn_edit_product.BorderColor = Color.PaleVioletRed;
            btn_edit_product.BorderRadius = 10;
            btn_edit_product.BorderSize = 0;
            resources.ApplyResources(btn_edit_product, "btn_edit_product");
            btn_edit_product.ForeColor = Color.White;
            btn_edit_product.Image = Properties.Resources.edit_icon;
            btn_edit_product.Name = "btn_edit_product";
            btn_edit_product.TabStop = false;
            btn_edit_product.TextColor = Color.White;
            btn_edit_product.UseVisualStyleBackColor = false;
            btn_edit_product.Click += BtnEditProductClick;
            // 
            // btn_add_product
            // 
            btn_add_product.BackColor = Color.LimeGreen;
            btn_add_product.BackgroundColor = Color.LimeGreen;
            btn_add_product.BorderColor = Color.PaleVioletRed;
            btn_add_product.BorderRadius = 10;
            btn_add_product.BorderSize = 0;
            resources.ApplyResources(btn_add_product, "btn_add_product");
            btn_add_product.ForeColor = Color.White;
            btn_add_product.Image = Properties.Resources.add_icon;
            btn_add_product.Name = "btn_add_product";
            btn_add_product.TabStop = false;
            btn_add_product.TextColor = Color.White;
            btn_add_product.UseVisualStyleBackColor = false;
            btn_add_product.Click += BtnAddProductClick;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgw_Discounts);
            tabPage2.Controls.Add(groupBox4);
            resources.ApplyResources(tabPage2, "tabPage2");
            tabPage2.Name = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dgw_Discounts.AllowUserToAddRows = false;
            dgw_Discounts.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Discounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgw_Discounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgw_Discounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgw_Discounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Discounts.Columns.AddRange(new DataGridViewColumn[] { DesdeColumn, HastaColumn, DescuentoColumn, PriceColumn });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle7.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgw_Discounts.DefaultCellStyle = dataGridViewCellStyle7;
            dgw_Discounts.EnableHeadersVisualStyles = false;
            resources.ApplyResources(dgw_Discounts, "dgw_Discounts");
            dgw_Discounts.MultiSelect = false;
            dgw_Discounts.Name = "dgw_Discounts";
            dgw_Discounts.ReadOnly = true;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Discounts.RowsDefaultCellStyle = dataGridViewCellStyle8;
            dgw_Discounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Discounts.TabStop = false;
            // 
            // DesdeColumn
            // 
            DesdeColumn.DataPropertyName = "From";
            resources.ApplyResources(DesdeColumn, "DesdeColumn");
            DesdeColumn.Name = "DesdeColumn";
            DesdeColumn.ReadOnly = true;
            // 
            // HastaColumn
            // 
            resources.ApplyResources(HastaColumn, "HastaColumn");
            HastaColumn.Name = "HastaColumn";
            HastaColumn.ReadOnly = true;
            HastaColumn.Resizable = DataGridViewTriState.True;
            // 
            // DescuentoColumn
            // 
            DescuentoColumn.DataPropertyName = "Descuento";
            resources.ApplyResources(DescuentoColumn, "DescuentoColumn");
            DescuentoColumn.Name = "DescuentoColumn";
            DescuentoColumn.ReadOnly = true;
            DescuentoColumn.Resizable = DataGridViewTriState.True;
            // 
            // PriceColumn
            // 
            PriceColumn.DataPropertyName = "Price";
            resources.ApplyResources(PriceColumn, "PriceColumn");
            PriceColumn.Name = "PriceColumn";
            PriceColumn.ReadOnly = true;
            PriceColumn.Resizable = DataGridViewTriState.True;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_BorrarDescuento);
            groupBox4.Controls.Add(btn_ActualizarDescuento);
            groupBox4.Controls.Add(btn_AgregarDescuento);
            resources.ApplyResources(groupBox4, "groupBox4");
            groupBox4.Name = "groupBox4";
            groupBox4.TabStop = false;
            // 
            // btn_BorrarDescuento
            // 
            btn_BorrarDescuento.BackColor = Color.OrangeRed;
            btn_BorrarDescuento.BackgroundColor = Color.OrangeRed;
            btn_BorrarDescuento.BorderColor = Color.PaleVioletRed;
            btn_BorrarDescuento.BorderRadius = 10;
            btn_BorrarDescuento.BorderSize = 0;
            resources.ApplyResources(btn_BorrarDescuento, "btn_BorrarDescuento");
            btn_BorrarDescuento.ForeColor = Color.White;
            btn_BorrarDescuento.Image = Properties.Resources.delete_icon;
            btn_BorrarDescuento.Name = "btn_BorrarDescuento";
            btn_BorrarDescuento.TabStop = false;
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
            resources.ApplyResources(btn_ActualizarDescuento, "btn_ActualizarDescuento");
            btn_ActualizarDescuento.ForeColor = Color.White;
            btn_ActualizarDescuento.Image = Properties.Resources.edit_icon;
            btn_ActualizarDescuento.Name = "btn_ActualizarDescuento";
            btn_ActualizarDescuento.TabStop = false;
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
            resources.ApplyResources(btn_AgregarDescuento, "btn_AgregarDescuento");
            btn_AgregarDescuento.ForeColor = Color.White;
            btn_AgregarDescuento.Image = Properties.Resources.add_icon;
            btn_AgregarDescuento.Name = "btn_AgregarDescuento";
            btn_AgregarDescuento.TabStop = false;
            btn_AgregarDescuento.TextColor = Color.White;
            btn_AgregarDescuento.UseVisualStyleBackColor = false;
            btn_AgregarDescuento.Click += btn_AgregarDescuento_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(tags_list);
            resources.ApplyResources(tabPage3, "tabPage3");
            tabPage3.Name = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tags_list
            // 
            tags_list.AutoCompleteDisplayMember = "Name";
            tags_list.AutoCompleteOnly = false;
            tags_list.AutoCompleteValueMember = "Id";
            tags_list.BackColor = SystemColors.ControlLightLight;
            resources.ApplyResources(tags_list, "tags_list");
            tags_list.Multiline = true;
            tags_list.Name = "tags_list";
            // 
            // 
            // 
            tags_list.RootElement.ControlBounds = new Rectangle(10, 10, 1497, 988);
            tags_list.SearchTagsHandler = null;
            tags_list.ShowClearButton = true;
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
            // groupBox1
            // 
            groupBox1.Controls.Add(cb_Type);
            groupBox1.Controls.Add(cb_Units);
            groupBox1.Controls.Add(label8);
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
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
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
            // cb_Units
            // 
            cb_Units.DisplayMember = "Value";
            cb_Units.FormattingEnabled = true;
            resources.ApplyResources(cb_Units, "cb_Units");
            cb_Units.Name = "cb_Units";
            cb_Units.TabStop = false;
            cb_Units.ValueMember = "Key";
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.Name = "label8";
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.Name = "label9";
            // 
            // txt_PriceBruto
            // 
            txt_PriceBruto.BackColor = SystemColors.Window;
            txt_PriceBruto.ForeColor = Color.FromArgb(64, 64, 64);
            resources.ApplyResources(txt_PriceBruto, "txt_PriceBruto");
            txt_PriceBruto.Name = "txt_PriceBruto";
            txt_PriceBruto.ReadOnly = true;
            txt_PriceBruto.TabStop = false;
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
            // 
            // numericUpDown_impuesto
            // 
            resources.ApplyResources(numericUpDown_impuesto, "numericUpDown_impuesto");
            numericUpDown_impuesto.Name = "numericUpDown_impuesto";
            numericUpDown_impuesto.TabStop = false;
            numericUpDown_impuesto.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // numericUpDown_unidades
            // 
            resources.ApplyResources(numericUpDown_unidades, "numericUpDown_unidades");
            numericUpDown_unidades.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_unidades.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_unidades.Name = "numericUpDown_unidades";
            numericUpDown_unidades.TabStop = false;
            numericUpDown_unidades.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txt_precio_unidad
            // 
            txt_precio_unidad.BackColor = SystemColors.Window;
            txt_precio_unidad.ForeColor = Color.FromArgb(64, 64, 64);
            resources.ApplyResources(txt_precio_unidad, "txt_precio_unidad");
            txt_precio_unidad.Name = "txt_precio_unidad";
            txt_precio_unidad.ReadOnly = true;
            txt_precio_unidad.TabStop = false;
            // 
            // txt_PriceVenta
            // 
            txt_PriceVenta.BackColor = SystemColors.Window;
            txt_PriceVenta.ForeColor = Color.FromArgb(64, 64, 64);
            resources.ApplyResources(txt_PriceVenta, "txt_PriceVenta");
            txt_PriceVenta.Name = "txt_PriceVenta";
            txt_PriceVenta.ReadOnly = true;
            txt_PriceVenta.TabStop = false;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txt_ganancia);
            groupBox3.Controls.Add(radioButton_Procentaje);
            groupBox3.Controls.Add(radioButton_Neto);
            resources.ApplyResources(groupBox3, "groupBox3");
            groupBox3.Name = "groupBox3";
            groupBox3.TabStop = false;
            // 
            // txt_ganancia
            // 
            txt_ganancia.DecimalPlaces = 0;
            resources.ApplyResources(txt_ganancia, "txt_ganancia");
            txt_ganancia.Name = "txt_ganancia";
            txt_ganancia.TabStop = false;
            // 
            // radioButton_Procentaje
            // 
            resources.ApplyResources(radioButton_Procentaje, "radioButton_Procentaje");
            radioButton_Procentaje.Checked = true;
            radioButton_Procentaje.Name = "radioButton_Procentaje";
            radioButton_Procentaje.TabStop = true;
            radioButton_Procentaje.UseVisualStyleBackColor = true;
            // 
            // radioButton_Neto
            // 
            resources.ApplyResources(radioButton_Neto, "radioButton_Neto");
            radioButton_Neto.Name = "radioButton_Neto";
            radioButton_Neto.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // numericUpDown_redondeo
            // 
            resources.ApplyResources(numericUpDown_redondeo, "numericUpDown_redondeo");
            numericUpDown_redondeo.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown_redondeo.Name = "numericUpDown_redondeo";
            numericUpDown_redondeo.TabStop = false;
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
            btn_Add.Click += btn_Add_Click;
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            // 
            // txt_Name
            // 
            txt_Name.BackColor = SystemColors.Window;
            txt_Name.ForeColor = Color.FromArgb(64, 64, 64);
            resources.ApplyResources(txt_Name, "txt_Name");
            txt_Name.Name = "txt_Name";
            txt_Name.TabStop = false;
            // 
            // Formula
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(tabControl1);
            Name = "Formula";
            Load += Formula_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Ingredients).EndInit();
            groupBox2.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Discounts).EndInit();
            groupBox4.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tags_list).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_impuesto).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_unidades).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage3;
        private ImageList imageList1;
        private GroupBox groupBox2;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_delete_product;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_edit_product;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_add_product;
        private CustomDataGridView dgw_Ingredients;
        private AutoCompleteBox tags_list;
        private TabPage tabPage2;
        private GroupBox groupBox4;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_BorrarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_ActualizarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_AgregarDescuento;
        private CustomDataGridView dgw_Discounts;
        private GroupBox groupBox1;
        private TextBox txt_PriceBruto;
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
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private Label label6;
        private Label label5;
        private TextBox txt_Name;
        private ComboBox cb_Units;
        private Label label8;
        private Label label9;
        private ComboBox cb_Type;
        private DataGridViewTextBoxColumn Nombre;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Unidades;
        private DataGridViewTextBoxColumn Amount;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Price;
        private DataGridViewTextBoxColumn DesdeColumn;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn HastaColumn;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn DescuentoColumn;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn PriceColumn;
    }
}