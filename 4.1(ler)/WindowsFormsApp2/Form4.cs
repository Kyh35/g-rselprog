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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kullanıcıdan alınan değeri byte türüne dönüştürür ve s değişkenine atar.
           
           

            try
            {

                byte s = Convert.ToByte(textBox1.Text);
                switch (s)
                {
                    case 1: label2.Text = "Pazartesi"; break;
                    case 2: label2.Text = "Salı"; break;
                    case 3: label2.Text = "Çarşamba"; break;
                    case 4: label2.Text = "Perşembe"; break;
                    case 5: label2.Text = "Cuma"; break;
                    case 6: label2.Text = "Cumartesi"; break;
                    case 7: label2.Text = "Pazar"; break;
                    default: label2.Text = "Yanlış"; break;
                }

            }
            catch (Exception ex) {
                MessageBox.Show("sadece rakam gir" + ex);
            }
        }
        private void gün_Click(object sender, EventArgs e)
        {

        }
    }
}
