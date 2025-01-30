namespace Filtec.Formula.Calculator.Formulas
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
            components = new System.ComponentModel.Container();
            groupBox_search_by_tag = new GroupBox();
            splitContainer1 = new SplitContainer();
            filter_Tags = new CustomControllers.WindowsForm.CustomRadAutoCompleteBox();
            btn_search = new CustomControllers.WindowsForm.Buttons.ImageButton();
            checkBox1 = new CheckBox();
            label1 = new Label();
            cb_Ingredients = new ComboBox();
            label2 = new Label();
            cb_Units = new ComboBox();
            label3 = new Label();
            txt_Amount = new CustomControllers.WindowsForm.NumericTextBox();
            txt_Price = new TextBox();
            label4 = new Label();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButton();
            btn_save = new CustomControllers.WindowsForm.Buttons.ImageButton();
            panel1 = new Panel();
            label5 = new Label();
            numericUpDown_redondeo = new NumericUpDown();
            waitControl1 = new CustomControllers.WindowsForm.WaitControl(components);
            errorProvider1 = new ErrorProvider(components);
            groupBox_search_by_tag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            filter_Tags.BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // groupBox_search_by_tag
            // 
            groupBox_search_by_tag.Controls.Add(splitContainer1);
            groupBox_search_by_tag.Location = new Point(29, 24);
            groupBox_search_by_tag.Name = "groupBox_search_by_tag";
            groupBox_search_by_tag.Size = new Size(900, 227);
            groupBox_search_by_tag.TabIndex = 0;
            groupBox_search_by_tag.TabStop = false;
            groupBox_search_by_tag.Text = "Search Tags";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(3, 35);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(filter_Tags);
            splitContainer1.Panel1.Padding = new Padding(10, 11, 10, 11);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btn_search);
            splitContainer1.Panel2.Controls.Add(checkBox1);
            splitContainer1.Size = new Size(894, 189);
            splitContainer1.SplitterDistance = 494;
            splitContainer1.TabIndex = 0;
            // 
            // filter_Tags
            // 
            filter_Tags.AutoCompleteOnly = false;
            filter_Tags.AutoCompleteSuggestMode = Telerik.WinControls.UI.SuggestMode.StartWiths;
            filter_Tags.Dock = DockStyle.Fill;
            filter_Tags.Location = new Point(10, 11);
            filter_Tags.Margin = new Padding(0);
            filter_Tags.Multiline = true;
            filter_Tags.Name = "filter_Tags";
            filter_Tags.ShowClearButton = true;
            filter_Tags.Size = new Size(474, 167);
            filter_Tags.TabIndex = 22;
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
            btn_search.FlatStyle = FlatStyle.Flat;
            btn_search.ForeColor = Color.White;
            btn_search.Image = Properties.Resources.search_icon;
            btn_search.ImageAlign = ContentAlignment.MiddleLeft;
            btn_search.Location = new Point(18, 77);
            btn_search.Margin = new Padding(4, 4, 4, 4);
            btn_search.Name = "btn_search";
            btn_search.Padding = new Padding(12, 0, 0, 0);
            btn_search.Size = new Size(261, 77);
            btn_search.TabIndex = 21;
            btn_search.TabStop = false;
            btn_search.Text = "Buscar";
            btn_search.TextColor = Color.White;
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += btn_search_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(35, 24);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(167, 36);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Auto Buscar";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 19);
            label1.Name = "label1";
            label1.Size = new Size(115, 32);
            label1.TabIndex = 1;
            label1.Text = "Producto:";
            // 
            // cb_Ingredients
            // 
            cb_Ingredients.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cb_Ingredients.AutoCompleteSource = AutoCompleteSource.ListItems;
            cb_Ingredients.DisplayMember = "Name";
            cb_Ingredients.FormattingEnabled = true;
            cb_Ingredients.Location = new Point(174, 15);
            cb_Ingredients.Name = "cb_Ingredients";
            cb_Ingredients.Size = new Size(678, 40);
            cb_Ingredients.TabIndex = 2;
            cb_Ingredients.ValueMember = "Id";
            cb_Ingredients.SelectedIndexChanged += cb_Ingredients_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 71);
            label2.Name = "label2";
            label2.Size = new Size(114, 32);
            label2.TabIndex = 1;
            label2.Text = "Cantidad:";
            // 
            // cb_Units
            // 
            cb_Units.DisplayMember = "Name";
            cb_Units.FormattingEnabled = true;
            cb_Units.Location = new Point(174, 67);
            cb_Units.Name = "cb_Units";
            cb_Units.Size = new Size(678, 40);
            cb_Units.TabIndex = 2;
            cb_Units.ValueMember = "Unit";
            cb_Units.SelectedIndexChanged += cb_Units_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 123);
            label3.Name = "label3";
            label3.Size = new Size(114, 32);
            label3.TabIndex = 3;
            label3.Text = "Cantidad:";
            // 
            // txt_Amount
            // 
            txt_Amount.DecimalPlaces = 0;
            txt_Amount.Location = new Point(175, 120);
            txt_Amount.Name = "txt_Amount";
            txt_Amount.Size = new Size(488, 39);
            txt_Amount.TabIndex = 4;
            txt_Amount.KeyUp += txt_Amount_KeyUp;
            // 
            // txt_Price
            // 
            txt_Price.BackColor = SystemColors.Window;
            txt_Price.Location = new Point(174, 228);
            txt_Price.Name = "txt_Price";
            txt_Price.ReadOnly = true;
            txt_Price.Size = new Size(488, 39);
            txt_Price.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(66, 232);
            label4.Name = "label4";
            label4.Size = new Size(84, 32);
            label4.TabIndex = 5;
            label4.Text = "Precio:";
            // 
            // btn_Close
            // 
            btn_Close.BackColor = Color.Firebrick;
            btn_Close.BackgroundColor = Color.Firebrick;
            btn_Close.BorderColor = Color.PaleVioletRed;
            btn_Close.BorderRadius = 10;
            btn_Close.BorderSize = 0;
            btn_Close.Cursor = Cursors.Hand;
            btn_Close.FlatStyle = FlatStyle.Flat;
            btn_Close.ForeColor = Color.White;
            btn_Close.Image = Properties.Resources.exit_icon;
            btn_Close.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Close.Location = new Point(458, 307);
            btn_Close.Margin = new Padding(4, 4, 4, 4);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(12, 0, 0, 0);
            btn_Close.Size = new Size(261, 77);
            btn_Close.TabIndex = 23;
            btn_Close.TabStop = false;
            btn_Close.Text = "Salir";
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
            btn_save.FlatStyle = FlatStyle.Flat;
            btn_save.ForeColor = Color.White;
            btn_save.Image = Properties.Resources.save_icon;
            btn_save.ImageAlign = ContentAlignment.MiddleLeft;
            btn_save.Location = new Point(175, 307);
            btn_save.Margin = new Padding(4, 4, 4, 4);
            btn_save.Name = "btn_save";
            btn_save.Padding = new Padding(12, 0, 0, 0);
            btn_save.Size = new Size(261, 77);
            btn_save.TabIndex = 22;
            btn_save.TabStop = false;
            btn_save.Text = "Salvar";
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
            panel1.Location = new Point(29, 264);
            panel1.Name = "panel1";
            panel1.Size = new Size(900, 417);
            panel1.TabIndex = 24;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 179);
            label5.Name = "label5";
            label5.Size = new Size(128, 32);
            label5.TabIndex = 29;
            label5.Text = "Redondeo:";
            // 
            // numericUpDown_redondeo
            // 
            numericUpDown_redondeo.Location = new Point(173, 177);
            numericUpDown_redondeo.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown_redondeo.Name = "numericUpDown_redondeo";
            numericUpDown_redondeo.Size = new Size(130, 39);
            numericUpDown_redondeo.TabIndex = 28;
            numericUpDown_redondeo.TabStop = false;
            numericUpDown_redondeo.ValueChanged += cb_Units_SelectedIndexChanged;
            numericUpDown_redondeo.KeyUp += txt_Amount_KeyUp;
            // 
            // waitControl1
            // 
            waitControl1.SelectControl = panel1;
            waitControl1.Visible = false;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Items
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(957, 714);
            Controls.Add(panel1);
            Controls.Add(groupBox_search_by_tag);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Items";
            Text = "Items";
            Load += Items_Load;
            groupBox_search_by_tag.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            filter_Tags.EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_redondeo).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox_search_by_tag;
        private CheckBox checkBox1;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_search;
        private CustomControllers.WindowsForm.CustomRadAutoCompleteBox filter_Tags;
        private SplitContainer splitContainer1;
        private Label label1;
        private ComboBox cb_Ingredients;
        private Label label2;
        private ComboBox cb_Units;
        private Label label3;
        private CustomControllers.WindowsForm.NumericTextBox txt_Amount;
        private TextBox txt_Price;
        private Label label4;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_save;
        private Panel panel1;
        private CustomControllers.WindowsForm.WaitControl waitControl1;
        private ErrorProvider errorProvider1;
        private Label label5;
        private NumericUpDown numericUpDown_redondeo;
    }
}