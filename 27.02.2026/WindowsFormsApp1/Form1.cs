using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //TOPLAMA
            int s1 = Convert.ToInt32(textBox1.Text);
            int s2 = Convert.ToInt32(textBox2.Text);
            int sonuc = s1 + s2;
            sonuçlabel.Text="" + sonuc.ToString();
        }
        private void btnböl_Click(object sender, EventArgs e)
        {
            //BÖLME
            double s1 = Convert.ToDouble(textBox1.Text);
            double s2 = Convert.ToDouble(textBox2.Text);
            double sonuc = s1 / s2;
            sonuçlabel.Text = "" + sonuc.ToString();
        }

        private void btnçıkarma_Click(object sender, EventArgs e)
        {
            //ÇIKARMA
            int s1 = Convert.ToInt32(textBox1.Text);
            int s2 = Convert.ToInt32(textBox2.Text);
            int sonuc = s1 - s2;
            sonuçlabel.Text = "" + sonuc.ToString();
        }

        private void btnçarp_Click(object sender, EventArgs e)
        {
            //ÇARPMA
            int s1 = Convert.ToInt32(textBox1.Text);
            int s2 = Convert.ToInt32(textBox2.Text);
            int sonuc = s1 * s2;
            sonuçlabel.Text = "" + sonuc.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
