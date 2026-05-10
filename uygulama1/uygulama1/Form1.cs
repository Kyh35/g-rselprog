using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uygulama1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


        }
        const int q1 = 0;
        const int q2 = 0;
        const int v = 0;
        const int f = 0;


        private void button1_Click(object sender, EventArgs e)
        {
            

            int de = 0;
            /*
            int q1 = Convert.ToInt32(textBox1.Text);
            int q2 = Convert.ToInt32(textBox2.Text);
            int v = Convert.ToInt32(textBox3.Text);
            int f = Convert.ToInt32(textBox4.Text);
            */
            int.TryParse(textBox1.Text, out int q1); // TryParse, kullanıcıdan gelen metni sayıya çevirmeye çalışır. Eğer başarılı olursa, sayıyı q1 değişkenine atar. Başarısız olursa, q1 değişkeni 0 olarak kalır.
            int.TryParse(textBox2.Text, out int q2);
            int.TryParse(textBox3.Text, out int v);
            int.TryParse(textBox4.Text, out int f);
            if (q1 < 0 || q1 > 100 || q2 < 0 || q2 > 100 || v < 0 || v > 100 || f < 0 || f > 100) 
            {
                MessageBox.Show("Lütfen 0 ile 100 arasında bir değer giriniz.");
                return;
            }
            if (checkBox1.Checked==true)
            {
                de += 10;
            }

            

            double ort_q = (q1 + q2) / 2;
            double ort_d = ort_q * 0.2 + v * 0.3 + f * 0.4+de;
            label5.Text=ort_q.ToString();
            label6.Text = ort_d.ToString();


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label6.Text = "";
            label5.Text = "";


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
