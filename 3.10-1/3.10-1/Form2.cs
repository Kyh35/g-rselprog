using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3._10_1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                int sayi = Convert.ToInt32(listBox1.Items[i]);
                if (sayi >= 10 && sayi <= 99)
                {
                    listBox2.Items.Add(sayi);
                }
                else if (sayi >=100 && sayi <=999)
                {
                    listBox3.Items.Add(sayi);
                }
            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            //Tekrarlı
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            Random r = new Random();
            for (int i = 1; i <= 20; i++) //adım sayısı sabit
            {
                listBox1.Items.Add(r.Next(10, 250));
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
