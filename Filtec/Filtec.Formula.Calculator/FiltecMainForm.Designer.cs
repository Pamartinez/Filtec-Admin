namespace Filtec.Formula.Calculator
{
    partial class FiltecMainForm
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
            btn_Products = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            btn_Export = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            tabPage1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btn_Export);
            tabPage1.Controls.Add(btn_Products);
            tabPage1.Controls.SetChildIndex(btn_Materials, 0);
            tabPage1.Controls.SetChildIndex(btn_SearchTags, 0);
            tabPage1.Controls.SetChildIndex(btn_Recipe, 0);
            tabPage1.Controls.SetChildIndex(btn_Products, 0);
            tabPage1.Controls.SetChildIndex(btn_Export, 0);
            // 
            // btn_Recipe
            // 
            btn_Recipe.FlatAppearance.BorderSize = 0;
            btn_Recipe.Image = Properties.Resources.formula;
            btn_Recipe.Text = "Formulas";
            // 
            // btn_SearchTags
            // 
            btn_SearchTags.FlatAppearance.BorderSize = 0;
            btn_SearchTags.Location = new Point(707, 27);
            // 
            // btn_Materials
            // 
            btn_Materials.FlatAppearance.BorderSize = 0;
            btn_Materials.Click += btn_Materials_Click;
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
            btn_Products.Location = new Point(477, 27);
            btn_Products.Margin = new Padding(4);
            btn_Products.Name = "btn_Products";
            btn_Products.Padding = new Padding(11, 0, 0, 0);
            btn_Products.Size = new Size(181, 181);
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
            btn_Export.Location = new Point(1574, 27);
            btn_Export.Margin = new Padding(5);
            btn_Export.Name = "btn_Export";
            btn_Export.Padding = new Padding(11, 0, 0, 0);
            btn_Export.Size = new Size(181, 181);
            btn_Export.TabIndex = 4;
            btn_Export.TabStop = false;
            btn_Export.Text = "Export";
            btn_Export.TextAlign = ContentAlignment.BottomCenter;
            btn_Export.TextColor = Color.White;
            btn_Export.UseVisualStyleBackColor = false;
            btn_Export.Click += btn_Export_Click;
            // 
            // FiltecMainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1798, 1214);
            Name = "FiltecMainForm";
            Text = "MainForm";
            tabPage1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Products;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Export;
    }
}