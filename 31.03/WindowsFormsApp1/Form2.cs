using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte s = Convert.ToByte(uykusüresi.Text); // uyku süresini öğren
            if (s > 0 && s < 24)
            {
                TimeSpan fark = DateTime.Now - dateTimePicker1.Value;
                int yas = DateTime.Now.Year - dateTimePicker1.Value.Year;
                yaş.Text = yas.ToString();
                yaşanangün.Text = fark.Days.ToString();
                uyunansaat.Text = (fark.Days * s).ToString();
                uyunangüntext.Text = (fark.Days * s / 24).ToString();
            }
            else MessageBox.Show("Yanlış veri");
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void saatlabel_Click(object sender, EventArgs e)
        {

        }

        private void uykusüresi_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            saatlabel.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            saatlabel.Text = DateTime.Now.ToLongTimeString();
        }
    }
}
