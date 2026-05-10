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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
             int a = Convert.ToInt32(textBox1.Text); //birim fiyat
            int b = Convert.ToInt32(textBox2.Text); // adet 
            int c = Convert.ToInt32(textBox3.Text); // kdv oranı
            int kdv_dahil = (a * b) *(1+ c / 100);
            Double indirimli_fiyat = kdv_dahil - (kdv_dahil * 0.05); // %5 indirim
            if (checkBox1.Checked == false)
            { 
                label4.Text = kdv_dahil.ToString();
            }
            else
            { 
                label4.Text = indirimli_fiyat.ToString(); 
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
