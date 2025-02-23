using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn;
using Prices.Calculation.Properties;

namespace Prices.Calculation.Materials
{
    partial class MaterialsList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialsList));
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            filter_Tags = new CustomControllers.WindowsForm.CustomRadAutoCompleteBox();
            btn_search = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            checkBox1 = new CheckBox();
            splitContainer2 = new SplitContainer();
            groupBox2 = new GroupBox();
            btn_Union = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            groupBox_search_by_tag = new GroupBox();
            btn_Remove = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Edit = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            dgw_Items = new CustomDataGridView();
            MaterialName = new DataGridViewTextBoxColumn();
            Unidades = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            Monto = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            Price = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn();
            CreateDateTime = new DataGridViewDateTimeColumn();
            UpdateDateTime = new DataGridViewDateTimeColumn();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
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
            filter_Tags.AutoCompleteValueMember = "Id";
            resources.ApplyResources(filter_Tags, "filter_Tags");
            filter_Tags.Multiline = true;
            filter_Tags.Name = "filter_Tags";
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
            btn_search.Image = Resources.search_icon;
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
            // splitContainer2
            // 
            resources.ApplyResources(splitContainer2, "splitContainer2");
            splitContainer2.FixedPanel = FixedPanel.Panel1;
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(groupBox2);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(dgw_Items);
            resources.ApplyResources(splitContainer2.Panel2, "splitContainer2.Panel2");
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_Union);
            groupBox2.Controls.Add(groupBox_search_by_tag);
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Edit);
            groupBox2.Controls.Add(btn_Add);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
            // 
            // btn_Union
            // 
            btn_Union.BackColor = Color.SeaGreen;
            btn_Union.BackgroundColor = Color.SeaGreen;
            btn_Union.BorderColor = Color.PaleVioletRed;
            btn_Union.BorderRadius = 10;
            btn_Union.BorderSize = 0;
            resources.ApplyResources(btn_Union, "btn_Union");
            btn_Union.ForeColor = Color.White;
            btn_Union.Image = Resources._2912614;
            btn_Union.Name = "btn_Union";
            btn_Union.TabStop = false;
            btn_Union.TextColor = Color.White;
            btn_Union.UseVisualStyleBackColor = false;
            btn_Union.Click += btn_Union_Click;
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
            btn_Remove.Image = Resources.delete_icon;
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
            btn_Edit.Image = Resources.edit_icon;
            btn_Edit.Name = "btn_Edit";
            btn_Edit.TabStop = false;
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
            resources.ApplyResources(btn_Add, "btn_Add");
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Resources.add_icon;
            btn_Add.Name = "btn_Add";
            btn_Add.TabStop = false;
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_Add_Click;
            // 
            // dgw_Items
            // 
            dgw_Items.AllowUserToAddRows = false;
            dgw_Items.AllowUserToDeleteRows = false;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Items.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgw_Items.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgw_Items.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Items.Columns.AddRange(new DataGridViewColumn[] { MaterialName, Unidades, Monto, Price, CreateDateTime, UpdateDateTime });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle9.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgw_Items.DefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(dgw_Items, "dgw_Items");
            dgw_Items.EnableHeadersVisualStyles = false;
            dgw_Items.MultiSelect = false;
            dgw_Items.Name = "dgw_Items";
            dgw_Items.ReadOnly = true;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Items.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgw_Items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Items.TabStop = false;
            // 
            // MaterialName
            // 
            MaterialName.DataPropertyName = "Name";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            MaterialName.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(MaterialName, "MaterialName");
            MaterialName.Name = "MaterialName";
            MaterialName.ReadOnly = true;
            // 
            // Unidades
            // 
            Unidades.DataPropertyName = "UnitSymbol";
            resources.ApplyResources(Unidades, "Unidades");
            Unidades.Name = "Unidades";
            Unidades.ReadOnly = true;
            // 
            // Monto
            // 
            Monto.DataPropertyName = "Amount";
            resources.ApplyResources(Monto, "Monto");
            Monto.Name = "Monto";
            Monto.ReadOnly = true;
            // 
            // Price
            // 
            Price.DataPropertyName = "Price";
            resources.ApplyResources(Price, "Price");
            Price.Name = "Price";
            Price.ReadOnly = true;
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
            waitControl1.SelectControl = dgw_Items;
            waitControl1.Visible = false;
            // 
            // MaterialsList
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer2);
            Name = "MaterialsList";
            Load += MaterialesLista_Load;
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
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Union;
        private DataGridViewTextBoxColumn MaterialName;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Unidades;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn Monto;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn Price;
        private DataGridViewDateTimeColumn CreateDateTime;
        private DataGridViewDateTimeColumn UpdateDateTime;
        private SplitContainer splitContainer2;
    }
}