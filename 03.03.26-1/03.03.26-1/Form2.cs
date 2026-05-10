using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace _03._03._26_1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
            //HESAPLA
        {
            int fiyat = Convert.ToInt32(textBox1.Text);
            int adet = Convert.ToInt32(textBox2.Text);
            double top = adet * fiyat;
            
            if (radioButton1.Checked)
            {
                top = top * 1.01;
                TOPLAMLABEL.Text = "Toplam Tutar: " + top.ToString();
            }
           else if (radioButton2.Checked)
            {
                top = top * 1.08;
                TOPLAMLABEL.Text = "Toplam Tutar: " + top.ToString();
            }
             else if (radioButton3.Checked)
            {
                top = top * 1.18;
                TOPLAMLABEL.Text = "Toplam Tutar: " + top.ToString();
            }
            else if(radioButton4.Checked)
                {
                top = top * 1.25;
                TOPLAMLABEL.Text = "Toplam Tutar: " + top.ToString();
            }
            else
            {
                TOPLAMLABEL.Text = "Toplam Tutar: " + top.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        //TEMİZLE
        {
            textBox1.Clear();
            textBox2.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            TOPLAMLABEL.Text = "";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
