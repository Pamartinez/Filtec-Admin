namespace Filtec.Formula.Calculator.DescuentoPorVolumen
{
    partial class DescuentoPorVolumen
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
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButton();
            btn_save = new CustomControllers.WindowsForm.Buttons.ImageButton();
            label1 = new Label();
            txt_desde = new CustomControllers.WindowsForm.NumericTextBox();
            txt_hasta = new CustomControllers.WindowsForm.NumericTextBox();
            label3 = new Label();
            txt_descuento = new CustomControllers.WindowsForm.NumericTextBox();
            errorProvider1 = new ErrorProvider(components);
            groupBox1 = new GroupBox();
            txt_descuentoAutoAumento = new CustomControllers.WindowsForm.NumericTextBox();
            txt_hastaAutoAumento = new CustomControllers.WindowsForm.NumericTextBox();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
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
            btn_Close.Location = new Point(408, 227);
            btn_Close.Margin = new Padding(5, 5, 5, 5);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(16, 0, 0, 0);
            btn_Close.Size = new Size(326, 97);
            btn_Close.TabIndex = 26;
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
            btn_save.Location = new Point(49, 227);
            btn_save.Margin = new Padding(5, 5, 5, 5);
            btn_save.Name = "btn_save";
            btn_save.Padding = new Padding(16, 0, 0, 0);
            btn_save.Size = new Size(326, 97);
            btn_save.TabIndex = 25;
            btn_save.TabStop = false;
            btn_save.Text = "Salvar";
            btn_save.TextColor = Color.White;
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(114, 30);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(86, 32);
            label1.TabIndex = 24;
            label1.Tag = "";
            label1.Text = "Desde:";
            // 
            // txt_desde
            // 
            txt_desde.DecimalPlaces = 0;
            txt_desde.Location = new Point(209, 28);
            txt_desde.Name = "txt_desde";
            txt_desde.Size = new Size(355, 39);
            txt_desde.TabIndex = 27;
            txt_desde.Text = "1";
            // 
            // txt_hasta
            // 
            txt_hasta.DecimalPlaces = 0;
            txt_hasta.Location = new Point(209, 89);
            txt_hasta.Name = "txt_hasta";
            txt_hasta.Size = new Size(355, 39);
            txt_hasta.TabIndex = 27;
            txt_hasta.Text = "10";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 152);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(160, 32);
            label3.TabIndex = 24;
            label3.Text = "% Descuento:";
            // 
            // txt_descuento
            // 
            txt_descuento.DecimalPlaces = 0;
            txt_descuento.Location = new Point(209, 152);
            txt_descuento.Name = "txt_descuento";
            txt_descuento.Size = new Size(355, 39);
            txt_descuento.TabIndex = 27;
            txt_descuento.Text = "0";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_descuentoAutoAumento);
            groupBox1.Controls.Add(txt_hastaAutoAumento);
            groupBox1.Location = new Point(582, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(204, 183);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            groupBox1.Text = "Auto Aumento";
            // 
            // txt_descuentoAutoAumento
            // 
            txt_descuentoAutoAumento.DecimalPlaces = 0;
            txt_descuentoAutoAumento.Location = new Point(15, 141);
            txt_descuentoAutoAumento.Name = "txt_descuentoAutoAumento";
            txt_descuentoAutoAumento.Size = new Size(102, 39);
            txt_descuentoAutoAumento.TabIndex = 0;
            txt_descuentoAutoAumento.Text = "1";
            // 
            // txt_hastaAutoAumento
            // 
            txt_hastaAutoAumento.DecimalPlaces = 0;
            txt_hastaAutoAumento.Location = new Point(15, 80);
            txt_hastaAutoAumento.Name = "txt_hastaAutoAumento";
            txt_hastaAutoAumento.Size = new Size(102, 39);
            txt_hastaAutoAumento.TabIndex = 0;
            txt_hastaAutoAumento.Text = "10";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Location = new Point(99, 90);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(104, 36);
            checkBox1.TabIndex = 29;
            checkBox1.Text = "Hasta:";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // DescuentoPorVolumen
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(808, 357);
            Controls.Add(checkBox1);
            Controls.Add(groupBox1);
            Controls.Add(txt_desde);
            Controls.Add(txt_hasta);
            Controls.Add(txt_descuento);
            Controls.Add(btn_Close);
            Controls.Add(btn_save);
            Controls.Add(label1);
            Controls.Add(label3);
            Margin = new Padding(4, 4, 4, 4);
            Name = "DescuentoPorVolumen";
            Text = "Descunto por Volumen";
            Load += DescuentoPorVolumen_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomControllers.WindowsForm.Buttons.ImageButton btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButton btn_save;
        private Label label1;
        private CustomControllers.WindowsForm.NumericTextBox txt_desde;
        private CustomControllers.WindowsForm.NumericTextBox txt_hasta;
        private Label label3;
        private CustomControllers.WindowsForm.NumericTextBox txt_descuento;
        private ErrorProvider errorProvider1;
        private GroupBox groupBox1;
        private CustomControllers.WindowsForm.NumericTextBox txt_descuentoAutoAumento;
        private CustomControllers.WindowsForm.NumericTextBox txt_hastaAutoAumento;
        private CheckBox checkBox1;
    }
}