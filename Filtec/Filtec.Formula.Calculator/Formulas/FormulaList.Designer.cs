using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn;

namespace Filtec.Formula.Calculator.Formulas
{
    partial class FormulaList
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            filter_Tags = new CustomControllers.WindowsForm.CustomRadAutoCompleteBox();
            btn_search = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            checkBox1 = new CheckBox();
            splitContainer2 = new SplitContainer();
            groupBox2 = new GroupBox();
            bt_Export_All = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Export = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            groupBox_search_by_tag = new GroupBox();
            btn_Remove = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Edit = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            dgw_Items = new CustomDataGridView();
            FormulaName = new DataGridViewTextBoxColumn();
            Unidades = new DataGridViewTextBoxColumn();
            Ganancia = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PrecioUnidad = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn();
            PrecioBruto = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn();
            PrecioVenta = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn();
            CreateDateTime = new DataGridViewDateTimeColumn();
            UpdateDateTime = new DataGridViewDateTimeColumn();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)filter_Tags).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox_search_by_tag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Items).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(3, 35);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(filter_Tags);
            splitContainer1.Panel1.Padding = new Padding(10, 11, 10, 11);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btn_search);
            splitContainer1.Panel2.Controls.Add(checkBox1);
            splitContainer1.Size = new Size(680, 144);
            splitContainer1.SplitterDistance = 373;
            splitContainer1.TabIndex = 0;
            splitContainer1.TabStop = false;
            // 
            // filter_Tags
            // 
            filter_Tags.AutoCompleteDisplayMember = "Name";
            filter_Tags.AutoCompleteOnly = true;
            filter_Tags.AutoCompleteSuggestMode = Telerik.WinControls.UI.SuggestMode.StartWiths;
            filter_Tags.AutoCompleteValueMember = "Id";
            filter_Tags.BackColor = SystemColors.ControlLightLight;
            filter_Tags.Dock = DockStyle.Fill;
            filter_Tags.Location = new Point(10, 11);
            filter_Tags.Margin = new Padding(0);
            filter_Tags.Multiline = true;
            filter_Tags.Name = "filter_Tags";
            // 
            // 
            // 
            filter_Tags.RootElement.ControlBounds = new Rectangle(10, 11, 164, 26);
            filter_Tags.ShowClearButton = true;
            filter_Tags.Size = new Size(353, 122);
            filter_Tags.TabIndex = 22;
            filter_Tags.TabStop = false;
            filter_Tags.ThemeName = "Fluent";
            // 
            // btn_search
            // 
            btn_search.BackColor = Color.MediumSlateBlue;
            btn_search.BackgroundColor = Color.MediumSlateBlue;
            btn_search.BorderColor = Color.PaleVioletRed;
            btn_search.BorderRadius = 10;
            btn_search.BorderSize = 0;
            btn_search.Cursor = Cursors.Hand;
            btn_search.FlatStyle = FlatStyle.Flat;
            btn_search.ForeColor = Color.White;
            btn_search.Image = Properties.Resources.search_icon;
            btn_search.ImageAlign = ContentAlignment.MiddleLeft;
            btn_search.Location = new Point(29, 54);
            btn_search.Margin = new Padding(4);
            btn_search.Name = "btn_search";
            btn_search.Padding = new Padding(12, 0, 0, 0);
            btn_search.Size = new Size(261, 77);
            btn_search.TabIndex = 21;
            btn_search.TabStop = false;
            btn_search.Text = "Buscar";
            btn_search.TextColor = Color.White;
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += btn_search_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(29, 11);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(270, 36);
            checkBox1.TabIndex = 0;
            checkBox1.TabStop = false;
            checkBox1.Text = "Búsqueda automática";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.FixedPanel = FixedPanel.Panel1;
            splitContainer2.IsSplitterFixed = true;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(groupBox2);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(dgw_Items);
            splitContainer2.Panel2.Padding = new Padding(20, 0, 20, 20);
            splitContainer2.Size = new Size(1769, 862);
            splitContainer2.SplitterDistance = 240;
            splitContainer2.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(bt_Export_All);
            groupBox2.Controls.Add(btn_Export);
            groupBox2.Controls.Add(groupBox_search_by_tag);
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Edit);
            groupBox2.Controls.Add(btn_Add);
            groupBox2.Location = new Point(11, 11);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1731, 221);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // bt_Export_All
            // 
            bt_Export_All.BackColor = Color.LimeGreen;
            bt_Export_All.BackgroundColor = Color.LimeGreen;
            bt_Export_All.BorderColor = Color.PaleVioletRed;
            bt_Export_All.BorderRadius = 10;
            bt_Export_All.BorderSize = 0;
            bt_Export_All.Enabled = false;
            bt_Export_All.FlatStyle = FlatStyle.Flat;
            bt_Export_All.ForeColor = Color.White;
            bt_Export_All.Image = Properties.Resources.xlsx_files;
            bt_Export_All.ImageAlign = ContentAlignment.MiddleLeft;
            bt_Export_All.ImeMode = ImeMode.NoControl;
            bt_Export_All.Location = new Point(775, 39);
            bt_Export_All.Margin = new Padding(4);
            bt_Export_All.Name = "bt_Export_All";
            bt_Export_All.Padding = new Padding(12, 0, 0, 0);
            bt_Export_All.Size = new Size(240, 77);
            bt_Export_All.TabIndex = 24;
            bt_Export_All.TabStop = false;
            bt_Export_All.Text = "Exportar";
            bt_Export_All.TextColor = Color.White;
            toolTip1.SetToolTip(bt_Export_All, "Exporta cada formula con los detalles de los materiales");
            bt_Export_All.UseVisualStyleBackColor = false;
            bt_Export_All.Click += bt_Export_All_Click;
            // 
            // btn_Export
            // 
            btn_Export.BackColor = Color.LimeGreen;
            btn_Export.BackgroundColor = Color.LimeGreen;
            btn_Export.BorderColor = Color.PaleVioletRed;
            btn_Export.BorderRadius = 10;
            btn_Export.BorderSize = 0;
            btn_Export.Enabled = false;
            btn_Export.FlatStyle = FlatStyle.Flat;
            btn_Export.ForeColor = Color.White;
            btn_Export.Image = Properties.Resources.excel;
            btn_Export.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Export.ImeMode = ImeMode.NoControl;
            btn_Export.Location = new Point(775, 137);
            btn_Export.Margin = new Padding(4);
            btn_Export.Name = "btn_Export";
            btn_Export.Padding = new Padding(12, 0, 0, 0);
            btn_Export.Size = new Size(240, 77);
            btn_Export.TabIndex = 24;
            btn_Export.TabStop = false;
            btn_Export.Text = "Exportar";
            btn_Export.TextColor = Color.White;
            toolTip1.SetToolTip(btn_Export, "Para uso de ventas");
            btn_Export.UseVisualStyleBackColor = false;
            btn_Export.Click += btn_Export_Click;
            // 
            // groupBox_search_by_tag
            // 
            groupBox_search_by_tag.Controls.Add(splitContainer1);
            groupBox_search_by_tag.Location = new Point(1033, 24);
            groupBox_search_by_tag.Name = "groupBox_search_by_tag";
            groupBox_search_by_tag.Size = new Size(686, 182);
            groupBox_search_by_tag.TabIndex = 2;
            groupBox_search_by_tag.TabStop = false;
            groupBox_search_by_tag.Text = "Etiquetas de Busqueda";
            // 
            // btn_Remove
            // 
            btn_Remove.BackColor = Color.OrangeRed;
            btn_Remove.BackgroundColor = Color.OrangeRed;
            btn_Remove.BorderColor = Color.PaleVioletRed;
            btn_Remove.BorderRadius = 10;
            btn_Remove.BorderSize = 0;
            btn_Remove.Enabled = false;
            btn_Remove.FlatStyle = FlatStyle.Flat;
            btn_Remove.ForeColor = Color.White;
            btn_Remove.Image = Properties.Resources.delete_icon;
            btn_Remove.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Remove.Location = new Point(520, 88);
            btn_Remove.Margin = new Padding(4);
            btn_Remove.Name = "btn_Remove";
            btn_Remove.Padding = new Padding(12, 0, 0, 0);
            btn_Remove.Size = new Size(240, 77);
            btn_Remove.TabIndex = 23;
            btn_Remove.TabStop = false;
            btn_Remove.Text = "Borrar";
            btn_Remove.TextColor = Color.White;
            btn_Remove.UseVisualStyleBackColor = false;
            btn_Remove.Click += btn_Remove_Click;
            // 
            // btn_Edit
            // 
            btn_Edit.BackColor = Color.Orange;
            btn_Edit.BackgroundColor = Color.Orange;
            btn_Edit.BorderColor = Color.PaleVioletRed;
            btn_Edit.BorderRadius = 10;
            btn_Edit.BorderSize = 0;
            btn_Edit.Enabled = false;
            btn_Edit.FlatStyle = FlatStyle.Flat;
            btn_Edit.ForeColor = Color.White;
            btn_Edit.Image = Properties.Resources.edit_icon;
            btn_Edit.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Edit.Location = new Point(265, 88);
            btn_Edit.Margin = new Padding(4);
            btn_Edit.Name = "btn_Edit";
            btn_Edit.Padding = new Padding(12, 0, 0, 0);
            btn_Edit.Size = new Size(240, 77);
            btn_Edit.TabIndex = 22;
            btn_Edit.TabStop = false;
            btn_Edit.Text = "Actualizar";
            btn_Edit.TextColor = Color.White;
            btn_Edit.UseVisualStyleBackColor = false;
            btn_Edit.Click += btn_Edit_Click;
            // 
            // btn_Add
            // 
            btn_Add.BackColor = Color.DeepSkyBlue;
            btn_Add.BackgroundColor = Color.DeepSkyBlue;
            btn_Add.BorderColor = Color.PaleVioletRed;
            btn_Add.BorderRadius = 10;
            btn_Add.BorderSize = 0;
            btn_Add.FlatStyle = FlatStyle.Flat;
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Properties.Resources.add_icon;
            btn_Add.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Add.Location = new Point(10, 88);
            btn_Add.Margin = new Padding(4);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(12, 0, 0, 0);
            btn_Add.Size = new Size(240, 77);
            btn_Add.TabIndex = 21;
            btn_Add.TabStop = false;
            btn_Add.Text = "Agregar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_Add_Click;
            // 
            // dgw_Items
            // 
            dgw_Items.AllowUserToAddRows = false;
            dgw_Items.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Items.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgw_Items.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgw_Items.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Items.Columns.AddRange(new DataGridViewColumn[] { FormulaName, Unidades, Ganancia, PrecioUnidad, PrecioBruto, PrecioVenta, CreateDateTime, UpdateDateTime });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgw_Items.DefaultCellStyle = dataGridViewCellStyle4;
            dgw_Items.Dock = DockStyle.Fill;
            dgw_Items.EnableHeadersVisualStyles = false;
            dgw_Items.Location = new Point(20, 0);
            dgw_Items.MultiSelect = false;
            dgw_Items.Name = "dgw_Items";
            dgw_Items.ReadOnly = true;
            dgw_Items.RowHeadersWidth = 72;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Items.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgw_Items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Items.Size = new Size(1729, 598);
            dgw_Items.TabIndex = 2;
            dgw_Items.TabStop = false;
            // 
            // FormulaName
            // 
            FormulaName.DataPropertyName = "Name";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            FormulaName.DefaultCellStyle = dataGridViewCellStyle3;
            FormulaName.HeaderText = "Nombre";
            FormulaName.MinimumWidth = 9;
            FormulaName.Name = "FormulaName";
            FormulaName.ReadOnly = true;
            FormulaName.Width = 114;
            // 
            // Unidades
            // 
            Unidades.DataPropertyName = "Amount";
            Unidades.HeaderText = "Cantidad";
            Unidades.MinimumWidth = 9;
            Unidades.Name = "Unidades";
            Unidades.ReadOnly = true;
            Unidades.Width = 136;
            // 
            // Ganancia
            // 
            Ganancia.HeaderText = "Revenue";
            Ganancia.MinimumWidth = 9;
            Ganancia.Name = "Ganancia";
            Ganancia.ReadOnly = true;
            Ganancia.Width = 142;
            // 
            // PrecioUnidad
            // 
            PrecioUnidad.DataPropertyName = "UnitPrice";
            PrecioUnidad.HeaderText = "Ganancia";
            PrecioUnidad.MinimumWidth = 9;
            PrecioUnidad.Name = "PrecioUnidad";
            PrecioUnidad.ReadOnly = true;
            PrecioUnidad.Width = 152;
            // 
            // PrecioBruto
            // 
            PrecioBruto.DataPropertyName = "GrossPrice";
            PrecioBruto.HeaderText = "Precio Bruto";
            PrecioBruto.MinimumWidth = 9;
            PrecioBruto.Name = "PrecioBruto";
            PrecioBruto.ReadOnly = true;
            PrecioBruto.Width = 166;
            // 
            // PrecioVenta
            // 
            PrecioVenta.DataPropertyName = "SalePrice";
            PrecioVenta.HeaderText = "Precio de venta";
            PrecioVenta.MinimumWidth = 9;
            PrecioVenta.Name = "PrecioVenta";
            PrecioVenta.ReadOnly = true;
            PrecioVenta.Width = 152;
            // 
            // CreateDateTime
            // 
            CreateDateTime.DataPropertyName = "CreateDateTime";
            CreateDateTime.HeaderText = "Creado";
            CreateDateTime.MinimumWidth = 8;
            CreateDateTime.Name = "CreateDateTime";
            CreateDateTime.ReadOnly = true;
            CreateDateTime.Width = 133;
            // 
            // UpdateDateTime
            // 
            UpdateDateTime.DataPropertyName = "UpdateDateTime";
            UpdateDateTime.HeaderText = "Actualizado";
            UpdateDateTime.MinimumWidth = 8;
            UpdateDateTime.Name = "UpdateDateTime";
            UpdateDateTime.ReadOnly = true;
            UpdateDateTime.Width = 141;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = dgw_Items;
            waitControl1.Visible = false;
            // 
            // FormulaList
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1769, 862);
            Controls.Add(splitContainer2);
            Margin = new Padding(5);
            Name = "FormulaList";
            Text = "Formulas";
            Load += FormulaLista_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)filter_Tags).EndInit();
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox_search_by_tag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Items).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Remove;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Edit;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private GroupBox groupBox_search_by_tag;
        private SplitContainer splitContainer1;
        private CustomControllers.WindowsForm.CustomRadAutoCompleteBox filter_Tags;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_search;
        private CheckBox checkBox1;
        private CustomDataGridView dgw_Items;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Export;
        private DataGridViewTextBoxColumn FormulaName;
        private DataGridViewTextBoxColumn Unidades;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Ganancia;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn PrecioUnidad;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn PrecioBruto;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn PrecioVenta;
        private DataGridViewDateTimeColumn CreateDateTime;
        private DataGridViewDateTimeColumn UpdateDateTime;
        private SplitContainer splitContainer2;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft bt_Export_All;
        private ToolTip toolTip1;
    }
}