using CustomControllers.WindowsForm;

namespace Filtec.Formula.Calculator.Materials
{
    partial class FiltecMaterialsList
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
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            dgw_Items = new CustomControllers.WindowsForm.DataGridView.CustomDataGridView();
            LogicalId = new DataGridViewTextBoxColumn();
            MaterialName = new DataGridViewTextBoxColumn();
            Unidades = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            Monto = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            Price = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn();
            SupplierCount = new DataGridViewTextBoxColumn();
            CreateDateTime = new CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn();
            UpdateDateTime = new CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn();
            groupBox2 = new GroupBox();
            btn_Export = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Union = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            groupBox_search_by_tag = new GroupBox();
            splitContainer1 = new SplitContainer();
            filter_Tags = new CustomRadAutoCompleteBox();
            btn_search = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            checkBox1 = new CheckBox();
            btn_Remove = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Edit = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            waitControl1 = new WaitControl(components);
            splitContainer2 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgw_Items).BeginInit();
            groupBox2.SuspendLayout();
            groupBox_search_by_tag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)filter_Tags).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            SuspendLayout();
            // 
            // dgw_Items
            // 
            dgw_Items.AllowUserToAddRows = false;
            dgw_Items.AllowUserToDeleteRows = false;
            dataGridViewCellStyle15.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Items.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle15;
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle16.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle16.ForeColor = Color.White;
            dataGridViewCellStyle16.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = DataGridViewTriState.False;
            dgw_Items.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            dgw_Items.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Items.Columns.AddRange(new DataGridViewColumn[] { LogicalId, MaterialName, Unidades, Monto, Price, SupplierCount, CreateDateTime, UpdateDateTime });
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle20.BackColor = Color.White;
            dataGridViewCellStyle20.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle20.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle20.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = DataGridViewTriState.False;
            dgw_Items.DefaultCellStyle = dataGridViewCellStyle20;
            dgw_Items.Dock = DockStyle.Fill;
            dgw_Items.EnableHeadersVisualStyles = false;
            dgw_Items.Location = new Point(20, 0);
            dgw_Items.MultiSelect = false;
            dgw_Items.Name = "dgw_Items";
            dgw_Items.ReadOnly = true;
            dgw_Items.RowHeadersWidth = 62;
            dataGridViewCellStyle21.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Items.RowsDefaultCellStyle = dataGridViewCellStyle21;
            dgw_Items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Items.Size = new Size(1729, 598);
            dgw_Items.TabIndex = 4;
            dgw_Items.TabStop = false;
            // 
            // LogicalId
            // 
            LogicalId.DataPropertyName = "LogicalId";
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            LogicalId.DefaultCellStyle = dataGridViewCellStyle17;
            LogicalId.HeaderText = "Codigo";
            LogicalId.MinimumWidth = 8;
            LogicalId.Name = "LogicalId";
            LogicalId.ReadOnly = true;
            LogicalId.Width = 150;
            // 
            // MaterialName
            // 
            MaterialName.DataPropertyName = "Name";
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleLeft;
            MaterialName.DefaultCellStyle = dataGridViewCellStyle18;
            MaterialName.HeaderText = "Nombre";
            MaterialName.MinimumWidth = 8;
            MaterialName.Name = "MaterialName";
            MaterialName.ReadOnly = true;
            MaterialName.Width = 150;
            // 
            // Unidades
            // 
            Unidades.DataPropertyName = "UnitSymbol";
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleLeft;
            Unidades.DefaultCellStyle = dataGridViewCellStyle19;
            Unidades.HeaderText = "Unidades";
            Unidades.MinimumWidth = 8;
            Unidades.Name = "Unidades";
            Unidades.ReadOnly = true;
            Unidades.Width = 150;
            // 
            // Monto
            // 
            Monto.DataPropertyName = "Amount";
            Monto.HeaderText = "Cantidad";
            Monto.MinimumWidth = 8;
            Monto.Name = "Monto";
            Monto.ReadOnly = true;
            Monto.Width = 150;
            // 
            // Price
            // 
            Price.DataPropertyName = "Price";
            Price.HeaderText = "Precio";
            Price.MinimumWidth = 8;
            Price.Name = "Price";
            Price.ReadOnly = true;
            Price.Width = 150;
            // 
            // SupplierCount
            // 
            SupplierCount.DataPropertyName = "SupplierCount";
            SupplierCount.HeaderText = "Proveedoras";
            SupplierCount.MinimumWidth = 8;
            SupplierCount.Name = "SupplierCount";
            SupplierCount.ReadOnly = true;
            SupplierCount.Width = 150;
            // 
            // CreateDateTime
            // 
            CreateDateTime.DataPropertyName = "CreateDateTime";
            CreateDateTime.HeaderText = "Creado";
            CreateDateTime.MinimumWidth = 8;
            CreateDateTime.Name = "CreateDateTime";
            CreateDateTime.ReadOnly = true;
            CreateDateTime.Width = 150;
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
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_Export);
            groupBox2.Controls.Add(btn_Union);
            groupBox2.Controls.Add(groupBox_search_by_tag);
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Edit);
            groupBox2.Controls.Add(btn_Add);
            groupBox2.Location = new Point(10, 11);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1731, 221);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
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
            btn_Export.Location = new Point(10, 127);
            btn_Export.Margin = new Padding(4);
            btn_Export.Name = "btn_Export";
            btn_Export.Padding = new Padding(12, 0, 0, 0);
            btn_Export.Size = new Size(240, 77);
            btn_Export.TabIndex = 26;
            btn_Export.TabStop = false;
            btn_Export.Text = "Exportar";
            btn_Export.TextColor = Color.White;
            btn_Export.UseVisualStyleBackColor = false;
            btn_Export.Click += btn_Export_Click;
            // 
            // btn_Union
            // 
            btn_Union.BackColor = Color.SeaGreen;
            btn_Union.BackgroundColor = Color.SeaGreen;
            btn_Union.BorderColor = Color.PaleVioletRed;
            btn_Union.BorderRadius = 10;
            btn_Union.BorderSize = 0;
            btn_Union.Enabled = false;
            btn_Union.FlatStyle = FlatStyle.Flat;
            btn_Union.ForeColor = Color.White;
            btn_Union.Image = Properties.Resources.formula_small;
            btn_Union.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Union.ImeMode = ImeMode.NoControl;
            btn_Union.Location = new Point(265, 127);
            btn_Union.Margin = new Padding(4);
            btn_Union.Name = "btn_Union";
            btn_Union.Padding = new Padding(12, 0, 0, 0);
            btn_Union.Size = new Size(240, 77);
            btn_Union.TabIndex = 24;
            btn_Union.TabStop = false;
            btn_Union.Text = "Formulas";
            btn_Union.TextColor = Color.White;
            btn_Union.UseVisualStyleBackColor = false;
            btn_Union.Click += btn_Union_Click;
            // 
            // groupBox_search_by_tag
            // 
            groupBox_search_by_tag.Controls.Add(splitContainer1);
            groupBox_search_by_tag.Location = new Point(1033, 24);
            groupBox_search_by_tag.Name = "groupBox_search_by_tag";
            groupBox_search_by_tag.Size = new Size(686, 182);
            groupBox_search_by_tag.TabIndex = 2;
            groupBox_search_by_tag.TabStop = false;
            groupBox_search_by_tag.Text = "Etiquetas de busqueda";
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
            filter_Tags.AutoCompleteValueMember = "Id";
            filter_Tags.Dock = DockStyle.Fill;
            filter_Tags.Location = new Point(10, 11);
            filter_Tags.Margin = new Padding(0);
            filter_Tags.Multiline = true;
            filter_Tags.Name = "filter_Tags";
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
            btn_search.ImeMode = ImeMode.NoControl;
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
            checkBox1.ImeMode = ImeMode.NoControl;
            checkBox1.Location = new Point(29, 11);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(270, 36);
            checkBox1.TabIndex = 0;
            checkBox1.TabStop = false;
            checkBox1.Text = "Búsqueda automática";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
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
            btn_Remove.ImeMode = ImeMode.NoControl;
            btn_Remove.Location = new Point(520, 30);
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
            btn_Edit.ImeMode = ImeMode.NoControl;
            btn_Edit.Location = new Point(265, 30);
            btn_Edit.Margin = new Padding(4);
            btn_Edit.Name = "btn_Edit";
            btn_Edit.Padding = new Padding(12, 0, 0, 0);
            btn_Edit.Size = new Size(231, 77);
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
            btn_Add.ImeMode = ImeMode.NoControl;
            btn_Add.Location = new Point(10, 30);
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
            // waitControl1
            // 
            waitControl1.SelectControl = dgw_Items;
            waitControl1.Visible = false;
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
            splitContainer2.TabIndex = 5;
            // 
            // FiltecMaterialsList
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1769, 862);
            Controls.Add(splitContainer2);
            Name = "FiltecMaterialsList";
            Text = "Materiales";
            Load += MaterialesLista_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgw_Items).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox_search_by_tag.ResumeLayout(false);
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
            ResumeLayout(false);
        }

        #endregion

        private CustomControllers.WindowsForm.DataGridView.CustomDataGridView dgw_Items;
        private GroupBox groupBox2;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Union;
        private GroupBox groupBox_search_by_tag;
        private SplitContainer splitContainer1;
        private CustomControllers.WindowsForm.CustomRadAutoCompleteBox filter_Tags;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_search;
        private CheckBox checkBox1;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Remove;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Edit;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private WaitControl waitControl1;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Export;
        private DataGridViewTextBoxColumn LogicalId;
        private DataGridViewTextBoxColumn MaterialName;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Unidades;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Monto;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn Price;
        private DataGridViewTextBoxColumn SupplierCount;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn CreateDateTime;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn.DataGridViewDateTimeColumn UpdateDateTime;
        private SplitContainer splitContainer2;
    }
}