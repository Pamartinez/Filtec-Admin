namespace Prices.Calculation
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
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            panel1 = new Panel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btn_SearchTags = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            btn_Recipe = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            btn_Materials = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter();
            tabPage2 = new TabPage();
            groupBox1 = new GroupBox();
            MdiChild = new RadioButton();
            radioButton2 = new RadioButton();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 44);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1152, 577);
            tabPage3.TabIndex = 0;
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 44);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1152, 577);
            tabPage4.TabIndex = 1;
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(tabControl1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1798, 279);
            panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1798, 279);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btn_SearchTags);
            tabPage1.Controls.Add(btn_Recipe);
            tabPage1.Controls.Add(btn_Materials);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Margin = new Padding(2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(2);
            tabPage1.Size = new Size(1790, 241);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Forms";
            tabPage1.UseVisualStyleBackColor = true;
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
            btn_SearchTags.Location = new Point(478, 28);
            btn_SearchTags.Margin = new Padding(5);
            btn_SearchTags.Name = "btn_SearchTags";
            btn_SearchTags.Padding = new Padding(11, 0, 0, 0);
            btn_SearchTags.Size = new Size(181, 181);
            btn_SearchTags.TabIndex = 2;
            btn_SearchTags.TabStop = false;
            btn_SearchTags.Text = "Search Tags";
            btn_SearchTags.TextAlign = ContentAlignment.BottomCenter;
            btn_SearchTags.TextColor = Color.White;
            btn_SearchTags.UseVisualStyleBackColor = false;
            btn_SearchTags.Click += btn_SearchTags_Click;
            // 
            // btn_Recipe
            // 
            btn_Recipe.BackColor = Color.MediumSlateBlue;
            btn_Recipe.BackgroundColor = Color.MediumSlateBlue;
            btn_Recipe.BackgroundImageLayout = ImageLayout.Center;
            btn_Recipe.BorderColor = Color.PaleVioletRed;
            btn_Recipe.BorderRadius = 10;
            btn_Recipe.BorderSize = 0;
            btn_Recipe.FlatAppearance.BorderSize = 0;
            btn_Recipe.FlatStyle = FlatStyle.Flat;
            btn_Recipe.ForeColor = Color.White;
            btn_Recipe.Image = Properties.Resources.recipes;
            btn_Recipe.Location = new Point(248, 28);
            btn_Recipe.Margin = new Padding(5);
            btn_Recipe.Name = "btn_Recipe";
            btn_Recipe.Padding = new Padding(11, 0, 0, 0);
            btn_Recipe.Size = new Size(181, 181);
            btn_Recipe.TabIndex = 1;
            btn_Recipe.TabStop = false;
            btn_Recipe.Text = "Recipe";
            btn_Recipe.TextAlign = ContentAlignment.BottomCenter;
            btn_Recipe.TextColor = Color.White;
            btn_Recipe.UseVisualStyleBackColor = false;
            btn_Recipe.Click += btn_Recipe_Click;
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
            btn_Materials.Image = Properties.Resources.products;
            btn_Materials.Location = new Point(18, 28);
            btn_Materials.Margin = new Padding(5);
            btn_Materials.Name = "btn_Materials";
            btn_Materials.Padding = new Padding(11, 0, 0, 0);
            btn_Materials.Size = new Size(181, 181);
            btn_Materials.TabIndex = 0;
            btn_Materials.TabStop = false;
            btn_Materials.Text = "Materials";
            btn_Materials.TextAlign = ContentAlignment.BottomCenter;
            btn_Materials.TextColor = Color.White;
            btn_Materials.UseVisualStyleBackColor = false;
            btn_Materials.Click += btn_Materials_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox1);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Margin = new Padding(2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(2);
            tabPage2.Size = new Size(1790, 241);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Configuration";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(MdiChild);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Location = new Point(28, 25);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(232, 182);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Form";
            // 
            // MdiChild
            // 
            MdiChild.AutoSize = true;
            MdiChild.Checked = true;
            MdiChild.Location = new Point(29, 41);
            MdiChild.Margin = new Padding(2);
            MdiChild.Name = "MdiChild";
            MdiChild.Size = new Size(101, 29);
            MdiChild.TabIndex = 0;
            MdiChild.TabStop = true;
            MdiChild.Text = "Inserted";
            MdiChild.UseVisualStyleBackColor = true;
            MdiChild.CheckedChanged += MdiChild_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(29, 88);
            radioButton2.Margin = new Padding(2);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(96, 29);
            radioButton2.TabIndex = 0;
            radioButton2.Text = "Pop Up";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1798, 1214);
            Controls.Add(panel1);
            IsMdiContainer = true;
            Margin = new Padding(2);
            MinimumSize = new Size(1820, 1270);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Form";
            panel1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Panel panel1;
        private TabControl tabControl1;
        private TabPage tabPage2;
        private GroupBox groupBox1;
        private RadioButton MdiChild;
        private RadioButton radioButton2;
        public TabPage tabPage1;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Recipe;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_SearchTags;
        public CustomControllers.WindowsForm.Buttons.ImageButtonMiddleCenter btn_Materials;
    }
}