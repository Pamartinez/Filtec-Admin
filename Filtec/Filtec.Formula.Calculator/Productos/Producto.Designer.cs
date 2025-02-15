using CustomControllers.WindowsForm;
using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.Buttons;
using CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn;
using Prices.Calculation.Controller;
using CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn;
using CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxPercentageColumn;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Producto));
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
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
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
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
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.Name = "label9";
            // 
            // txt_PriceBruto
            // 
            txt_PriceBruto.BackColor = SystemColors.Window;
            txt_PriceBruto.DecimalPlaces = 0;
            txt_PriceBruto.ForeColor = Color.FromArgb(64, 64, 64);
            resources.ApplyResources(txt_PriceBruto, "txt_PriceBruto");
            txt_PriceBruto.Name = "txt_PriceBruto";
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
            numericUpDown_impuesto.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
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
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.ImageList = imageList1;
            resources.ApplyResources(tabControl1, "tabControl1");
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgw_Discounts);
            tabPage2.Controls.Add(groupBox4);
            resources.ApplyResources(tabPage2, "tabPage2");
            tabPage2.Name = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgw_Discounts
            // 
            dgw_Discounts.AllowUserToAddRows = false;
            dgw_Discounts.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Discounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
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
            DescuentoColumn.DataPropertyName = "Discount";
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
            // Producto
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabControl1);
            Controls.Add(groupBox1);
            Name = "Producto";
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
        private ImageList imageList1;
        private ComboBox cb_Units;
        private Label label8;
        private ComboBox cb_Type;
        private Label label9;
        private DataGridViewTextBoxColumn DesdeColumn;
        private DataGridViewTextBoxCustomColumn HastaColumn;
        private DataGridViewTextBoxPercentageColumn DescuentoColumn;
        private DataGridViewTextBoxCurrencyColumn PriceColumn;
    }
}