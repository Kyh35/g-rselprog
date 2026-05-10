using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14._04_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
          
        private void button1_Click(object sender, EventArgs e)
        {
            //zar at
            int[]zar = new int[300];
            Random rnd = new Random();
            for (int i = 0; i < 300; i++)
            {
                zar[i] = rnd.Next(1, 7); // 1-6 arası rastgele sayı
                listBox1.Items.Add(zar[i]);
            }
            int tanebir = 0, taneiki = 0, taneüç = 0, tanedört = 0, tanebeş = 0, tanealtı = 0;
            foreach (int sayi in zar)
            {
                if (sayi == 1)
                {
                    tanebir++;
                }
                if (sayi == 2)
                {
                    taneiki++;
                }
                if (sayi == 3)
                {
                    taneüç++;
                }
                if (sayi == 4)
                {
                    tanedört++;
                }
                if (sayi == 5)
                {
                    tanebeş++;
                }
                if (sayi == 6)
                {
                    tanealtı++;
                }
                // zarda kaç tane bir kaç tane iki var ... 
                // diye sayıp değişkenine eşitler


            }
            listBox2.Items.Add(tanebir);
            listBox2.Items.Add(taneiki);
            listBox2.Items.Add(taneüç);
            listBox2.Items.Add(tanedört);
            listBox2.Items.Add(tanebeş);
            listBox2.Items.Add(tanealtı);
            //hangi sayıdan kaç tane geldiyse listbox2'ye ekler

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int enBuyuk = int.MinValue;
            // En küçük değeri döngüde başlangıç olarak atıyoruz
            //en büyük sayıya ulaşana kadar büyür
            foreach (int a in listBox2.Items)
            {
                int sayi = Convert.ToInt32(a);
                if (sayi > enBuyuk)
                {
                    enBuyuk = sayi;
                }
            }
            listBox2.SelectedItem = enBuyuk;
            //en büyük sayıyı bulup listbox2'de seçer
        }
    }
}
