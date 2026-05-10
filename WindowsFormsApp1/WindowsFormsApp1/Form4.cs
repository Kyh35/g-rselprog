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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
        Bitmap resim;
        private void button1_Click(object sender, EventArgs e)
        {
            //resim yükle 1
            resim = new Bitmap(Properties.Resources.Ekran_görüntüsü_2026_04_30_225818);
            pictureBox1.Image = resim;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //siyah beyaz
            if (resim == null)
            {
                MessageBox.Show("resim yükleyiniz.");
                return;
            }

            Bitmap yeniresim = new Bitmap(resim);
            for (int x = 0; x < yeniresim.Width; x++) // tek tek tüm pikselleri dolaş
            {
                for (int y = 0; y < yeniresim.Height; y++)
                {

                    Color eski = yeniresim.GetPixel(x, y); //o pikselin rengini al
                    int ort = (eski.R + eski.G + eski.B) / 3;
                    Color yeni = Color.FromArgb(ort, ort, ort); //yeni renk oluştur
                    yeniresim.SetPixel(x, y, yeni);



                }
                pictureBox2.Image = yeniresim;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //kırmızı

            if (resim == null)
            {
                MessageBox.Show("resim yükleyiniz.");
                return;
            }

            Bitmap yeniresim = new Bitmap(resim);
            for (int x = 0; x < yeniresim.Width; x++) // tek tek tüm pikselleri dolaş
            {
                for (int y = 0; y < yeniresim.Height; y++)
                {

                    Color eski = yeniresim.GetPixel(x, y); //o pikselin rengini al
                    
                    Color yeni = Color.FromArgb(255, eski.G, eski.B); //yeni renk oluştur
                    yeniresim.SetPixel(x, y, yeni);



                }
                pictureBox2.Image = yeniresim;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Temizle
            pictureBox1.Image = null;
            pictureBox2.Image = null;
            resim = null;


        }
    }
}

