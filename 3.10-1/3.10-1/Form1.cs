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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Tekrarlı
            listBox1.Items.Clear();
            Random r = new Random();
            for (int i = 1; i <= 10; i++) //adım sayısı sabit
            {
                listBox1.Items.Add(r.Next(1,101));
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Tekrarsız
            listBox1.Items.Clear();
            Random r = new Random();
            int s = 0, i = 0;

            while (s < 10)
            {
                i++;
                int x=r .Next(1,101);
                if (listBox1.Items.IndexOf(x) == -1) //sayı listede yoksa ekler
                {
                    listBox1 .Items.Add(x);
                    s++;

                }
            }

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
