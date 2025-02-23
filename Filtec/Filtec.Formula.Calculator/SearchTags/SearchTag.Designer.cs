namespace Filtec.Formula.Calculator.SearchTags
{
    partial class SearchTag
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
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            txt_Name = new TextBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            SuspendLayout();
            // 
            // btn_Close
            // 
            btn_Close.BackColor = Color.Firebrick;
            btn_Close.BackgroundColor = Color.Firebrick;
            btn_Close.BorderColor = Color.PaleVioletRed;
            btn_Close.BorderRadius = 10;
            btn_Close.BorderSize = 0;
            btn_Close.FlatStyle = FlatStyle.Flat;
            btn_Close.ForeColor = Color.White;
            btn_Close.Image = Properties.Resources.exit_icon;
            btn_Close.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Close.ImeMode = ImeMode.NoControl;
            btn_Close.Location = new Point(476, 82);
            btn_Close.Margin = new Padding(6);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(12, 0, 0, 0);
            btn_Close.Size = new Size(261, 78);
            btn_Close.TabIndex = 13;
            btn_Close.TabStop = false;
            btn_Close.Text = "Cancelar";
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            btn_Close.Click += btn_Close_Click;
            // 
            // btn_Add
            // 
            btn_Add.BackColor = SystemColors.Highlight;
            btn_Add.BackgroundColor = SystemColors.Highlight;
            btn_Add.BorderColor = Color.PaleVioletRed;
            btn_Add.BorderRadius = 10;
            btn_Add.BorderSize = 0;
            btn_Add.FlatStyle = FlatStyle.Flat;
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Properties.Resources.save_icon;
            btn_Add.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Add.ImeMode = ImeMode.NoControl;
            btn_Add.Location = new Point(136, 82);
            btn_Add.Margin = new Padding(6);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(12, 0, 0, 0);
            btn_Add.Size = new Size(261, 78);
            btn_Add.TabIndex = 12;
            btn_Add.TabStop = false;
            btn_Add.Text = "Salvar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_Add_Click;
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(136, 21);
            txt_Name.Margin = new Padding(3, 5, 3, 5);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(601, 39);
            txt_Name.TabIndex = 15;
            txt_Name.TabStop = false;
            // 
            // label6
            // 
            label6.ImageAlign = ContentAlignment.MiddleRight;
            label6.ImeMode = ImeMode.NoControl;
            label6.Location = new Point(12, 24);
            label6.Name = "label6";
            label6.Size = new Size(112, 32);
            label6.TabIndex = 14;
            label6.Text = "Nombre:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SearchTag
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(795, 185);
            Controls.Add(btn_Close);
            Controls.Add(btn_Add);
            Controls.Add(txt_Name);
            Controls.Add(label6);
            Name = "SearchTag";
            Text = "Etiquetas de Busqueda";
            Load += SearchTag_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private TextBox txt_Name;
        private Label label6;
    }
}