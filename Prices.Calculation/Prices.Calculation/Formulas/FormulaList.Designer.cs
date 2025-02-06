using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn;

namespace Prices.Calculation.Formulas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormulaList));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            filter_Tags = new CustomControllers.WindowsForm.CustomRadAutoCompleteBox();
            btn_search = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            checkBox1 = new CheckBox();
            groupBox2 = new GroupBox();
            imageButtonMiddleLeft1 = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            groupBox_search_by_tag = new GroupBox();
            btn_Remove = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Edit = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            dgw_Products = new CustomDataGridView();
            MaterialName = new DataGridViewTextBoxColumn();
            Unidades = new DataGridViewTextBoxColumn();
            Ganancia = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PrecioUnidad = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PrecioBruto = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            PrecioVenta = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            CreateDateTime = new DataGridViewDateTimeColumn();
            UpdateDateTime = new DataGridViewDateTimeColumn();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            saveFileDialog1 = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)filter_Tags).BeginInit();
            groupBox2.SuspendLayout();
            groupBox_search_by_tag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Products).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(splitContainer1, "splitContainer1");
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(filter_Tags);
            resources.ApplyResources(splitContainer1.Panel1, "splitContainer1.Panel1");
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btn_search);
            splitContainer1.Panel2.Controls.Add(checkBox1);
            splitContainer1.TabStop = false;
            // 
            // filter_Tags
            // 
            filter_Tags.AutoCompleteDisplayMember = "Name";
            filter_Tags.AutoCompleteOnly = true;
            filter_Tags.AutoCompleteSuggestMode = Telerik.WinControls.UI.SuggestMode.StartWiths;
            filter_Tags.AutoCompleteValueMember = "Id";
            filter_Tags.BackColor = SystemColors.ControlLightLight;
            resources.ApplyResources(filter_Tags, "filter_Tags");
            filter_Tags.Multiline = true;
            filter_Tags.Name = "filter_Tags";
            // 
            // 
            // 
            filter_Tags.RootElement.ControlBounds = new Rectangle(10, 11, 380, 122);
            filter_Tags.ShowClearButton = true;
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
            resources.ApplyResources(btn_search, "btn_search");
            btn_search.ForeColor = Color.White;
            btn_search.Image = Properties.Resources.search_icon;
            btn_search.Name = "btn_search";
            btn_search.TabStop = false;
            btn_search.TextColor = Color.White;
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += btn_search_Click;
            // 
            // checkBox1
            // 
            resources.ApplyResources(checkBox1, "checkBox1");
            checkBox1.Name = "checkBox1";
            checkBox1.TabStop = false;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(imageButtonMiddleLeft1);
            groupBox2.Controls.Add(groupBox_search_by_tag);
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Edit);
            groupBox2.Controls.Add(btn_Add);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
            // 
            // imageButtonMiddleLeft1
            // 
            imageButtonMiddleLeft1.BackColor = Color.MediumSlateBlue;
            imageButtonMiddleLeft1.BackgroundColor = Color.MediumSlateBlue;
            imageButtonMiddleLeft1.BorderColor = Color.PaleVioletRed;
            imageButtonMiddleLeft1.BorderRadius = 10;
            imageButtonMiddleLeft1.BorderSize = 0;
            imageButtonMiddleLeft1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(imageButtonMiddleLeft1, "imageButtonMiddleLeft1");
            imageButtonMiddleLeft1.ForeColor = Color.White;
            imageButtonMiddleLeft1.Name = "imageButtonMiddleLeft1";
            imageButtonMiddleLeft1.TabStop = false;
            imageButtonMiddleLeft1.TextColor = Color.White;
            imageButtonMiddleLeft1.UseVisualStyleBackColor = false;
            imageButtonMiddleLeft1.Click += imageButtonMiddleLeft1_Click;
            // 
            // groupBox_search_by_tag
            // 
            groupBox_search_by_tag.Controls.Add(splitContainer1);
            resources.ApplyResources(groupBox_search_by_tag, "groupBox_search_by_tag");
            groupBox_search_by_tag.Name = "groupBox_search_by_tag";
            groupBox_search_by_tag.TabStop = false;
            // 
            // btn_Remove
            // 
            btn_Remove.BackColor = Color.OrangeRed;
            btn_Remove.BackgroundColor = Color.OrangeRed;
            btn_Remove.BorderColor = Color.PaleVioletRed;
            btn_Remove.BorderRadius = 10;
            btn_Remove.BorderSize = 0;
            resources.ApplyResources(btn_Remove, "btn_Remove");
            btn_Remove.ForeColor = Color.White;
            btn_Remove.Image = Properties.Resources.delete_icon;
            btn_Remove.Name = "btn_Remove";
            btn_Remove.TabStop = false;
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
            resources.ApplyResources(btn_Edit, "btn_Edit");
            btn_Edit.ForeColor = Color.White;
            btn_Edit.Image = Properties.Resources.edit_icon;
            btn_Edit.Name = "btn_Edit";
            btn_Edit.TabStop = false;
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
            resources.ApplyResources(btn_Add, "btn_Add");
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Properties.Resources.add_icon;
            btn_Add.Name = "btn_Add";
            btn_Add.TabStop = false;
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
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgw_Products.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgw_Products.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Products.Columns.AddRange(new DataGridViewColumn[] { MaterialName, Unidades, Ganancia, PrecioUnidad, PrecioBruto, PrecioVenta, CreateDateTime, UpdateDateTime });
            resources.ApplyResources(dgw_Products, "dgw_Products");
            dgw_Products.MultiSelect = false;
            dgw_Products.Name = "dgw_Products";
            dgw_Products.ReadOnly = true;
            dgw_Products.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Products.TabStop = false;
            // 
            // MaterialName
            // 
            MaterialName.DataPropertyName = "Name";
            resources.ApplyResources(MaterialName, "MaterialName");
            MaterialName.Name = "MaterialName";
            MaterialName.ReadOnly = true;
            // 
            // Unidades
            // 
            Unidades.DataPropertyName = "Amount";
            resources.ApplyResources(Unidades, "Unidades");
            Unidades.Name = "Unidades";
            Unidades.ReadOnly = true;
            // 
            // Ganancia
            // 
            resources.ApplyResources(Ganancia, "Ganancia");
            Ganancia.Name = "Ganancia";
            Ganancia.ReadOnly = true;
            // 
            // PrecioUnidad
            // 
            resources.ApplyResources(PrecioUnidad, "PrecioUnidad");
            PrecioUnidad.Name = "PrecioUnidad";
            PrecioUnidad.ReadOnly = true;
            // 
            // PrecioBruto
            // 
            resources.ApplyResources(PrecioBruto, "PrecioBruto");
            PrecioBruto.Name = "PrecioBruto";
            PrecioBruto.ReadOnly = true;
            // 
            // PrecioVenta
            // 
            resources.ApplyResources(PrecioVenta, "PrecioVenta");
            PrecioVenta.Name = "PrecioVenta";
            PrecioVenta.ReadOnly = true;
            // 
            // CreateDateTime
            // 
            CreateDateTime.DataPropertyName = "CreateDateTime";
            resources.ApplyResources(CreateDateTime, "CreateDateTime");
            CreateDateTime.Name = "CreateDateTime";
            CreateDateTime.ReadOnly = true;
            // 
            // UpdateDateTime
            // 
            UpdateDateTime.DataPropertyName = "UpdateDateTime";
            resources.ApplyResources(UpdateDateTime, "UpdateDateTime");
            UpdateDateTime.Name = "UpdateDateTime";
            UpdateDateTime.ReadOnly = true;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = dgw_Products;
            waitControl1.Visible = false;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.DefaultExt = "xlsx";
            resources.ApplyResources(saveFileDialog1, "saveFileDialog1");
            // 
            // FormulaList
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgw_Products);
            Controls.Add(groupBox2);
            Name = "FormulaList";
            Load += FormulaLista_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)filter_Tags).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox_search_by_tag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Products).EndInit();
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
        private CustomDataGridView dgw_Products;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private DataGridViewTextBoxColumn MaterialName;
        private DataGridViewTextBoxColumn Unidades;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Ganancia;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn PrecioBruto;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn PrecioVenta;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn PrecioUnidad;
        private DataGridViewDateTimeColumn CreateDateTime;
        private DataGridViewDateTimeColumn UpdateDateTime;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft imageButtonMiddleLeft1;
        private SaveFileDialog saveFileDialog1;
    }
}