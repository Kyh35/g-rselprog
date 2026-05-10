using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _17._03_2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            Random r = new Random();
            Point konum = new Point(r.Next(this.Width-button1.Width),
                                    r.Next(this.Height-button1.Height));
            // x ve y koordinatları için rastgele değerler oluşturuyoruz
            button1.Location = konum;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tebrikler, kazandınız!");
        }
    }
}
