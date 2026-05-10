using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _28._04
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        bool çiz;int x1, y1;

        private void Form6_MouseUp(object sender, MouseEventArgs e)
        {
            çiz = false;
        }

        private void Form6_MouseMove(object sender, MouseEventArgs e)
        {
            if (çiz == true)
            {
                Graphics g = this.CreateGraphics();
                Pen kalem = new Pen(Color.Aqua, 6);
                g.DrawLine(kalem, x1, y1, e.X, e.Y);
                x1 = e.X; //başlangıç noktası sürekli güncellenir.
                y1 = e.Y;
            }

            }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Refresh();//formu temizler YAZIYI SİLER
        }

        private void Form6_MouseDown(object sender, MouseEventArgs e)
        {
            // Mouse down olduğunda çizim başlar. Mouse up olduğunda çizim biter.
            çiz = true;
            x1 = e.X; //ilk başlangıç noktası
            y1 = e.Y;
        }
    }
}
