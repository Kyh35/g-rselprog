using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _17._03
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void ÖNCEKİ_Click(object sender, EventArgs e)
        {
            // 1. sayfa geçiş (önceki sayfa)
            Form1 frm1 = new Form1();
            frm1.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 3. sayfa geçiş (sonraki sayfa)
            Form3 frm3 = new Form3();
            frm3.Show();
            this.Hide();

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox1.Text = Form1.ad;
        }

        private void Form2_Click(object sender, EventArgs e)
        {
            int a = 25;
            int top = a+Form1.b;
            MessageBox.Show("Toplam: " + top);
        }
    }
}
