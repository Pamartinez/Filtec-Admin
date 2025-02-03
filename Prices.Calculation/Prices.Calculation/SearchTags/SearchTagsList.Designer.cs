using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.SuperValidator;
using Prices.Calculation.Materials;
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
            dgw_Products = new CustomDataGridView();
            Name = new DataGridViewTextBoxColumn();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Products).BeginInit();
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
            dgw_Products.Columns.AddRange(new DataGridViewColumn[] { Name });
            resources.ApplyResources(dgw_Products, "dgw_Products");
            dgw_Products.MultiSelect = false;
            dgw_Products.Name = "dgw_Products";
            dgw_Products.ReadOnly = true;
            dgw_Products.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Products.TabStop = false;
            // 
            // Name
            // 
            Name.DataPropertyName = "Name";
            resources.ApplyResources(Name, "Name");
            Name.Name = "Name";
            Name.ReadOnly = true;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = dgw_Products;
            waitControl1.Visible = false;
            // 
            // SearchTagsList
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgw_Products);
            Controls.Add(groupBox2);
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Products).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBox2;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Remove;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Edit;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private CustomDataGridView dgw_Products;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private DataGridViewTextBoxColumn Name;
    }
}