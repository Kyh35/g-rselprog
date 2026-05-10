using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _21._04_2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
            

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            progressBar1.Increment(rnd.Next(5, 10));
            int deger = progressBar1.Value;
            
            label1.Text =  "%" + deger ;
            if (deger <= 20) label2.Text = "Program Yükleniyor...";
            else if (20 < deger && deger <= 70) label2.Text = "Güvenlik Modülü Yükleniyor...";
            else if (70 < deger && deger <= 95) label2.Text = "Veritabanı Bağlantısı Yükleniyor...";
            else if (95 < deger && deger <= 100) label2.Text = "Program Başlatılıyor...";
            else
            {
                label2.Text = "Yükleme tamamlandı";
                timer1.Stop();
                button1.Enabled = true;
            }
        }
    }
}
