using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _17._03_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string kullanıcıAdı = "kyh";
        string şifre = "1234";

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //içerik her değiştiğinde buraya girecek
            // en az belirlenen karakter sayısı kadar ife girdi
            if (textBox1.Text==kullanıcıAdı)
            {
                textBox1.Enabled = false;
                textBox2.Enabled = true;
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text == şifre)
            { 
                
                Form2 frm2 = new Form2();
                frm2.Show();
                this.Hide();

            }
        }
    }
}
