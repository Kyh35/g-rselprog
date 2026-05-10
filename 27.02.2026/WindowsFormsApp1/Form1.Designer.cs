namespace WindowsFormsApp1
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
            this.sayı1 = new System.Windows.Forms.Label();
            this.sayı2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.btntop = new System.Windows.Forms.Button();
            this.btnçıkarma = new System.Windows.Forms.Button();
            this.btnçarp = new System.Windows.Forms.Button();
            this.btnböl = new System.Windows.Forms.Button();
            this.Sonuç = new System.Windows.Forms.Label();
            this.sonuçlabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // sayı1
            // 
            this.sayı1.AutoSize = true;
            this.sayı1.Location = new System.Drawing.Point(36, 61);
            this.sayı1.Name = "sayı1";
            this.sayı1.Size = new System.Drawing.Size(56, 20);
            this.sayı1.TabIndex = 0;
            this.sayı1.Text = "SAYI1";
            this.sayı1.Click += new System.EventHandler(this.label1_Click);
            // 
            // sayı2
            // 
            this.sayı2.AutoSize = true;
            this.sayı2.Location = new System.Drawing.Point(36, 145);
            this.sayı2.Name = "sayı2";
            this.sayı2.Size = new System.Drawing.Size(56, 20);
            this.sayı2.TabIndex = 1;
            this.sayı2.Text = "SAYI2";
            this.sayı2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(147, 55);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 26);
            this.textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(147, 142);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 26);
            this.textBox2.TabIndex = 3;
            // 
            // btntop
            // 
            this.btntop.Location = new System.Drawing.Point(69, 230);
            this.btntop.Name = "btntop";
            this.btntop.Size = new System.Drawing.Size(52, 44);
            this.btntop.TabIndex = 4;
            this.btntop.Text = "+";
            this.btntop.UseVisualStyleBackColor = true;
            this.btntop.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnçıkarma
            // 
            this.btnçıkarma.Location = new System.Drawing.Point(236, 230);
            this.btnçıkarma.Name = "btnçıkarma";
            this.btnçıkarma.Size = new System.Drawing.Size(52, 44);
            this.btnçıkarma.TabIndex = 5;
            this.btnçıkarma.Text = "-";
            this.btnçıkarma.UseVisualStyleBackColor = true;
            this.btnçıkarma.Click += new System.EventHandler(this.btnçıkarma_Click);
            // 
            // btnçarp
            // 
            this.btnçarp.Location = new System.Drawing.Point(319, 230);
            this.btnçarp.Name = "btnçarp";
            this.btnçarp.Size = new System.Drawing.Size(49, 44);
            this.btnçarp.TabIndex = 6;
            this.btnçarp.Text = "*";
            this.btnçarp.UseVisualStyleBackColor = true;
            this.btnçarp.Click += new System.EventHandler(this.btnçarp_Click);
            // 
            // btnböl
            // 
            this.btnböl.Location = new System.Drawing.Point(152, 230);
            this.btnböl.Name = "btnböl";
            this.btnböl.Size = new System.Drawing.Size(53, 44);
            this.btnböl.TabIndex = 7;
            this.btnböl.Text = "/";
            this.btnböl.UseVisualStyleBackColor = true;
            this.btnböl.Click += new System.EventHandler(this.btnböl_Click);
            // 
            // Sonuç
            // 
            this.Sonuç.AutoSize = true;
            this.Sonuç.Location = new System.Drawing.Point(36, 318);
            this.Sonuç.Name = "Sonuç";
            this.Sonuç.Size = new System.Drawing.Size(66, 20);
            this.Sonuç.TabIndex = 8;
            this.Sonuç.Text = "SONUÇ";
            this.Sonuç.Click += new System.EventHandler(this.label3_Click);
            // 
            // sonuçlabel
            // 
            this.sonuçlabel.AutoSize = true;
            this.sonuçlabel.Location = new System.Drawing.Point(120, 318);
            this.sonuçlabel.Name = "sonuçlabel";
            this.sonuçlabel.Size = new System.Drawing.Size(0, 20);
            this.sonuçlabel.TabIndex = 9;
            this.sonuçlabel.Click += new System.EventHandler(this.label4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Khaki;
            this.ClientSize = new System.Drawing.Size(427, 413);
            this.Controls.Add(this.sonuçlabel);
            this.Controls.Add(this.Sonuç);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.sayı2);
            this.Controls.Add(this.sayı1);
            this.Controls.Add(this.btnböl);
            this.Controls.Add(this.btnçarp);
            this.Controls.Add(this.btnçıkarma);
            this.Controls.Add(this.btntop);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label sayı1;
        private System.Windows.Forms.Label sayı2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button btntop;
        private System.Windows.Forms.Button btnçıkarma;
        private System.Windows.Forms.Button btnçarp;
        private System.Windows.Forms.Button btnböl;
        private System.Windows.Forms.Label Sonuç;
        private System.Windows.Forms.Label sonuçlabel;
    }
}

