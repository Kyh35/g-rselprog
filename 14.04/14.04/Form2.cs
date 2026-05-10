using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14._04
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled==false) timer1.Enabled = true; // timer1 kapalıysa aç
            else timer1.Enabled = false; // timer1 açıksa kapat
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int[]dizi = new int[6]; // 6 elemanlı dizi oluştur
            Random r = new Random();
            int i = 0, s;
                while (i < 6)
                    {
                        s=r.Next(1,50);
                        if (Array.IndexOf(dizi,s)==-1) // dizide yoksa
                        {
                            dizi[i] = s;
                            i++;
                        }
                    }
            Array.Sort(dizi); // diziyi sırala
            foreach(Control c in this.Controls)
                if (c is Label)
                    c.ForeColor = Color.FromArgb(r.Next(256), r.Next(256), r.Next(256));
            label1.Text = dizi[0].ToString();
            label2.Text = dizi[1].ToString();
            label3.Text = dizi[2].ToString();
            label4.Text = dizi[3].ToString();
            label5.Text = dizi[4].ToString();
            label6.Text = dizi[5].ToString();
        }
    }
}
