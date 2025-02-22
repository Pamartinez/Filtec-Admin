using CustomControllers.WindowsForm.TextBoxs;

namespace Prices.Calculation.Formulas
{
    partial class Items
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Items));
            splitContainer1 = new SplitContainer();
            filter_Tags = new CustomControllers.WindowsForm.CustomRadAutoCompleteBox();
            btn_search = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            checkBox1 = new CheckBox();
            groupBox_search_by_tag = new GroupBox();
            label1 = new Label();
            cb_Ingredients = new ComboBox();
            label2 = new Label();
            cb_Units = new ComboBox();
            label3 = new Label();
            txt_Amount = new CustomControllers.WindowsForm.TextBoxs.NumericTextBox();
            txt_Price = new TextBox();
            label4 = new Label();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_save = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            panel1 = new Panel();
            label5 = new Label();
            numericUpDown_redondeo = new NumericUpDown();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)filter_Tags).BeginInit();
            groupBox_search_by_tag.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(splitContainer1, "splitContainer1");
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(filter_Tags);
            resources.ApplyResources(splitContainer1.Panel1, "splitContainer1.Panel1");
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btn_search);
            splitContainer1.Panel2.Controls.Add(checkBox1);
            // 
            // filter_Tags
            // 
            filter_Tags.AutoCompleteDisplayMember = "Name";
            filter_Tags.AutoCompleteOnly = false;
            filter_Tags.AutoCompleteValueMember = "Id";
            resources.ApplyResources(filter_Tags, "filter_Tags");
            filter_Tags.Multiline = true;
            filter_Tags.Name = "filter_Tags";
            filter_Tags.ShowClearButton = true;
            filter_Tags.ThemeName = "Fluent";
            // 
            // btn_search
            // 
            btn_search.BackColor = Color.MediumSlateBlue;
            btn_search.BackgroundColor = Color.MediumSlateBlue;
            btn_search.BorderColor = Color.PaleVioletRed;
            btn_search.BorderRadius = 10;
            btn_search.BorderSize = 0;
            btn_search.Cursor = Cursors.Hand;
            resources.ApplyResources(btn_search, "btn_search");
            btn_search.ForeColor = Color.White;
            btn_search.Image = Properties.Resources.search_icon;
            btn_search.Name = "btn_search";
            btn_search.TabStop = false;
            btn_search.TextColor = Color.White;
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += btn_search_Click;
            // 
            // checkBox1
            // 
            resources.ApplyResources(checkBox1, "checkBox1");
            checkBox1.Name = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // groupBox_search_by_tag
            // 
            groupBox_search_by_tag.Controls.Add(splitContainer1);
            resources.ApplyResources(groupBox_search_by_tag, "groupBox_search_by_tag");
            groupBox_search_by_tag.Name = "groupBox_search_by_tag";
            groupBox_search_by_tag.TabStop = false;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // cb_Ingredients
            // 
            cb_Ingredients.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cb_Ingredients.AutoCompleteSource = AutoCompleteSource.ListItems;
            cb_Ingredients.DisplayMember = "Name";
            cb_Ingredients.FormattingEnabled = true;
            resources.ApplyResources(cb_Ingredients, "cb_Ingredients");
            cb_Ingredients.Name = "cb_Ingredients";
            cb_Ingredients.ValueMember = "Id";
            cb_Ingredients.SelectedIndexChanged += cb_Ingredients_SelectedIndexChanged;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // cb_Units
            // 
            cb_Units.DisplayMember = "Value";
            cb_Units.FormattingEnabled = true;
            resources.ApplyResources(cb_Units, "cb_Units");
            cb_Units.Name = "cb_Units";
            cb_Units.ValueMember = "Key";
            cb_Units.SelectedIndexChanged += cb_Units_SelectedIndexChanged;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // txt_Amount
            // 
            txt_Amount.DecimalPlaces = 0;
            resources.ApplyResources(txt_Amount, "txt_Amount");
            txt_Amount.Name = "txt_Amount";
            txt_Amount.KeyUp += txt_Amount_KeyUp;
            // 
            // txt_Price
            // 
            txt_Price.BackColor = SystemColors.Window;
            resources.ApplyResources(txt_Price, "txt_Price");
            txt_Price.Name = "txt_Price";
            txt_Price.ReadOnly = true;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // btn_Close
            // 
            btn_Close.BackColor = Color.Firebrick;
            btn_Close.BackgroundColor = Color.Firebrick;
            btn_Close.BorderColor = Color.PaleVioletRed;
            btn_Close.BorderRadius = 10;
            btn_Close.BorderSize = 0;
            btn_Close.Cursor = Cursors.Hand;
            resources.ApplyResources(btn_Close, "btn_Close");
            btn_Close.ForeColor = Color.White;
            btn_Close.Image = Properties.Resources.exit_icon;
            btn_Close.Name = "btn_Close";
            btn_Close.TabStop = false;
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            btn_Close.Click += btn_Close_Click;
            // 
            // btn_save
            // 
            btn_save.BackColor = SystemColors.Highlight;
            btn_save.BackgroundColor = SystemColors.Highlight;
            btn_save.BorderColor = Color.PaleVioletRed;
            btn_save.BorderRadius = 10;
            btn_save.BorderSize = 0;
            btn_save.Cursor = Cursors.Hand;
            resources.ApplyResources(btn_save, "btn_save");
            btn_save.ForeColor = Color.White;
            btn_save.Image = Properties.Resources.save_icon;
            btn_save.Name = "btn_save";
            btn_save.TabStop = false;
            btn_save.TextColor = Color.White;
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label5);
            panel1.Controls.Add(numericUpDown_redondeo);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btn_Close);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(cb_Ingredients);
            panel1.Controls.Add(txt_Price);
            panel1.Controls.Add(cb_Units);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txt_Amount);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            // 
            // numericUpDown_redondeo
            // 
            resources.ApplyResources(numericUpDown_redondeo, "numericUpDown_redondeo");
            numericUpDown_redondeo.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown_redondeo.Name = "numericUpDown_redondeo";
            numericUpDown_redondeo.TabStop = false;
            numericUpDown_redondeo.ValueChanged += cb_Units_SelectedIndexChanged;
            numericUpDown_redondeo.KeyUp += txt_Amount_KeyUp;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = panel1;
            waitControl1.Visible = false;
            // 
            // Items
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(groupBox_search_by_tag);
            Name = "Items";
            Load += Items_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)filter_Tags).EndInit();
            groupBox_search_by_tag.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox_search_by_tag;
        private CheckBox checkBox1;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_search;
        private CustomControllers.WindowsForm.CustomRadAutoCompleteBox filter_Tags;
        private SplitContainer splitContainer1;
        private Label label1;
        private ComboBox cb_Ingredients;
        private Label label2;
        private ComboBox cb_Units;
        private Label label3;
        private NumericTextBox txt_Amount;
        private TextBox txt_Price;
        private Label label4;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_save;
        private Panel panel1;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private Label label5;
        private NumericUpDown numericUpDown_redondeo;
    }
}