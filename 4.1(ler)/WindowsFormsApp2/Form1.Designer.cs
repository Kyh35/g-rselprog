namespace WindowsFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.yarıçapbox = new System.Windows.Forms.TextBox();
            this.ÇevreBox = new System.Windows.Forms.TextBox();
            this.AlanBox = new System.Windows.Forms.TextBox();
            this.HacimBox = new System.Windows.Forms.TextBox();
            this.Alanbutton = new System.Windows.Forms.Button();
            this.Çevrebutton = new System.Windows.Forms.Button();
            this.Hacimbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(128, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Yarıçap";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(128, 276);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Çevre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(128, 336);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Alan";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(128, 393);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Hacim";
            // 
            // yarıçapbox
            // 
            this.yarıçapbox.Location = new System.Drawing.Point(213, 84);
            this.yarıçapbox.Name = "yarıçapbox";
            this.yarıçapbox.Size = new System.Drawing.Size(100, 26);
            this.yarıçapbox.TabIndex = 4;
            // 
            // ÇevreBox
            // 
            this.ÇevreBox.Enabled = false;
            this.ÇevreBox.Location = new System.Drawing.Point(211, 273);
            this.ÇevreBox.Name = "ÇevreBox";
            this.ÇevreBox.Size = new System.Drawing.Size(102, 26);
            this.ÇevreBox.TabIndex = 5;
            // 
            // AlanBox
            // 
            this.AlanBox.Enabled = false;
            this.AlanBox.Location = new System.Drawing.Point(211, 334);
            this.AlanBox.Name = "AlanBox";
            this.AlanBox.Size = new System.Drawing.Size(102, 26);
            this.AlanBox.TabIndex = 6;
            // 
            // HacimBox
            // 
            this.HacimBox.Enabled = false;
            this.HacimBox.Location = new System.Drawing.Point(211, 395);
            this.HacimBox.Name = "HacimBox";
            this.HacimBox.Size = new System.Drawing.Size(102, 26);
            this.HacimBox.TabIndex = 7;
            // 
            // Alanbutton
            // 
            this.Alanbutton.Location = new System.Drawing.Point(105, 179);
            this.Alanbutton.Name = "Alanbutton";
            this.Alanbutton.Size = new System.Drawing.Size(111, 46);
            this.Alanbutton.TabIndex = 8;
            this.Alanbutton.Text = "Alan";
            this.Alanbutton.UseVisualStyleBackColor = true;
            this.Alanbutton.Click += new System.EventHandler(this.Alanbutton_Click);
            // 
            // Çevrebutton
            // 
            this.Çevrebutton.Location = new System.Drawing.Point(351, 179);
            this.Çevrebutton.Name = "Çevrebutton";
            this.Çevrebutton.Size = new System.Drawing.Size(111, 46);
            this.Çevrebutton.TabIndex = 9;
            this.Çevrebutton.Text = "Çevre";
            this.Çevrebutton.UseVisualStyleBackColor = true;
            this.Çevrebutton.Click += new System.EventHandler(this.Çevrebutton_Click);
            // 
            // Hacimbutton
            // 
            this.Hacimbutton.Location = new System.Drawing.Point(228, 179);
            this.Hacimbutton.Name = "Hacimbutton";
            this.Hacimbutton.Size = new System.Drawing.Size(111, 46);
            this.Hacimbutton.TabIndex = 10;
            this.Hacimbutton.Text = "Hacim";
            this.Hacimbutton.UseVisualStyleBackColor = true;
            this.Hacimbutton.Click += new System.EventHandler(this.Hacimbutton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGreen;
            this.ClientSize = new System.Drawing.Size(563, 450);
            this.Controls.Add(this.Hacimbutton);
            this.Controls.Add(this.Çevrebutton);
            this.Controls.Add(this.Alanbutton);
            this.Controls.Add(this.HacimBox);
            this.Controls.Add(this.AlanBox);
            this.Controls.Add(this.ÇevreBox);
            this.Controls.Add(this.yarıçapbox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Daire ve Küre";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox yarıçapbox;
        private System.Windows.Forms.TextBox ÇevreBox;
        private System.Windows.Forms.TextBox AlanBox;
        private System.Windows.Forms.TextBox HacimBox;
        private System.Windows.Forms.Button Alanbutton;
        private System.Windows.Forms.Button Çevrebutton;
        private System.Windows.Forms.Button Hacimbutton;
    }
}

