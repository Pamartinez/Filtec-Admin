namespace Filtec.Formula.Calculator.Suppliers
{
    partial class SupplierComponent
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle31 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle32 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle34 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle35 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle33 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            groupBox4 = new GroupBox();
            btn_DetailsSuppliers = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_BorrarSuppliers = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_AgregarSuppliers = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            dgw_Suppliers = new CustomControllers.WindowsForm.DataGridView.CustomDataGridView();
            SuppliersName = new DataGridViewTextBoxColumn();
            Contatctos = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Suppliers).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.IsSplitterFixed = true;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox4);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgw_Suppliers);
            splitContainer1.Panel2.Padding = new Padding(20, 10, 20, 20);
            splitContainer1.Size = new Size(950, 993);
            splitContainer1.SplitterDistance = 162;
            splitContainer1.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_DetailsSuppliers);
            groupBox4.Controls.Add(btn_BorrarSuppliers);
            groupBox4.Controls.Add(btn_AgregarSuppliers);
            groupBox4.Location = new Point(21, 7);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(922, 153);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            // 
            // btn_DetailsSuppliers
            // 
            btn_DetailsSuppliers.BackColor = Color.OliveDrab;
            btn_DetailsSuppliers.BackgroundColor = Color.OliveDrab;
            btn_DetailsSuppliers.BorderColor = Color.PaleVioletRed;
            btn_DetailsSuppliers.BorderRadius = 10;
            btn_DetailsSuppliers.BorderSize = 0;
            btn_DetailsSuppliers.Enabled = false;
            btn_DetailsSuppliers.FlatStyle = FlatStyle.Flat;
            btn_DetailsSuppliers.ForeColor = Color.White;
            btn_DetailsSuppliers.Image = Properties.Resources.info;
            btn_DetailsSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btn_DetailsSuppliers.Location = new Point(606, 48);
            btn_DetailsSuppliers.Margin = new Padding(4);
            btn_DetailsSuppliers.Name = "btn_DetailsSuppliers";
            btn_DetailsSuppliers.Padding = new Padding(12, 0, 0, 0);
            btn_DetailsSuppliers.Size = new Size(261, 77);
            btn_DetailsSuppliers.TabIndex = 24;
            btn_DetailsSuppliers.TabStop = false;
            btn_DetailsSuppliers.Text = "Detalles";
            btn_DetailsSuppliers.TextColor = Color.White;
            btn_DetailsSuppliers.UseVisualStyleBackColor = false;
            btn_DetailsSuppliers.Click += btn_DetailsSuppliers_Click;
            // 
            // btn_BorrarSuppliers
            // 
            btn_BorrarSuppliers.BackColor = Color.OrangeRed;
            btn_BorrarSuppliers.BackgroundColor = Color.OrangeRed;
            btn_BorrarSuppliers.BorderColor = Color.PaleVioletRed;
            btn_BorrarSuppliers.BorderRadius = 10;
            btn_BorrarSuppliers.BorderSize = 0;
            btn_BorrarSuppliers.Enabled = false;
            btn_BorrarSuppliers.FlatStyle = FlatStyle.Flat;
            btn_BorrarSuppliers.ForeColor = Color.White;
            btn_BorrarSuppliers.Image = Properties.Resources.delete_icon;
            btn_BorrarSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btn_BorrarSuppliers.Location = new Point(316, 48);
            btn_BorrarSuppliers.Margin = new Padding(4);
            btn_BorrarSuppliers.Name = "btn_BorrarSuppliers";
            btn_BorrarSuppliers.Padding = new Padding(12, 0, 0, 0);
            btn_BorrarSuppliers.Size = new Size(261, 77);
            btn_BorrarSuppliers.TabIndex = 23;
            btn_BorrarSuppliers.TabStop = false;
            btn_BorrarSuppliers.Text = "Borrar";
            btn_BorrarSuppliers.TextColor = Color.White;
            btn_BorrarSuppliers.UseVisualStyleBackColor = false;
            btn_BorrarSuppliers.Click += btn_BorrarSuppliers_Click;
            // 
            // btn_AgregarSuppliers
            // 
            btn_AgregarSuppliers.BackColor = Color.DeepSkyBlue;
            btn_AgregarSuppliers.BackgroundColor = Color.DeepSkyBlue;
            btn_AgregarSuppliers.BorderColor = Color.PaleVioletRed;
            btn_AgregarSuppliers.BorderRadius = 10;
            btn_AgregarSuppliers.BorderSize = 0;
            btn_AgregarSuppliers.FlatStyle = FlatStyle.Flat;
            btn_AgregarSuppliers.ForeColor = Color.White;
            btn_AgregarSuppliers.Image = Properties.Resources.add_icon;
            btn_AgregarSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btn_AgregarSuppliers.Location = new Point(26, 48);
            btn_AgregarSuppliers.Margin = new Padding(4);
            btn_AgregarSuppliers.Name = "btn_AgregarSuppliers";
            btn_AgregarSuppliers.Padding = new Padding(12, 0, 0, 0);
            btn_AgregarSuppliers.Size = new Size(261, 77);
            btn_AgregarSuppliers.TabIndex = 21;
            btn_AgregarSuppliers.TabStop = false;
            btn_AgregarSuppliers.Text = "Agregar";
            btn_AgregarSuppliers.TextColor = Color.White;
            btn_AgregarSuppliers.UseVisualStyleBackColor = false;
            btn_AgregarSuppliers.Click += btn_AgregarSuppliers_Click;
            // 
            // dgw_Suppliers
            // 
            dgw_Suppliers.AllowUserToAddRows = false;
            dgw_Suppliers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle31.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Suppliers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle31;
            dataGridViewCellStyle32.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle32.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle32.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle32.ForeColor = Color.White;
            dataGridViewCellStyle32.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle32.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle32.WrapMode = DataGridViewTriState.False;
            dgw_Suppliers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle32;
            dgw_Suppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Suppliers.Columns.AddRange(new DataGridViewColumn[] { SuppliersName, Contatctos });
            dataGridViewCellStyle34.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle34.BackColor = Color.White;
            dataGridViewCellStyle34.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle34.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle34.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle34.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle34.WrapMode = DataGridViewTriState.False;
            dgw_Suppliers.DefaultCellStyle = dataGridViewCellStyle34;
            dgw_Suppliers.Dock = DockStyle.Fill;
            dgw_Suppliers.EnableHeadersVisualStyles = false;
            dgw_Suppliers.Location = new Point(20, 10);
            dgw_Suppliers.MultiSelect = false;
            dgw_Suppliers.Name = "dgw_Suppliers";
            dgw_Suppliers.ReadOnly = true;
            dgw_Suppliers.RowHeadersWidth = 72;
            dataGridViewCellStyle35.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Suppliers.RowsDefaultCellStyle = dataGridViewCellStyle35;
            dgw_Suppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Suppliers.Size = new Size(910, 797);
            dgw_Suppliers.TabIndex = 6;
            dgw_Suppliers.TabStop = false;
            // 
            // SuppliersName
            // 
            SuppliersName.DataPropertyName = "Name";
            dataGridViewCellStyle33.Alignment = DataGridViewContentAlignment.MiddleLeft;
            SuppliersName.DefaultCellStyle = dataGridViewCellStyle33;
            SuppliersName.HeaderText = "Name";
            SuppliersName.MinimumWidth = 9;
            SuppliersName.Name = "SuppliersName";
            SuppliersName.ReadOnly = true;
            SuppliersName.Width = 117;
            // 
            // Contatctos
            // 
            Contatctos.DataPropertyName = "ContactsCount";
            Contatctos.HeaderText = "Contatctos";
            Contatctos.MinimumWidth = 8;
            Contatctos.Name = "Contatctos";
            Contatctos.ReadOnly = true;
            Contatctos.Width = 150;
            // 
            // SupplierComponent
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Name = "SupplierComponent";
            Size = new Size(950, 993);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Suppliers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox groupBox4;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_DetailsSuppliers;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_BorrarSuppliers;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_AgregarSuppliers;
        private CustomControllers.WindowsForm.DataGridView.CustomDataGridView dgw_Suppliers;
        private DataGridViewTextBoxColumn SuppliersName;
        private DataGridViewTextBoxColumn Contatctos;
    }
}
