namespace _10._03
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
            this.FOR = new System.Windows.Forms.Button();
            this.WHILE = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.AKTAR = new System.Windows.Forms.Button();
            this.TOPLA = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FOR
            // 
            this.FOR.Location = new System.Drawing.Point(285, 22);
            this.FOR.Name = "FOR";
            this.FOR.Size = new System.Drawing.Size(101, 51);
            this.FOR.TabIndex = 4;
            this.FOR.Text = "FOR";
            this.FOR.UseVisualStyleBackColor = true;
            this.FOR.Click += new System.EventHandler(this.FOR_Click);
            // 
            // WHILE
            // 
            this.WHILE.Location = new System.Drawing.Point(285, 96);
            this.WHILE.Name = "WHILE";
            this.WHILE.Size = new System.Drawing.Size(101, 49);
            this.WHILE.TabIndex = 4;
            this.WHILE.Text = "WHILE";
            this.WHILE.UseVisualStyleBackColor = true;
            this.WHILE.Click += new System.EventHandler(this.WHILE_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(81, 142);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(154, 182);
            this.richTextBox1.TabIndex = 9;
            this.richTextBox1.Text = "";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new System.Drawing.Point(418, 140);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(143, 184);
            this.listBox1.TabIndex = 11;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // AKTAR
            // 
            this.AKTAR.Location = new System.Drawing.Point(285, 187);
            this.AKTAR.Name = "AKTAR";
            this.AKTAR.Size = new System.Drawing.Size(101, 66);
            this.AKTAR.TabIndex = 4;
            this.AKTAR.Text = "Aktar";
            this.AKTAR.UseVisualStyleBackColor = true;
            this.AKTAR.Click += new System.EventHandler(this.AKTAR_Click);
            // 
            // TOPLA
            // 
            this.TOPLA.Enabled = false;
            this.TOPLA.Location = new System.Drawing.Point(470, 352);
            this.TOPLA.Name = "TOPLA";
            this.TOPLA.Size = new System.Drawing.Size(119, 66);
            this.TOPLA.TabIndex = 4;
            this.TOPLA.Text = "topla";
            this.TOPLA.UseVisualStyleBackColor = true;
            this.TOPLA.Click += new System.EventHandler(this.TOPLA_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(683, 495);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.TOPLA);
            this.Controls.Add(this.AKTAR);
            this.Controls.Add(this.WHILE);
            this.Controls.Add(this.FOR);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button FOR;
        private System.Windows.Forms.Button WHILE;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button AKTAR;
        private System.Windows.Forms.Button TOPLA;
    }
}