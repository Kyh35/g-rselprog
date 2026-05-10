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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int s = Convert.ToInt16(textBox1.Text);
            if (s < 5) MessageBox.Show("evde kal");
            else if (5 < s && s <= 10) MessageBox.Show("kayak");
            else if (10 < s && s <= 15) MessageBox.Show("sinema");
            else if (15 < s && s <= 25) MessageBox.Show("futbol");
            else if (25 < s && s <= 30) MessageBox.Show("tenis");
            else MessageBox.Show("deniz");

        }
    }
}
