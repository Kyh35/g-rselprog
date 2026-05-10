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
    public partial class ödev : Form
    {
        int rastgeleSayi;
        int kalanHak;
        int sure;
        bool oyunAktif;
        public ödev()
        {
            InitializeComponent();
        }
        void OyunuSifirla()
        {
            oyunAktif = false;
            timer1.Stop();

            txtTahmin.Enabled = false;
            btnTahmin.Enabled = false;

            txtTahmin.Text = "";
            lblSure.Text = "60";
            lblSure.ForeColor = Color.Black;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ödev_Load(object sender, EventArgs e)
        {
            txtTahmin.Enabled = false;
            btnTahmin.Enabled = false;
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            rastgeleSayi = rnd.Next(1, 101);

            kalanHak = 8;
            sure = 60;
            oyunAktif = true;

            txtTahmin.Enabled = true;
            btnTahmin.Enabled = true;

            lblSure.Text = "60";

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (sure <= 10)
            {
                this.BackColor = this.BackColor == Color.Red ? Color.White : Color.Red;
            }

            sure--;
            lblSure.Text = sure.ToString();

            if (sure <= 10)
            {
                lblSure.ForeColor = lblSure.ForeColor == Color.Red ? Color.Black : Color.Red;
            }

            if (sure == 0)
            {
                timer1.Stop();
                MessageBox.Show("Süre doldu! Sayı: " + rastgeleSayi);
                OyunuSifirla();
            }
        }

        private void btnTahmin_Click(object sender, EventArgs e)
        {
            if (!oyunAktif) return;

            int tahmin = Convert.ToInt32(txtTahmin.Text);
            kalanHak--;

            if (tahmin == rastgeleSayi)
            {
                timer1.Stop();
                int gecenSure = 60 - sure;

                MessageBox.Show("Doğru bildin! Süre: " + gecenSure + " sn");
                OyunuSifirla();
            }
            else if (tahmin < rastgeleSayi)
            {
                MessageBox.Show("Daha büyük gir!");
            }
            else
            {
                MessageBox.Show("Daha küçük gir!");
            }

            if (kalanHak == 0)
            {
                timer1.Stop();
                MessageBox.Show("Hak bitti! Sayı: " + rastgeleSayi);
                OyunuSifirla();
            }
        }

        private void btnBitir_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
                "Pes ediyor musun?",
                "Oyunu Bitir",
                MessageBoxButtons.YesNo
            );

            if (sonuc == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                OyunuSifirla();
            }
        }
    }
}