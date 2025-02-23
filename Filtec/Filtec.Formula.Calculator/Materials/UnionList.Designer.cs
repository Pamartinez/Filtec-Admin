namespace Filtec.Formula.Calculator.Materials
{
    partial class UnionList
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            btn_Close = new CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft();
            ((System.ComponentModel.ISupportInitialize)superValidator1).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BorderStyle = BorderStyle.Fixed3D;
            flowLayoutPanel1.Location = new Point(16, 15);
            flowLayoutPanel1.Margin = new Padding(4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(649, 430);
            flowLayoutPanel1.TabIndex = 0;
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
            btn_Close.Location = new Point(404, 469);
            btn_Close.Margin = new Padding(6);
            btn_Close.Name = "btn_Close";
            btn_Close.Padding = new Padding(12, 0, 0, 0);
            btn_Close.Size = new Size(261, 78);
            btn_Close.TabIndex = 10;
            btn_Close.TabStop = false;
            btn_Close.Text = "Cancelar";
            btn_Close.TextColor = Color.White;
            btn_Close.UseVisualStyleBackColor = false;
            btn_Close.Click += btn_Close_Click;
            // 
            // UnionList
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(672, 566);
            Controls.Add(btn_Close);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(5);
            Name = "UnionList";
            Text = "";
            Load += UnionList_Load;
            ((System.ComponentModel.ISupportInitialize)superValidator1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private CustomControllers.WindowsForm.Buttons.ImageButtonMiddleLeft btn_Close;
    }
}