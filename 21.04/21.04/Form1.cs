using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _21._04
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
        int s1=0, s2 = 0;//5 olan kazansın
        private void timer1_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();

            pictureBox1.Left += rnd.Next(50, 80);
            pictureBox2.Left += rnd.Next(50, 80); // hareketi sağlar.

            if (pictureBox1.Left + pictureBox1.Width >= label1.Left)
            {
               // timer1.Stop();
               // MessageBox.Show("1. At Kazandı");
                s1+=1;
                label2.Text = "1. At: " + s1;
                pictureBox1.Left = 0;
                pictureBox2.Left = 0;
            }
            if (pictureBox2.Left + pictureBox2.Width >= label1.Left)
            {
                //timer1.Stop();
               // MessageBox.Show("2. At Kazandı");
                s2+=1;
                label3.Text = "2. At: " + s2;
                pictureBox2.Left = 0;
                pictureBox1.Left = 0;
            }
            if (s1 == 5 || s2 == 5)
            {
                timer1.Stop();
                MessageBox.Show("Oyun Bitti"+"\n" +"Skor "+ s1 + "-" + s2);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Left=0;
            pictureBox2.Left=0;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
