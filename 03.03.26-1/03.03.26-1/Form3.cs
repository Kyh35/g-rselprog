using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03._03._26_1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            veri.Text = "";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
            //kullanıcı seçili eleman değitiğinde buraya girer
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
               //EKLE BUTONU
            listBox1.Items.Add(textBox1.Text);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //ARA BUTONU
            veri.Text = listBox1.FindString(textBox2.Text).ToString();
            //veri.Text = listBox1.Items.IndexOf(textBox2.Text).ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //AYNI İŞİ YAPAR
            //sil tuşu
            listBox1.Items.Remove(listBox1.SelectedItems);
            listBox1.Items.RemoveAt(listBox1.SelectedIndex);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //TEMİZLEME
            textBox1.Clear();
            textBox2.Clear();
            listBox1.Items.Clear();
            veri.Text = "";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "mavi") this.BackColor = Color.Blue;
            else if (comboBox1.Text == "sarı") this.BackColor = Color.Yellow;
            else if (comboBox1.Text == "beyaz") this.BackColor = Color.White;
            {
            }
        }         
    }
}
