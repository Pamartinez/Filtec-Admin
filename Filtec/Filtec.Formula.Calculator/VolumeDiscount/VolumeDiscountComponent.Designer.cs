namespace Filtec.Formula.Calculator.VolumeDiscount
{
    partial class VolumeDiscountComponent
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            groupBox4 = new GroupBox();
            btn_BorrarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_ActualizarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_AgregarDescuento = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            dgw_Discounts = new CustomControllers.WindowsForm.DataGridView.CustomDataGridView();
            DesdeColumn = new DataGridViewTextBoxColumn();
            HastaColumn = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn();
            DescuentoColumn = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxPercentageColumn.DataGridViewTextBoxPercentageColumn();
            PriceColumn = new CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgw_Discounts).BeginInit();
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
            splitContainer1.Panel2.Controls.Add(dgw_Discounts);
            splitContainer1.Panel2.Padding = new Padding(20, 10, 20, 20);
            splitContainer1.Size = new Size(950, 993);
            splitContainer1.SplitterDistance = 162;
            splitContainer1.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_BorrarDescuento);
            groupBox4.Controls.Add(btn_ActualizarDescuento);
            groupBox4.Controls.Add(btn_AgregarDescuento);
            groupBox4.Location = new Point(21, 7);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(922, 153);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            // 
            // btn_BorrarDescuento
            // 
            btn_BorrarDescuento.BackColor = Color.OrangeRed;
            btn_BorrarDescuento.BackgroundColor = Color.OrangeRed;
            btn_BorrarDescuento.BorderColor = Color.PaleVioletRed;
            btn_BorrarDescuento.BorderRadius = 10;
            btn_BorrarDescuento.BorderSize = 0;
            btn_BorrarDescuento.Enabled = false;
            btn_BorrarDescuento.FlatStyle = FlatStyle.Flat;
            btn_BorrarDescuento.ForeColor = Color.White;
            btn_BorrarDescuento.Image = Properties.Resources.delete_icon;
            btn_BorrarDescuento.ImageAlign = ContentAlignment.MiddleLeft;
            btn_BorrarDescuento.Location = new Point(606, 48);
            btn_BorrarDescuento.Margin = new Padding(4);
            btn_BorrarDescuento.Name = "btn_BorrarDescuento";
            btn_BorrarDescuento.Padding = new Padding(12, 0, 0, 0);
            btn_BorrarDescuento.Size = new Size(261, 77);
            btn_BorrarDescuento.TabIndex = 23;
            btn_BorrarDescuento.TabStop = false;
            btn_BorrarDescuento.Text = "Borrar";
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
            btn_ActualizarDescuento.Enabled = false;
            btn_ActualizarDescuento.FlatStyle = FlatStyle.Flat;
            btn_ActualizarDescuento.ForeColor = Color.White;
            btn_ActualizarDescuento.Image = Properties.Resources.edit_icon;
            btn_ActualizarDescuento.ImageAlign = ContentAlignment.MiddleLeft;
            btn_ActualizarDescuento.Location = new Point(316, 48);
            btn_ActualizarDescuento.Margin = new Padding(4);
            btn_ActualizarDescuento.Name = "btn_ActualizarDescuento";
            btn_ActualizarDescuento.Padding = new Padding(12, 0, 0, 0);
            btn_ActualizarDescuento.Size = new Size(261, 77);
            btn_ActualizarDescuento.TabIndex = 22;
            btn_ActualizarDescuento.TabStop = false;
            btn_ActualizarDescuento.Text = "Actualizar";
            btn_ActualizarDescuento.TextColor = Color.White;
            btn_ActualizarDescuento.UseVisualStyleBackColor = false;
            btn_ActualizarDescuento.Click += btn_ActualizarDescuento_Click;
            // 
            // btn_AgregarDescuento
            // 
            btn_AgregarDescuento.BackColor = Color.DeepSkyBlue;
            btn_AgregarDescuento.BackgroundColor = Color.DeepSkyBlue;
            btn_AgregarDescuento.BorderColor = Color.PaleVioletRed;
            btn_AgregarDescuento.BorderRadius = 10;
            btn_AgregarDescuento.BorderSize = 0;
            btn_AgregarDescuento.FlatStyle = FlatStyle.Flat;
            btn_AgregarDescuento.ForeColor = Color.White;
            btn_AgregarDescuento.Image = Properties.Resources.add_icon;
            btn_AgregarDescuento.ImageAlign = ContentAlignment.MiddleLeft;
            btn_AgregarDescuento.Location = new Point(26, 48);
            btn_AgregarDescuento.Margin = new Padding(4);
            btn_AgregarDescuento.Name = "btn_AgregarDescuento";
            btn_AgregarDescuento.Padding = new Padding(12, 0, 0, 0);
            btn_AgregarDescuento.Size = new Size(261, 77);
            btn_AgregarDescuento.TabIndex = 21;
            btn_AgregarDescuento.TabStop = false;
            btn_AgregarDescuento.Text = "Agregar";
            btn_AgregarDescuento.TextColor = Color.White;
            btn_AgregarDescuento.UseVisualStyleBackColor = false;
            btn_AgregarDescuento.Click += btn_AgregarDescuento_Click;
            // 
            // dgw_Discounts
            // 
            dgw_Discounts.AllowUserToAddRows = false;
            dgw_Discounts.AllowUserToDeleteRows = false;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(184, 204, 242);
            dgw_Discounts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(79, 129, 189);
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgw_Discounts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dgw_Discounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgw_Discounts.Columns.AddRange(new DataGridViewColumn[] { DesdeColumn, HastaColumn, DescuentoColumn, PriceColumn });
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle11.BackColor = Color.White;
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 12F);
            dataGridViewCellStyle11.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
            dgw_Discounts.DefaultCellStyle = dataGridViewCellStyle11;
            dgw_Discounts.Dock = DockStyle.Fill;
            dgw_Discounts.EnableHeadersVisualStyles = false;
            dgw_Discounts.Location = new Point(20, 10);
            dgw_Discounts.MultiSelect = false;
            dgw_Discounts.Name = "dgw_Discounts";
            dgw_Discounts.ReadOnly = true;
            dgw_Discounts.RowHeadersWidth = 72;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(220, 230, 241);
            dgw_Discounts.RowsDefaultCellStyle = dataGridViewCellStyle12;
            dgw_Discounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgw_Discounts.Size = new Size(910, 797);
            dgw_Discounts.TabIndex = 4;
            dgw_Discounts.TabStop = false;
            // 
            // DesdeColumn
            // 
            DesdeColumn.DataPropertyName = "From";
            DesdeColumn.HeaderText = "Desde";
            DesdeColumn.MinimumWidth = 9;
            DesdeColumn.Name = "DesdeColumn";
            DesdeColumn.ReadOnly = true;
            DesdeColumn.Width = 117;
            // 
            // HastaColumn
            // 
            HastaColumn.HeaderText = "Hasta";
            HastaColumn.MinimumWidth = 9;
            HastaColumn.Name = "HastaColumn";
            HastaColumn.ReadOnly = true;
            HastaColumn.Resizable = DataGridViewTriState.True;
            HastaColumn.Width = 109;
            // 
            // DescuentoColumn
            // 
            DescuentoColumn.DataPropertyName = "Discount";
            DescuentoColumn.HeaderText = "Descuento";
            DescuentoColumn.MinimumWidth = 9;
            DescuentoColumn.Name = "DescuentoColumn";
            DescuentoColumn.ReadOnly = true;
            DescuentoColumn.Resizable = DataGridViewTriState.True;
            DescuentoColumn.Width = 164;
            // 
            // PriceColumn
            // 
            PriceColumn.DataPropertyName = "Price";
            PriceColumn.HeaderText = "Precio";
            PriceColumn.MinimumWidth = 9;
            PriceColumn.Name = "PriceColumn";
            PriceColumn.ReadOnly = true;
            PriceColumn.Resizable = DataGridViewTriState.True;
            PriceColumn.Width = 115;
            // 
            // VolumeDiscountComponent
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Name = "VolumeDiscountComponent";
            Size = new Size(950, 993);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgw_Discounts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox groupBox4;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_BorrarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_ActualizarDescuento;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_AgregarDescuento;
        private CustomControllers.WindowsForm.DataGridView.CustomDataGridView dgw_Discounts;
        private DataGridViewTextBoxColumn DesdeColumn;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCustomColumn.DataGridViewTextBoxCustomColumn HastaColumn;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxPercentageColumn.DataGridViewTextBoxPercentageColumn DescuentoColumn;
        private CustomControllers.WindowsForm.DataGridView.DataGridViewTextBoxCurrencyColumn.DataGridViewTextBoxCurrencyColumn PriceColumn;
    }
}
