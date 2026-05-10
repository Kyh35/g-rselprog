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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) //timmer açıksa
            {
                timer1.Enabled = false;
                listBox1.Items.Add($"{progressBar1.Value}:{progressBar2.Value}:{progressBar3.Value}");
                
            }

            else timer1.Enabled = true; 
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value =DateTime.Now.Hour;
            progressBar2.Value =DateTime.Now.Minute;
            progressBar3.Value = DateTime.Now.Second;
        }
    }
}
