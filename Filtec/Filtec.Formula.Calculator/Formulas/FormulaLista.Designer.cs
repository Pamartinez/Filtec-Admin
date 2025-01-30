using CustomControllers.WindowsForm.DataGridView;

namespace Filtec.Formula.Calculator.Formulas
{
    partial class FormulaLista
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
            groupBox2 = new GroupBox();
            groupBox_search_by_tag = new GroupBox();
            splitContainer1 = new SplitContainer();
            filter_Tags = new CustomControllers.WindowsForm.CustomRadAutoCompleteBox();
            btn_search = new CustomControllers.WindowsForm.Buttons.ImageButton();
            checkBox1 = new CheckBox();
            btn_Remove = new CustomControllers.WindowsForm.Buttons.ImageButton();
            btn_Edit = new CustomControllers.WindowsForm.Buttons.ImageButton();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButton();
            dgw_Products = new CustomDataGridView();
            MaterialName = new DataGridViewTextBoxColumn();
            Unidades = new DataGridViewTextBoxColumn();
            Ganancia = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PrecioBruto = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PrecioVenta = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PrecioUnidad = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            groupBox2.SuspendLayout();
            groupBox_search_by_tag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            filter_Tags.BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgw_Products).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(groupBox_search_by_tag);
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Edit);
            groupBox2.Controls.Add(btn_Add);
            groupBox2.Location = new Point(13, 13);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(1997, 263);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // groupBox_search_by_tag
            // 
            groupBox_search_by_tag.Controls.Add(splitContainer1);
            groupBox_search_by_tag.Location = new Point(1128, 28);
            groupBox_search_by_tag.Margin = new Padding(4);
            groupBox_search_by_tag.Name = "groupBox_search_by_tag";
            groupBox_search_by_tag.Padding = new Padding(4);
            groupBox_search_by_tag.Size = new Size(848, 216);
            groupBox_search_by_tag.TabIndex = 2;
            groupBox_search_by_tag.TabStop = false;
            groupBox_search_by_tag.Text = "Etiquetas de busqueda";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(4, 42);
            splitContainer1.Margin = new Padding(4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(filter_Tags);
            splitContainer1.Panel1.Padding = new Padding(12, 13, 12, 13);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btn_search);
            splitContainer1.Panel2.Controls.Add(checkBox1);
            splitContainer1.Size = new Size(840, 170);
            splitContainer1.SplitterDistance = 461;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 0;
            splitContainer1.TabStop = false;
            // 
            // filter_Tags
            // 
            filter_Tags.AutoCompleteOnly = true;
            filter_Tags.AutoCompleteSuggestMode = Telerik.WinControls.UI.SuggestMode.StartWiths;
            filter_Tags.BackColor = SystemColors.ControlLightLight;
            filter_Tags.Dock = DockStyle.Fill;
            filter_Tags.Location = new Point(12, 13);
            filter_Tags.Margin = new Padding(0);
            filter_Tags.Multiline = true;
            filter_Tags.Name = "filter_Tags";
            // 
            // 
            // 
            filter_Tags.RootElement.ControlBounds = new Rectangle(12, 13, 164, 26);
            filter_Tags.ShowClearButton = true;
            filter_Tags.Size = new Size(437, 144);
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
            btn_search.Location = new Point(34, 64);
            btn_search.Margin = new Padding(5);
            btn_search.Name = "btn_search";
            btn_search.Padding = new Padding(14, 0, 0, 0);
            btn_search.Size = new Size(301, 91);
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
            checkBox1.Location = new Point(34, 13);
            checkBox1.Margin = new Padding(4);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(191, 42);
            checkBox1.TabIndex = 0;
            checkBox1.TabStop = false;
            checkBox1.Text = "Auto Buscar";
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
            btn_Remove.Location = new Point(693, 57);
            btn_Remove.Margin = new Padding(5);
            btn_Remove.Name = "btn_Remove";
            btn_Remove.Padding = new Padding(14, 0, 0, 0);
            btn_Remove.Size = new Size(301, 91);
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
            btn_Edit.Location = new Point(365, 57);
            btn_Edit.Margin = new Padding(5);
            btn_Edit.Name = "btn_Edit";
            btn_Edit.Padding = new Padding(14, 0, 0, 0);
            btn_Edit.Size = new Size(301, 91);
            btn_Edit.TabIndex = 22;
            btn_Edit.TabStop = false;
            btn_Edit.Text = "Actualizar";
            btn_Edit.TextColor = Color.White;
            btn_Edit.UseVisualStyleBackColor = false;
            btn_Edit.Click += btn_Edit_Click;
            // 
            // btn_Add
            // 
            btn_Add.BackColor = Color.LimeGreen;
            btn_Add.BackgroundColor = Color.LimeGreen;
            btn_Add.BorderColor = Color.PaleVioletRed;
            btn_Add.BorderRadius = 10;
            btn_Add.BorderSize = 0;
            btn_Add.FlatStyle = FlatStyle.Flat;
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Properties.Resources.add_icon;
            btn_Add.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Add.Location = new Point(30, 57);
            btn_Add.Margin = new Padding(5);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(14, 0, 0, 0);
            btn_Add.Size = new Size(301, 91);
            btn_Add.TabIndex = 21;
            btn_Add.TabStop = false;
            btn_Add.Text = "Agregar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_Add_Click;
            // 
            // dgw_Products
            // 
            dgw_Products.AllowUserToAddRows = false;
            dgw_Products.AllowUserToDeleteRows = false;
            dgw_Products.AllowUserToOrderColumns = true;
            dgw_Products.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgw_Products.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Products.Columns.AddRange(new DataGridViewColumn[] { MaterialName, Unidades, Ganancia, PrecioBruto, PrecioVenta, PrecioUnidad });
            dgw_Products.Location = new Point(20, 302);
            dgw_Products.MultiSelect = false;
            dgw_Products.Name = "dgw_Products";
            dgw_Products.ReadOnly = true;
            dgw_Products.RowHeadersWidth = 72;
            dgw_Products.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Products.Size = new Size(1990, 690);
            dgw_Products.TabIndex = 2;
            dgw_Products.TabStop = false;
            // 
            // MaterialName
            // 
            MaterialName.DataPropertyName = "Name";
            MaterialName.HeaderText = "Nombre";
            MaterialName.MinimumWidth = 9;
            MaterialName.Name = "MaterialName";
            MaterialName.ReadOnly = true;
            MaterialName.Width = 160;
            // 
            // Unidades
            // 
            Unidades.DataPropertyName = "Cantidad";
            Unidades.HeaderText = "Cantidad";
            Unidades.MinimumWidth = 9;
            Unidades.Name = "Unidades";
            Unidades.ReadOnly = true;
            Unidades.Width = 167;
            // 
            // Ganancia
            // 
            Ganancia.HeaderText = "Ganancia";
            Ganancia.MinimumWidth = 9;
            Ganancia.Name = "Ganancia";
            Ganancia.ReadOnly = true;
            Ganancia.Width = 171;
            // 
            // PrecioBruto
            // 
            PrecioBruto.HeaderText = "Precio Bruto";
            PrecioBruto.MinimumWidth = 9;
            PrecioBruto.Name = "PrecioBruto";
            PrecioBruto.ReadOnly = true;
            PrecioBruto.Width = 210;
            // 
            // PrecioVenta
            // 
            PrecioVenta.HeaderText = "Precio Venta";
            PrecioVenta.MinimumWidth = 9;
            PrecioVenta.Name = "PrecioVenta";
            PrecioVenta.ReadOnly = true;
            PrecioVenta.Width = 212;
            // 
            // PrecioUnidad
            // 
            PrecioUnidad.HeaderText = "Precio Unidad";
            PrecioUnidad.MinimumWidth = 9;
            PrecioUnidad.Name = "PrecioUnidad";
            PrecioUnidad.ReadOnly = true;
            PrecioUnidad.Width = 231;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = dgw_Products;
            waitControl1.Visible = false;
            // 
            // FormulaLista
            // 
            AutoScaleDimensions = new SizeF(15F, 38F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2036, 1012);
            Controls.Add(dgw_Products);
            Controls.Add(groupBox2);
            Name = "FormulaLista";
            Text = "Formulas";
            Load += FormulaLista_Load;
            groupBox2.ResumeLayout(false);
            groupBox_search_by_tag.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            filter_Tags.EndInit();
            ((System.ComponentModel.ISupportInitialize)dgw_Products).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_Remove;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_Edit;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_Add;
        private GroupBox groupBox_search_by_tag;
        private SplitContainer splitContainer1;
        private CustomControllers.WindowsForm.CustomRadAutoCompleteBox filter_Tags;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_search;
        private CheckBox checkBox1;
        private CustomDataGridView dgw_Products;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private DataGridViewTextBoxColumn MaterialName;
        private DataGridViewTextBoxColumn Unidades;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Ganancia;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn PrecioBruto;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn PrecioVenta;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn PrecioUnidad;
    }
}