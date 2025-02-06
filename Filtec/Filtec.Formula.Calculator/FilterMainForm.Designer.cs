namespace Filtec.Formula.Calculator
{
    partial class FilterMainForm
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
            imageButtonMiddleCenter2 = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            tabPage1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(imageButtonMiddleCenter2);
            tabPage1.Controls.SetChildIndex(btn_Tags, 0);
            tabPage1.Controls.SetChildIndex(btn_Recipe, 0);
            tabPage1.Controls.SetChildIndex(imageButtonMiddleCenter2, 0);
            // 
            // btn_Recipe
            // 
            btn_Recipe.FlatAppearance.BorderSize = 0;
            btn_Recipe.Image = Properties.Resources.formula;
            btn_Recipe.Text = "Formulas";
            // 
            // btn_Tags
            // 
            btn_Tags.FlatAppearance.BorderSize = 0;
            btn_Tags.Location = new Point(707, 27);
            // 
            // imageButtonMiddleCenter2
            // 
            imageButtonMiddleCenter2.BackColor = Color.MediumSlateBlue;
            imageButtonMiddleCenter2.BackgroundColor = Color.MediumSlateBlue;
            imageButtonMiddleCenter2.BackgroundImageLayout = ImageLayout.Center;
            imageButtonMiddleCenter2.BorderColor = Color.PaleVioletRed;
            imageButtonMiddleCenter2.BorderRadius = 10;
            imageButtonMiddleCenter2.BorderSize = 0;
            imageButtonMiddleCenter2.FlatAppearance.BorderSize = 0;
            imageButtonMiddleCenter2.FlatStyle = FlatStyle.Flat;
            imageButtonMiddleCenter2.ForeColor = Color.White;
            imageButtonMiddleCenter2.Image = Properties.Resources.products;
            imageButtonMiddleCenter2.ImeMode = ImeMode.NoControl;
            imageButtonMiddleCenter2.Location = new Point(477, 27);
            imageButtonMiddleCenter2.Margin = new Padding(4);
            imageButtonMiddleCenter2.Name = "imageButtonMiddleCenter2";
            imageButtonMiddleCenter2.Padding = new Padding(11, 0, 0, 0);
            imageButtonMiddleCenter2.Size = new Size(181, 181);
            imageButtonMiddleCenter2.TabIndex = 3;
            imageButtonMiddleCenter2.TabStop = false;
            imageButtonMiddleCenter2.Text = "Productos";
            imageButtonMiddleCenter2.TextAlign = ContentAlignment.BottomCenter;
            imageButtonMiddleCenter2.TextColor = Color.White;
            imageButtonMiddleCenter2.UseVisualStyleBackColor = false;
            imageButtonMiddleCenter2.Click += imageButtonMiddleCenter2_Click;
            // 
            // FilterMainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1787, 1194);
            Name = "FilterMainForm";
            Text = "MainForm";
            tabPage1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter imageButtonMiddleCenter2;
    }
}