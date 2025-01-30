namespace Prices.Calculation.VolumeDiscount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VolumeDiscount));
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
            btn_save.Click += btn_save_Click;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            label1.Tag = "";
            // 
            // txt_desde
            // 
            txt_desde.DecimalPlaces = 0;
            resources.ApplyResources(txt_desde, "txt_desde");
            txt_desde.Name = "txt_desde";
            // 
            // txt_hasta
            // 
            txt_hasta.DecimalPlaces = 0;
            resources.ApplyResources(txt_hasta, "txt_hasta");
            txt_hasta.Name = "txt_hasta";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // txt_descuento
            // 
            txt_descuento.DecimalPlaces = 0;
            resources.ApplyResources(txt_descuento, "txt_descuento");
            txt_descuento.Name = "txt_descuento";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_descuentoAutoAumento);
            groupBox1.Controls.Add(txt_hastaAutoAumento);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // txt_descuentoAutoAumento
            // 
            txt_descuentoAutoAumento.DecimalPlaces = 0;
            resources.ApplyResources(txt_descuentoAutoAumento, "txt_descuentoAutoAumento");
            txt_descuentoAutoAumento.Name = "txt_descuentoAutoAumento";
            // 
            // txt_hastaAutoAumento
            // 
            txt_hastaAutoAumento.DecimalPlaces = 0;
            resources.ApplyResources(txt_hastaAutoAumento, "txt_hastaAutoAumento");
            txt_hastaAutoAumento.Name = "txt_hastaAutoAumento";
            // 
            // checkBox1
            // 
            resources.ApplyResources(checkBox1, "checkBox1");
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Name = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // VolumeDiscount
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(checkBox1);
            Controls.Add(groupBox1);
            Controls.Add(txt_desde);
            Controls.Add(txt_hasta);
            Controls.Add(txt_descuento);
            Controls.Add(btn_Close);
            Controls.Add(btn_save);
            Controls.Add(label1);
            Controls.Add(label3);
            Name = "VolumeDiscount";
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