namespace Filtec.Formula.Calculator
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btn_Products = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            btn_Export = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            btn_Suppliers = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            panel2 = new Panel();
            tabControl2 = new TabControl();
            tabPage3 = new TabPage();
            btn_SearchTags = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            btn_Formulas = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            btn_Materials = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            tabPage4 = new TabPage();
            lblSampleText = new Label();
            button1 = new Button();
            groupBox2 = new GroupBox();
            MdiChild = new RadioButton();
            radioButton3 = new RadioButton();
            tabPage1 = new TabPage();
            fontDialog = new FontDialog();
            panel2.SuspendLayout();
            tabControl2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btn_Products
            // 
            btn_Products.BackColor = Color.MediumSlateBlue;
            btn_Products.BackgroundColor = Color.MediumSlateBlue;
            btn_Products.BackgroundImageLayout = ImageLayout.Center;
            btn_Products.BorderColor = Color.PaleVioletRed;
            btn_Products.BorderRadius = 10;
            btn_Products.BorderSize = 0;
            btn_Products.FlatAppearance.BorderSize = 0;
            btn_Products.FlatStyle = FlatStyle.Flat;
            btn_Products.ForeColor = Color.White;
            btn_Products.Image = Properties.Resources.products;
            btn_Products.ImeMode = ImeMode.NoControl;
            btn_Products.Location = new Point(273, 31);
            btn_Products.Margin = new Padding(4);
            btn_Products.Name = "btn_Products";
            btn_Products.Padding = new Padding(12, 0, 0, 0);
            btn_Products.Size = new Size(199, 203);
            btn_Products.TabIndex = 3;
            btn_Products.TabStop = false;
            btn_Products.Text = "Productos";
            btn_Products.TextAlign = ContentAlignment.BottomCenter;
            btn_Products.TextColor = Color.White;
            btn_Products.UseVisualStyleBackColor = false;
            btn_Products.Click += btn_Products_Click;
            // 
            // btn_Export
            // 
            btn_Export.BackColor = Color.MediumSlateBlue;
            btn_Export.BackgroundColor = Color.MediumSlateBlue;
            btn_Export.BackgroundImageLayout = ImageLayout.Center;
            btn_Export.BorderColor = Color.PaleVioletRed;
            btn_Export.BorderRadius = 10;
            btn_Export.BorderSize = 0;
            btn_Export.FlatAppearance.BorderSize = 0;
            btn_Export.FlatStyle = FlatStyle.Flat;
            btn_Export.ForeColor = Color.White;
            btn_Export.Image = Properties.Resources.excel2;
            btn_Export.ImeMode = ImeMode.NoControl;
            btn_Export.Location = new Point(1731, 31);
            btn_Export.Margin = new Padding(6);
            btn_Export.Name = "btn_Export";
            btn_Export.Padding = new Padding(12, 0, 0, 0);
            btn_Export.Size = new Size(199, 203);
            btn_Export.TabIndex = 4;
            btn_Export.TabStop = false;
            btn_Export.Text = "Exportar";
            btn_Export.TextAlign = ContentAlignment.BottomCenter;
            btn_Export.TextColor = Color.White;
            btn_Export.UseVisualStyleBackColor = false;
            btn_Export.Click += btn_Export_Click;
            // 
            // btn_Suppliers
            // 
            btn_Suppliers.BackColor = Color.MediumSlateBlue;
            btn_Suppliers.BackgroundColor = Color.MediumSlateBlue;
            btn_Suppliers.BackgroundImageLayout = ImageLayout.Center;
            btn_Suppliers.BorderColor = Color.PaleVioletRed;
            btn_Suppliers.BorderRadius = 10;
            btn_Suppliers.BorderSize = 0;
            btn_Suppliers.FlatAppearance.BorderSize = 0;
            btn_Suppliers.FlatStyle = FlatStyle.Flat;
            btn_Suppliers.ForeColor = Color.White;
            btn_Suppliers.Image = Properties.Resources.Suppliers;
            btn_Suppliers.ImeMode = ImeMode.NoControl;
            btn_Suppliers.Location = new Point(778, 31);
            btn_Suppliers.Margin = new Padding(4);
            btn_Suppliers.Name = "btn_Suppliers";
            btn_Suppliers.Padding = new Padding(12, 0, 0, 0);
            btn_Suppliers.Size = new Size(199, 203);
            btn_Suppliers.TabIndex = 5;
            btn_Suppliers.TabStop = false;
            btn_Suppliers.Text = "Proveedores";
            btn_Suppliers.TextAlign = ContentAlignment.BottomCenter;
            btn_Suppliers.TextColor = Color.White;
            btn_Suppliers.UseVisualStyleBackColor = false;
            btn_Suppliers.Click += btn_Suppliers_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(tabControl2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1978, 312);
            panel2.TabIndex = 2;
            // 
            // tabControl2
            // 
            tabControl2.Controls.Add(tabPage3);
            tabControl2.Controls.Add(tabPage4);
            tabControl2.Dock = DockStyle.Fill;
            tabControl2.Location = new Point(0, 0);
            tabControl2.Margin = new Padding(2);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(1978, 312);
            tabControl2.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(btn_SearchTags);
            tabPage3.Controls.Add(btn_Formulas);
            tabPage3.Controls.Add(btn_Materials);
            tabPage3.Controls.Add(btn_Suppliers);
            tabPage3.Controls.Add(btn_Products);
            tabPage3.Controls.Add(btn_Export);
            tabPage3.Location = new Point(4, 37);
            tabPage3.Margin = new Padding(2);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(2);
            tabPage3.Size = new Size(1970, 271);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "Formularios";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // btn_SearchTags
            // 
            btn_SearchTags.BackColor = Color.MediumSlateBlue;
            btn_SearchTags.BackgroundColor = Color.MediumSlateBlue;
            btn_SearchTags.BackgroundImageLayout = ImageLayout.Center;
            btn_SearchTags.BorderColor = Color.PaleVioletRed;
            btn_SearchTags.BorderRadius = 10;
            btn_SearchTags.BorderSize = 0;
            btn_SearchTags.FlatAppearance.BorderSize = 0;
            btn_SearchTags.FlatStyle = FlatStyle.Flat;
            btn_SearchTags.ForeColor = Color.White;
            btn_SearchTags.Image = Properties.Resources.search;
            btn_SearchTags.ImeMode = ImeMode.NoControl;
            btn_SearchTags.Location = new Point(1031, 30);
            btn_SearchTags.Margin = new Padding(6);
            btn_SearchTags.Name = "btn_SearchTags";
            btn_SearchTags.Padding = new Padding(12, 0, 0, 0);
            btn_SearchTags.Size = new Size(199, 203);
            btn_SearchTags.TabIndex = 7;
            btn_SearchTags.TabStop = false;
            btn_SearchTags.Text = "Search Tags";
            btn_SearchTags.TextAlign = ContentAlignment.BottomCenter;
            btn_SearchTags.TextColor = Color.White;
            btn_SearchTags.UseVisualStyleBackColor = false;
            btn_SearchTags.Click += btn_SearchTags_Click;
            // 
            // btn_Formulas
            // 
            btn_Formulas.BackColor = Color.MediumSlateBlue;
            btn_Formulas.BackgroundColor = Color.MediumSlateBlue;
            btn_Formulas.BackgroundImageLayout = ImageLayout.Center;
            btn_Formulas.BorderColor = Color.PaleVioletRed;
            btn_Formulas.BorderRadius = 10;
            btn_Formulas.BorderSize = 0;
            btn_Formulas.FlatAppearance.BorderSize = 0;
            btn_Formulas.FlatStyle = FlatStyle.Flat;
            btn_Formulas.ForeColor = Color.White;
            btn_Formulas.Image = Properties.Resources.formula;
            btn_Formulas.ImeMode = ImeMode.NoControl;
            btn_Formulas.Location = new Point(525, 31);
            btn_Formulas.Margin = new Padding(6);
            btn_Formulas.Name = "btn_Formulas";
            btn_Formulas.Padding = new Padding(12, 0, 0, 0);
            btn_Formulas.Size = new Size(199, 203);
            btn_Formulas.TabIndex = 6;
            btn_Formulas.TabStop = false;
            btn_Formulas.Text = "Formulas";
            btn_Formulas.TextAlign = ContentAlignment.BottomCenter;
            btn_Formulas.TextColor = Color.White;
            btn_Formulas.UseVisualStyleBackColor = false;
            btn_Formulas.Click += btn_Formulas_Click;
            // 
            // btn_Materials
            // 
            btn_Materials.BackColor = Color.MediumSlateBlue;
            btn_Materials.BackgroundColor = Color.MediumSlateBlue;
            btn_Materials.BackgroundImageLayout = ImageLayout.Center;
            btn_Materials.BorderColor = Color.PaleVioletRed;
            btn_Materials.BorderRadius = 10;
            btn_Materials.BorderSize = 0;
            btn_Materials.FlatAppearance.BorderSize = 0;
            btn_Materials.FlatStyle = FlatStyle.Flat;
            btn_Materials.ForeColor = Color.White;
            btn_Materials.Image = Properties.Resources.products1;
            btn_Materials.ImeMode = ImeMode.NoControl;
            btn_Materials.Location = new Point(20, 31);
            btn_Materials.Margin = new Padding(6);
            btn_Materials.Name = "btn_Materials";
            btn_Materials.Padding = new Padding(12, 0, 0, 0);
            btn_Materials.Size = new Size(199, 203);
            btn_Materials.TabIndex = 0;
            btn_Materials.TabStop = false;
            btn_Materials.Text = "Materiales";
            btn_Materials.TextAlign = ContentAlignment.BottomCenter;
            btn_Materials.TextColor = Color.White;
            btn_Materials.UseVisualStyleBackColor = false;
            btn_Materials.Click += btn_Materials_Click;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(lblSampleText);
            tabPage4.Controls.Add(button1);
            tabPage4.Controls.Add(groupBox2);
            tabPage4.Location = new Point(4, 34);
            tabPage4.Margin = new Padding(2);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(2);
            tabPage4.Size = new Size(1970, 274);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "Configuración";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // lblSampleText
            // 
            lblSampleText.AutoSize = true;
            lblSampleText.Location = new Point(330, 102);
            lblSampleText.Name = "lblSampleText";
            lblSampleText.Size = new Size(65, 28);
            lblSampleText.TabIndex = 3;
            lblSampleText.Text = "label1";
            // 
            // button1
            // 
            button1.Location = new Point(323, 44);
            button1.Name = "button1";
            button1.Size = new Size(199, 38);
            button1.TabIndex = 2;
            button1.Text = "Change Font";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(MdiChild);
            groupBox2.Controls.Add(radioButton3);
            groupBox2.Location = new Point(31, 28);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(255, 204);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ventanas";
            // 
            // MdiChild
            // 
            MdiChild.AutoSize = true;
            MdiChild.Checked = true;
            MdiChild.ImeMode = ImeMode.NoControl;
            MdiChild.Location = new Point(32, 46);
            MdiChild.Margin = new Padding(2);
            MdiChild.Name = "MdiChild";
            MdiChild.Size = new Size(125, 32);
            MdiChild.TabIndex = 0;
            MdiChild.TabStop = true;
            MdiChild.Text = "Insertadas";
            MdiChild.UseVisualStyleBackColor = true;
            MdiChild.CheckedChanged += MdiChild_CheckedChanged;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.ImeMode = ImeMode.NoControl;
            radioButton3.Location = new Point(32, 99);
            radioButton3.Margin = new Padding(2);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(148, 32);
            radioButton3.TabIndex = 0;
            radioButton3.Text = "Desplegadas";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(0, 0);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(200, 100);
            tabPage1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1978, 1360);
            Controls.Add(panel2);
            Font = new Font("Segoe UI", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            Margin = new Padding(4);
            MinimumSize = new Size(2000, 1416);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Formulario principal";
            panel2.ResumeLayout(false);
            tabControl2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Products;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Export;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Suppliers;
        private Panel panel2;
        private TabControl tabControl2;
        public TabPage tabPage1;
        public TabPage tabPage3;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Materials;
        private TabPage tabPage4;
        private GroupBox groupBox2;
        private RadioButton MdiChild;
        private RadioButton radioButton3;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_SearchTags;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Formulas;
        private Button button1;
        private FontDialog fontDialog;
        private Label lblSampleText;
    }
}