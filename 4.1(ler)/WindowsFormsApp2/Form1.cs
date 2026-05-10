using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Alanbutton_Click(object sender, EventArgs e)
        {
            int pi = 3;
            int r = Convert.ToInt16(yarıçapbox.Text);
            int alan = pi * r * r;
            AlanBox.Text = alan.ToString();
        }

        private void Çevrebutton_Click(object sender, EventArgs e)
        {
            int pi = 3;
            int r = Convert.ToInt16(yarıçapbox.Text);
            int çevre = 2 * pi * r;
            ÇevreBox.Text = çevre.ToString();
        }

        private void Hacimbutton_Click(object sender, EventArgs e)
        {
            double pi =Math.PI;
            int r = Convert.ToInt16(yarıçapbox.Text);
            double hacim = 4/3 * pi * Math.Pow(r,3);
            HacimBox.Text = hacim.ToString();
        }
    }
}
