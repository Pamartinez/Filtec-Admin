namespace Filtec.Formula.Calculator.Suppliers
{
    partial class ManageSuppliers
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
            checkedListBox = new CheckedListBox();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            SuspendLayout();
            // 
            // checkedListBox
            // 
            checkedListBox.Location = new Point(12, 12);
            checkedListBox.Name = "checkedListBox";
            checkedListBox.Size = new Size(693, 544);
            checkedListBox.TabIndex = 0;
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
            btn_Close.Location = new Point(730, 116);
            btn_Close.Margin = new Padding(6);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(12, 0, 0, 0);
            btn_Close.Size = new Size(261, 78);
            btn_Close.TabIndex = 11;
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
            btn_Add.Location = new Point(730, 25);
            btn_Add.Margin = new Padding(6);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(12, 0, 0, 0);
            btn_Add.Size = new Size(261, 78);
            btn_Add.TabIndex = 10;
            btn_Add.TabStop = false;
            btn_Add.Text = "Salvar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_Add_Click;
            // 
            // ManageSuppliers
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 576);
            Controls.Add(btn_Close);
            Controls.Add(btn_Add);
            Controls.Add(checkedListBox);
            Margin = new Padding(5);
            Name = "ManageSuppliers";
            Text = "Manego de Proveedores";
            Load += ManageSuppliers_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CheckedListBox checkedListBox;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
    }
}