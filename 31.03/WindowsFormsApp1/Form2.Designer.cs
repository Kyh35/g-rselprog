namespace WindowsFormsApp1
{
    partial class Form2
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
            this.button1 = new System.Windows.Forms.Button();
            this.saatlabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.uykusüresi = new System.Windows.Forms.TextBox();
            this.yaşanangün = new System.Windows.Forms.TextBox();
            this.uyunansaat = new System.Windows.Forms.TextBox();
            this.uyunangüntext = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.yaş = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(296, 302);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 52);
            this.button1.TabIndex = 0;
            this.button1.Text = "HESAPLA";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // saatlabel
            // 
            this.saatlabel.AutoSize = true;
            this.saatlabel.Location = new System.Drawing.Point(12, 9);
            this.saatlabel.Name = "saatlabel";
            this.saatlabel.Size = new System.Drawing.Size(51, 20);
            this.saatlabel.TabIndex = 1;
            this.saatlabel.Text = "label1";
            this.saatlabel.Click += new System.EventHandler(this.saatlabel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(237, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(283, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "GÜNLÜK ORTALAMA UYKU SÜRESİ";
            // 
            // uykusüresi
            // 
            this.uykusüresi.Location = new System.Drawing.Point(324, 107);
            this.uykusüresi.Name = "uykusüresi";
            this.uykusüresi.Size = new System.Drawing.Size(132, 26);
            this.uykusüresi.TabIndex = 3;
            this.uykusüresi.TextChanged += new System.EventHandler(this.uykusüresi_TextChanged);
            // 
            // yaşanangün
            // 
            this.yaşanangün.Enabled = false;
            this.yaşanangün.Location = new System.Drawing.Point(41, 379);
            this.yaşanangün.Name = "yaşanangün";
            this.yaşanangün.Size = new System.Drawing.Size(100, 26);
            this.yaşanangün.TabIndex = 4;
            // 
            // uyunansaat
            // 
            this.uyunansaat.Enabled = false;
            this.uyunansaat.Location = new System.Drawing.Point(646, 271);
            this.uyunansaat.Name = "uyunansaat";
            this.uyunansaat.Size = new System.Drawing.Size(100, 26);
            this.uyunansaat.TabIndex = 5;
            // 
            // uyunangüntext
            // 
            this.uyunangüntext.Enabled = false;
            this.uyunangüntext.Location = new System.Drawing.Point(646, 379);
            this.uyunangüntext.Name = "uyunangüntext";
            this.uyunangüntext.Size = new System.Drawing.Size(100, 26);
            this.uyunangüntext.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(320, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "DOĞUM TARİHİ";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(271, 236);
            this.dateTimePicker1.MinDate = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(235, 26);
            this.dateTimePicker1.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(587, 334);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(159, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "Toplam Uyunan Gün:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(41, 334);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(168, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Toplam Yaşanan Gün:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(41, 220);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "Yaş";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(584, 224);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(162, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Toplam Uyunan Saat:";
            // 
            // yaş
            // 
            this.yaş.Enabled = false;
            this.yaş.Location = new System.Drawing.Point(41, 260);
            this.yaş.Name = "yaş";
            this.yaş.Size = new System.Drawing.Size(100, 26);
            this.yaş.TabIndex = 5;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.uyunangüntext);
            this.Controls.Add(this.yaş);
            this.Controls.Add(this.uyunansaat);
            this.Controls.Add(this.yaşanangün);
            this.Controls.Add(this.uykusüresi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.saatlabel);
            this.Controls.Add(this.button1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label saatlabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox uykusüresi;
        private System.Windows.Forms.TextBox yaşanangün;
        private System.Windows.Forms.TextBox uyunansaat;
        private System.Windows.Forms.TextBox uyunangüntext;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox yaş;
        private System.Windows.Forms.Timer timer1;
    }
}