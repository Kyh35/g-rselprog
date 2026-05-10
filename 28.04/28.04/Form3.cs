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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Paint(object sender, PaintEventArgs e)
        {
            Graphics cizim = this.CreateGraphics(); //cizim yapacağımız alan
            Pen Kalem = new Pen(Color.Magenta, 6); //draw
            SolidBrush f = new SolidBrush(Color.Aqua); //fill
            Point[] noktalar =
                               {new Point(50,50),   new Point(100, 50), 
                                new Point(120, 150), new Point(80, 150) };
            // Bazı komutlar nokta dizisi ister.


            //cizim.DrawLine(Kalem, 50,50,200,200);
            //cizim.DrawLines(new Pen (Color.ForestGreen,4), noktalar);
            // cizim.DrawLines(Kalem, noktalar);
            //cizim.DrawPolygon(Kalem,noktalar);
            //cizim.FillPolygon(f, noktalar);
            //cizim.FillClosedCurve(f, noktalar);
            //cizim.DrawRectangle(Kalem, 150, 50, 100, 50);
             //cizim.FillEllipse(f, 100, 100, 200, 100); //çember
             //cizim.FillEllipse(f, 300, 300, 100, 200); //dikey
             //cizim.FillEllipse(Brushes.LightCoral, 300, 300, 200, 100); //yatay
               cizim.FillPie(f, 300, 300, 200, 100, 0, 90); //yatay daire dilimi
          cizim.FillPie(f, 300, 300, 200, 100, 270, -90); //yatay daire dilimi
            


        }
    }
}
