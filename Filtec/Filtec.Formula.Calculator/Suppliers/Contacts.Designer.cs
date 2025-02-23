namespace Filtec.Formula.Calculator.Suppliers
{
    partial class Contacts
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
            txt_Phone = new TextBox();
            txt_Name = new TextBox();
            txt_Email = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btn_Add = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            SuspendLayout();
            // 
            // txt_Phone
            // 
            txt_Phone.Location = new Point(171, 93);
            txt_Phone.MaxLength = 20;
            txt_Phone.Name = "txt_Phone";
            txt_Phone.Size = new Size(291, 39);
            txt_Phone.TabIndex = 2;
            txt_Phone.TabStop = false;
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(171, 37);
            txt_Name.MaxLength = 255;
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(436, 39);
            txt_Name.TabIndex = 1;
            txt_Name.TabStop = false;
            // 
            // txt_Email
            // 
            txt_Email.Location = new Point(171, 150);
            txt_Email.MaxLength = 255;
            txt_Email.Name = "txt_Email";
            txt_Email.Size = new Size(436, 39);
            txt_Email.TabIndex = 3;
            txt_Email.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 37);
            label1.Name = "label1";
            label1.Size = new Size(107, 32);
            label1.TabIndex = 4;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 93);
            label2.Name = "label2";
            label2.Size = new Size(112, 32);
            label2.TabIndex = 4;
            label2.Text = "Telefono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 150);
            label3.Name = "label3";
            label3.Size = new Size(91, 32);
            label3.TabIndex = 4;
            label3.Text = "Correo:";
            // 
            // btn_save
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
            btn_Add.Location = new Point(35, 223);
            btn_Add.Margin = new Padding(6);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(12, 0, 0, 0);
            btn_Add.Size = new Size(261, 78);
            btn_Add.TabIndex = 10;
            btn_Add.TabStop = false;
            btn_Add.Text = "Agregar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += BtnAddClick;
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
            btn_Close.Location = new Point(346, 223);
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
            // Contacts
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 338);
            Controls.Add(btn_Add);
            Controls.Add(btn_Close);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_Email);
            Controls.Add(txt_Name);
            Controls.Add(txt_Phone);
            Margin = new Padding(5);
            Name = "Contacts";
            Text = "Contacts";
            Load += Contacts_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txt_Phone;
        private TextBox txt_Name;
        private TextBox txt_Email;
        private Label label1;
        private Label label2;
        private Label label3;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
    }
}