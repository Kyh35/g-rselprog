using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*int a = Convert.ToInt16(textBox1.Text);
            int b = Convert.ToInt16(textBox2.Text);
            string c = Convert.ToString(textBox3.Text);
            if (c == "+") a + b;*/
            int s1 = Convert.ToInt16(textBox1.Text);
            int s2 = Convert.ToInt16(textBox2.Text);
            switch (textBox3.Text)   
            {
                case "+": MessageBox.Show($"{s1}+{s2}={s1+s2}");break;
                case "-": MessageBox.Show($"{s1}-{s2}={s1-s2}"); break;
                case "*": MessageBox.Show($"{s1}*{s2}={s1*s2}"); break;
                case "/": MessageBox.Show($"{s1}/{s2}={s1/s2}"); break;
                default: MessageBox.Show("Hatalı giriş");break;
            }
            textBox1.Clear();textBox2.Clear();textBox3.Clear();
            textBox1.Focus();//odak 1. boşlukta
        }
    }
}
