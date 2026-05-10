namespace _4._2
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
            this.işlem = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // sayı1
            // 
            this.sayı1.AutoSize = true;
            this.sayı1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.sayı1.Location = new System.Drawing.Point(69, 69);
            this.sayı1.Name = "sayı1";
            this.sayı1.Size = new System.Drawing.Size(107, 40);
            this.sayı1.TabIndex = 0;
            this.sayı1.Text = "Sayı1";
            // 
            // sayı2
            // 
            this.sayı2.AutoSize = true;
            this.sayı2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.sayı2.Location = new System.Drawing.Point(66, 156);
            this.sayı2.Name = "sayı2";
            this.sayı2.Size = new System.Drawing.Size(107, 40);
            this.sayı2.TabIndex = 1;
            this.sayı2.Text = "Sayı2";
            // 
            // işlem
            // 
            this.işlem.AutoSize = true;
            this.işlem.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.işlem.Location = new System.Drawing.Point(66, 241);
            this.işlem.Name = "işlem";
            this.işlem.Size = new System.Drawing.Size(102, 40);
            this.işlem.TabIndex = 2;
            this.işlem.Text = "İşlem";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.label4.Location = new System.Drawing.Point(462, 233);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(217, 40);
            this.label4.TabIndex = 2;
            this.label4.Text = "+-/* İşlemleri";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.textBox1.Location = new System.Drawing.Point(250, 69);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(170, 48);
            this.textBox1.TabIndex = 1;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.textBox2.Location = new System.Drawing.Point(250, 156);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(170, 48);
            this.textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            this.textBox3.AcceptsTab = true;
            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.textBox3.Location = new System.Drawing.Point(334, 230);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(86, 48);
            this.textBox3.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(219, 318);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(201, 107);
            this.button1.TabIndex = 4;
            this.button1.Text = "HESAPLA";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(720, 511);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.işlem);
            this.Controls.Add(this.sayı2);
            this.Controls.Add(this.sayı1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label sayı1;
        private System.Windows.Forms.Label sayı2;
        private System.Windows.Forms.Label işlem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button button1;
    }
}

