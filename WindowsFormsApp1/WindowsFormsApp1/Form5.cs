using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        int[] aciler = { 0, 90, 180, 270};
        private void Form5_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Brush[] firca = { Brushes.Magenta, Brushes.Cyan, Brushes.Lime, Brushes.Yellow};
            int boyut = Math.Min(this.ClientSize.Width, this.ClientSize.Height) -100;
            int x=(this.ClientSize.Width - boyut) / 2;
            int y=(this.ClientSize.Height - boyut) / 2;

            for (int i = 0; i < firca.Length; i++) 
                g.FillPie(firca[i], x, y, boyut, boyut, aciler[i], 90); 
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < aciler.Length; i++)
            {
                aciler[i] += 20;
                this.Invalidate();//çizimi tetikler
            }
        }
        string[] hediyeler = {"patlıcan","soğan","hıyar","domates" };
        Random rnd = new Random();
        string hediyesec() 
        {
            return hediyeler [rnd.Next(hediyeler.Length)]; 
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled==false) timer1.Enabled=true;
            else
            {
                timer1.Stop();
                MessageBox.Show("tebrikler " + hediyesec()+" kazandınız!");

            }
        }
    }
}
