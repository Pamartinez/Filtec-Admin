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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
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
            resources.ApplyResources(tabPage3, "tabPage3");
            tabPage3.Name = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            resources.ApplyResources(tabPage4, "tabPage4");
            tabPage4.Name = "tabPage4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(tabControl1);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            resources.ApplyResources(tabControl1, "tabControl1");
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btn_SearchTags);
            tabPage1.Controls.Add(btn_Recipe);
            tabPage1.Controls.Add(btn_Materials);
            resources.ApplyResources(tabPage1, "tabPage1");
            tabPage1.Name = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btn_SearchTags
            // 
            btn_SearchTags.BackColor = Color.MediumSlateBlue;
            btn_SearchTags.BackgroundColor = Color.MediumSlateBlue;
            resources.ApplyResources(btn_SearchTags, "btn_SearchTags");
            btn_SearchTags.BorderColor = Color.PaleVioletRed;
            btn_SearchTags.BorderRadius = 10;
            btn_SearchTags.BorderSize = 0;
            btn_SearchTags.FlatAppearance.BorderSize = 0;
            btn_SearchTags.ForeColor = Color.White;
            btn_SearchTags.Image = Properties.Resources.search;
            btn_SearchTags.Name = "btn_SearchTags";
            btn_SearchTags.TabStop = false;
            btn_SearchTags.TextColor = Color.White;
            btn_SearchTags.UseVisualStyleBackColor = false;
            btn_SearchTags.Click += btn_SearchTags_Click;
            // 
            // btn_Recipe
            // 
            btn_Recipe.BackColor = Color.MediumSlateBlue;
            btn_Recipe.BackgroundColor = Color.MediumSlateBlue;
            resources.ApplyResources(btn_Recipe, "btn_Recipe");
            btn_Recipe.BorderColor = Color.PaleVioletRed;
            btn_Recipe.BorderRadius = 10;
            btn_Recipe.BorderSize = 0;
            btn_Recipe.FlatAppearance.BorderSize = 0;
            btn_Recipe.ForeColor = Color.White;
            btn_Recipe.Image = Properties.Resources.recipes;
            btn_Recipe.Name = "btn_Recipe";
            btn_Recipe.TabStop = false;
            btn_Recipe.TextColor = Color.White;
            btn_Recipe.UseVisualStyleBackColor = false;
            btn_Recipe.Click += btn_Recipe_Click;
            // 
            // btn_Materials
            // 
            btn_Materials.BackColor = Color.MediumSlateBlue;
            btn_Materials.BackgroundColor = Color.MediumSlateBlue;
            resources.ApplyResources(btn_Materials, "btn_Materials");
            btn_Materials.BorderColor = Color.PaleVioletRed;
            btn_Materials.BorderRadius = 10;
            btn_Materials.BorderSize = 0;
            btn_Materials.FlatAppearance.BorderSize = 0;
            btn_Materials.ForeColor = Color.White;
            btn_Materials.Image = Properties.Resources.products;
            btn_Materials.Name = "btn_Materials";
            btn_Materials.TabStop = false;
            btn_Materials.TextColor = Color.White;
            btn_Materials.UseVisualStyleBackColor = false;
            btn_Materials.Click += btn_Materials_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox1);
            resources.ApplyResources(tabPage2, "tabPage2");
            tabPage2.Name = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(MdiChild);
            groupBox1.Controls.Add(radioButton2);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // MdiChild
            // 
            resources.ApplyResources(MdiChild, "MdiChild");
            MdiChild.Checked = true;
            MdiChild.Name = "MdiChild";
            MdiChild.TabStop = true;
            MdiChild.UseVisualStyleBackColor = true;
            MdiChild.CheckedChanged += MdiChild_CheckedChanged;
            // 
            // radioButton2
            // 
            resources.ApplyResources(radioButton2, "radioButton2");
            radioButton2.Name = "radioButton2";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            IsMdiContainer = true;
            Name = "MainForm";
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