using CustomControllers.WindowsForm.DataGridView;
using CustomControllers.WindowsForm.DataGridView.DataGridViewDateTimeColumn;
using Filtec.Formula.Calculator.Properties;

namespace Filtec.Formula.Calculator.SearchTags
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
            if (disposing && (components is not null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            splitContainer2 = new SplitContainer();
            groupBox2 = new GroupBox();
            btn_Remove = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Edit = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            UpdateDateTime = new DataGridViewDateTimeColumn();
            dgw_Items = new CustomDataGridView();
            ColumnName = new DataGridViewTextBoxColumn();
            CreateDateTime = new DataGridViewDateTimeColumn();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Items).BeginInit();
            SuspendLayout();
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
            splitContainer2.Size = new Size(1765, 852);
            splitContainer2.SplitterDistance = 240;
            splitContainer2.TabIndex = 5;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Edit);
            groupBox2.Controls.Add(btn_Add);
            groupBox2.Location = new Point(11, 11);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1731, 221);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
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
            btn_Remove.Image = Resources.delete_icon;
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
            btn_Edit.Image = Resources.edit_icon;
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
            btn_Add.Image = Resources.add_icon;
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
            btn_Add.Enabled = true;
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
            dgw_Items.Columns.AddRange(new DataGridViewColumn[] { ColumnName, CreateDateTime, UpdateDateTime });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgw_Items.DefaultCellStyle = dataGridViewCellStyle3;
            dgw_Items.Dock = DockStyle.Fill;
            dgw_Items.EnableHeadersVisualStyles = false;
            dgw_Items.Location = new Point(20, 0);
            dgw_Items.MultiSelect = false;
            dgw_Items.Name = "dgw_Items";
            dgw_Items.ReadOnly = true;
            dgw_Items.RowHeadersWidth = 72;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Items.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgw_Items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Items.Size = new Size(1725, 588);
            dgw_Items.TabIndex = 2;
            dgw_Items.TabStop = false;
            // 
            // ColumnName
            // 
            ColumnName.DataPropertyName = "Name";
            ColumnName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ColumnName.HeaderText = "Nombre";
            ColumnName.MinimumWidth = 8;
            ColumnName.Name = "ColumnName";
            ColumnName.ReadOnly = true;
            ColumnName.Width = 114;
            // 
            // CreateDateTime
            // 
            CreateDateTime.DataPropertyName = "CreateDateTime";
            CreateDateTime.HeaderText = "Creado";
            CreateDateTime.MinimumWidth = 8;
            CreateDateTime.Name = "CreateDateTime";
            CreateDateTime.ReadOnly = true;
            CreateDateTime.Width = 133;

            UpdateDateTime.DataPropertyName = "UpdateDateTime";
            UpdateDateTime.HeaderText = "Actualizado";
            UpdateDateTime.MinimumWidth = 8;
            UpdateDateTime.Name = "UpdateDateTime";
            UpdateDateTime.ReadOnly = true;
            UpdateDateTime.Width = 173;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = dgw_Items;
            waitControl1.Visible = false;
            // 
            // SearchTagsList
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1765, 852);
            Controls.Add(splitContainer2);
            Name = "SearchTagsList";
            Text = "Etiquetas de Busqueda";
            Load += SearchTagsList_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Items).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBox2;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Remove;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Edit;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private CustomDataGridView dgw_Items;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private DataGridViewTextBoxColumn ColumnName;
        private DataGridViewDateTimeColumn CreateDateTime;
        private SplitContainer splitContainer2;
        private DataGridViewDateTimeColumn UpdateDateTime;
    }
}