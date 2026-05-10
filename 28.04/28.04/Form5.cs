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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        int x1, y1;//başlangıç noktaları

        private void Form5_MouseUp(object sender, MouseEventArgs e)
        {
            Graphics g = this.CreateGraphics(); //
            Pen kalem = new Pen(Color.Magenta, 6);

            g.DrawLine(kalem, x1, y1, e.X, e.Y);
            // e.x ve e.y bitiş noktalarıdır. Mouse tuşu bırakıldığında çizim yapılır
        }

        private void Form5_MouseDown(object sender, MouseEventArgs e) // mausun tuşuna basıldığında
        {
            x1= e.X;
            y1= e.Y;

            //mausun tuşuna basıldığında başlangıç noktalarını al
            //başlangıç noktalarını olur
        }
    }
}
