using CustomControllers.WindowsForm.TextBoxs;

namespace Filtec.Formula.Calculator.VolumeDiscount
{
    partial class VolumeDiscount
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
            label1 = new Label();
            txt_desde = new NumericTextBox();
            txt_hasta = new NumericTextBox();
            label3 = new Label();
            txt_descuento = new NumericTextBox();
            groupBox1 = new GroupBox();
            txt_descuentoAutoAumento = new NumericTextBox();
            txt_hastaAutoAumento = new NumericTextBox();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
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
            btn_Close.Location = new Point(372, 236);
            btn_Close.Margin = new Padding(5);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(16, 0, 0, 0);
            btn_Close.Size = new Size(261, 77);
            btn_Close.TabIndex = 26;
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
            btn_Add.Cursor = Cursors.Hand;
            btn_Add.FlatStyle = FlatStyle.Flat;
            btn_Add.ForeColor = Color.White;
            btn_Add.Image = Properties.Resources.save_icon;
            btn_Add.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Add.Location = new Point(86, 236);
            btn_Add.Margin = new Padding(5);
            btn_Add.Name = "btn_Add";
            btn_Add.Padding = new Padding(16, 0, 0, 0);
            btn_Add.Size = new Size(261, 77);
            btn_Add.TabIndex = 25;
            btn_Add.TabStop = false;
            btn_Add.Text = "Salvar";
            btn_Add.TextColor = Color.White;
            btn_Add.UseVisualStyleBackColor = false;
            btn_Add.Click += btn_save_Click;
            // 
            // label1
            // 
            label1.Location = new Point(77, 35);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(105, 32);
            label1.TabIndex = 24;
            label1.Tag = "";
            label1.Text = "Desde:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_desde
            // 
            txt_desde.DecimalPlaces = 0;
            txt_desde.Location = new Point(189, 32);
            txt_desde.Name = "txt_desde";
            txt_desde.Size = new Size(186, 39);
            txt_desde.TabIndex = 27;
            txt_desde.Text = "1";
            // 
            // txt_hasta
            // 
            txt_hasta.DecimalPlaces = 0;
            txt_hasta.Location = new Point(189, 94);
            txt_hasta.Name = "txt_hasta";
            txt_hasta.Size = new Size(186, 39);
            txt_hasta.TabIndex = 27;
            txt_hasta.Text = "10";
            // 
            // label3
            // 
            label3.Location = new Point(11, 151);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(171, 32);
            label3.TabIndex = 24;
            label3.Text = "% Descuento:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_descuento
            // 
            txt_descuento.DecimalPlaces = 0;
            txt_descuento.Location = new Point(189, 149);
            txt_descuento.Name = "txt_descuento";
            txt_descuento.Size = new Size(186, 39);
            txt_descuento.TabIndex = 27;
            txt_descuento.Text = "0";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_descuentoAutoAumento);
            groupBox1.Controls.Add(txt_hastaAutoAumento);
            groupBox1.Location = new Point(383, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(255, 197);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            groupBox1.Text = "Aumento automático";
            // 
            // txt_descuentoAutoAumento
            // 
            txt_descuentoAutoAumento.DecimalPlaces = 0;
            txt_descuentoAutoAumento.Location = new Point(15, 136);
            txt_descuentoAutoAumento.Name = "txt_descuentoAutoAumento";
            txt_descuentoAutoAumento.Size = new Size(203, 39);
            txt_descuentoAutoAumento.TabIndex = 0;
            txt_descuentoAutoAumento.Text = "1";
            // 
            // txt_hastaAutoAumento
            // 
            txt_hastaAutoAumento.DecimalPlaces = 0;
            txt_hastaAutoAumento.Location = new Point(15, 82);
            txt_hastaAutoAumento.Name = "txt_hastaAutoAumento";
            txt_hastaAutoAumento.Size = new Size(203, 39);
            txt_hastaAutoAumento.TabIndex = 0;
            txt_hastaAutoAumento.Text = "10";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Location = new Point(112, 97);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(104, 36);
            checkBox1.TabIndex = 29;
            checkBox1.Text = "Hasta:";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // VolumeDiscount
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(662, 353);
            Controls.Add(checkBox1);
            Controls.Add(groupBox1);
            Controls.Add(txt_desde);
            Controls.Add(txt_hasta);
            Controls.Add(txt_descuento);
            Controls.Add(btn_Close);
            Controls.Add(btn_Add);
            Controls.Add(label1);
            Controls.Add(label3);
            Name = "VolumeDiscount";
            Text = "Descuento por volumen";
            Load += DescuentoPorVolumen_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Add;
        private Label label1;
        private NumericTextBox txt_desde;
        private NumericTextBox txt_hasta;
        private Label label3;
        private NumericTextBox txt_descuento;
        private GroupBox groupBox1;
        private NumericTextBox txt_descuentoAutoAumento;
        private NumericTextBox txt_hastaAutoAumento;
        private CheckBox checkBox1;
    }
}