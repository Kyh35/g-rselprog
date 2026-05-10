namespace WindowsFormsApp1
{
    partial class ödev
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
            this.components = new System.ComponentModel.Container();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnTahmin = new System.Windows.Forms.Button();
            this.btnBitir = new System.Windows.Forms.Button();
            this.txtTahmin = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblSure = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnBaslat
            // 
            this.btnBaslat.Location = new System.Drawing.Point(226, 129);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(208, 87);
            this.btnBaslat.TabIndex = 0;
            this.btnBaslat.Text = "OYUNU BAŞLAT";
            this.btnBaslat.UseVisualStyleBackColor = true;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            // 
            // btnTahmin
            // 
            this.btnTahmin.Enabled = false;
            this.btnTahmin.Location = new System.Drawing.Point(226, 245);
            this.btnTahmin.Name = "btnTahmin";
            this.btnTahmin.Size = new System.Drawing.Size(172, 65);
            this.btnTahmin.TabIndex = 1;
            this.btnTahmin.Text = "TAHMİN ET";
            this.btnTahmin.UseVisualStyleBackColor = true;
            this.btnTahmin.Click += new System.EventHandler(this.btnTahmin_Click);
            // 
            // btnBitir
            // 
            this.btnBitir.Location = new System.Drawing.Point(226, 328);
            this.btnBitir.Name = "btnBitir";
            this.btnBitir.Size = new System.Drawing.Size(187, 65);
            this.btnBitir.TabIndex = 2;
            this.btnBitir.Text = "BİTİR";
            this.btnBitir.UseVisualStyleBackColor = true;
            this.btnBitir.Click += new System.EventHandler(this.btnBitir_Click);
            // 
            // txtTahmin
            // 
            this.txtTahmin.Enabled = false;
            this.txtTahmin.Location = new System.Drawing.Point(261, 50);
            this.txtTahmin.Name = "txtTahmin";
            this.txtTahmin.Size = new System.Drawing.Size(218, 26);
            this.txtTahmin.TabIndex = 3;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblSure.Location = new System.Drawing.Point(620, 50);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(48, 32);
            this.lblSure.TabIndex = 4;
            this.lblSure.Text = "60";
            // 
            // ödev
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.txtTahmin);
            this.Controls.Add(this.btnBitir);
            this.Controls.Add(this.btnTahmin);
            this.Controls.Add(this.btnBaslat);
            this.Name = "ödev";
            this.Text = "Sayı Tahmin Oyunu";
            this.Load += new System.EventHandler(this.ödev_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnTahmin;
        private System.Windows.Forms.Button btnBitir;
        private System.Windows.Forms.TextBox txtTahmin;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblSure;
    }
}