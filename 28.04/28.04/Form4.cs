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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        int baslangic = 90;
        private void Form4_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = this.CreateGraphics();
            SolidBrush f1 = new SolidBrush(Color.Aqua);
            SolidBrush f2 = new SolidBrush(Color.Lime);
            
            g.FillPie(f1,40,20,this.Width-90,this.Width-90,baslangic,180);
            g.FillPie(f2, 40, 20, this.Width -90, this.Width - 90, baslangic, -180);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //sağa döndür
            baslangic+= 45;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //sola döndür
            baslangic -= 45;

        }
    }
}
