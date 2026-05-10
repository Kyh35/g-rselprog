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

namespace _28._04_lab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
         int x1, y1;

   
        Random rnd = new Random();
        private void Form1_Load(object sender, EventArgs e)
        {
            
           
           timer1.Start();


        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            x1 = rnd.Next(0, 500);
            y1 = rnd.Next(0, 500);
            this.Refresh();
        }

        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {
            Graphics cizim = this.CreateGraphics();
            SolidBrush f = new SolidBrush(Color.Red);
            e.Graphics.FillPie(f, x1, y1, 40, 40, 0, 360);


            



        }


    }
}
