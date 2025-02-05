using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn;
using Prices.Calculation.Properties;

namespace Prices.Calculation.SearchTags
{
    partial class SearchTagsList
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchTagsList));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            groupBox2 = new GroupBox();
            btn_Remove = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Edit = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            dgw_SearchTags = new CustomDataGridView();
            ColumnName = new DataGridViewTextBoxColumn();
            CreateDateTime = new DataGridViewDateTimeColumn();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_SearchTags).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Edit);
            groupBox2.Controls.Add(btn_Add);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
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
            btn_Add.BackColor = Color.LimeGreen;
            btn_Add.BackgroundColor = Color.LimeGreen;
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
            // dgw_SearchTags
            // 
            dgw_SearchTags.AllowUserToAddRows = false;
            dgw_SearchTags.AllowUserToDeleteRows = false;
            dgw_SearchTags.AllowUserToOrderColumns = true;
            dgw_SearchTags.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgw_SearchTags.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgw_SearchTags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_SearchTags.Columns.AddRange(new DataGridViewColumn[] { ColumnName, CreateDateTime });
            resources.ApplyResources(dgw_SearchTags, "dgw_SearchTags");
            dgw_SearchTags.MultiSelect = false;
            dgw_SearchTags.Name = "dgw_SearchTags";
            dgw_SearchTags.ReadOnly = true;
            dgw_SearchTags.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_SearchTags.TabStop = false;
            // 
            // ColumnName
            // 
            ColumnName.DataPropertyName = "Name";
            resources.ApplyResources(ColumnName, "ColumnName");
            ColumnName.Name = "ColumnName";
            ColumnName.ReadOnly = true;
            // 
            // CreateDateTime
            // 
            CreateDateTime.DataPropertyName = "CreateDateTime";
            resources.ApplyResources(CreateDateTime, "CreateDateTime");
            CreateDateTime.Name = "CreateDateTime";
            CreateDateTime.ReadOnly = true;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = dgw_SearchTags;
            waitControl1.Visible = false;
            // 
            // SearchTagsList
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgw_SearchTags);
            Controls.Add(groupBox2);
            Name = "SearchTagsList";
            Load += SearchTagsList_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_SearchTags).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBox2;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Remove;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Edit;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private CustomDataGridView dgw_SearchTags;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private DataGridViewTextBoxColumn ColumnName;
        private DataGridViewDateTimeColumn CreateDateTime;
    }
}