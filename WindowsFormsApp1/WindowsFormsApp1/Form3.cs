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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Opacity += 0.02; // Formun görünürlüğünü artırmak için opaklık değerini artırır
        }

        int a = 10000; // Asal sayıları bulmak istediğimiz sınır değeri

        void asal()
        {
            listBox1.Items.Clear(); // Butona her tıklandığında listeyi temizlemesi için eklendi

            for (int i = 2; i < a; i++)
            {
                bool asalm = true;
                for (int j = 2; j <= i / 2; j++)
                {
                    if (i % j == 0)
                    {
                        asalm = false;
                        break;
                    }
                }

                if (asalm)
                {
                    listBox1.Items.Add(i);
                }
            }
        }// Asal sayıları bulmak için kullanılan asal() metodu. Butona tıklandığında çalışır ve listBox1'e asal sayıları ekler.

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime bas = DateTime.Now;
            asal();
            DateTime bitiş = DateTime.Now;
            TimeSpan fark = bitiş - bas;

            
            label7.Text = "Başlangıç Zamanı : " + bas.ToLongTimeString() + "." + bas.Millisecond.ToString();
            label6.Text = "Bitiş Zamanı : " + bitiş.ToLongTimeString() + "." + bitiş.Millisecond.ToString();
            label8.Text = "Çalışma Süresi : " + fark.TotalSeconds.ToString() + " sn";
            label9.Text = "Asal Sayı Adedi : " + listBox1.Items.Count.ToString();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}