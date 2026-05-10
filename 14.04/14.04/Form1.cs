using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14._04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        int[]sayı=new int[10]; //her olaydan erişilir.
        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            foreach (Control c in this.Controls)
                if (c is TextBox) c.Text = "";
            Random r = new Random();
            for (int i = 0; i < 10; i++) // i döngü değişkeni
            {
                sayı[i] = r.Next(1, 101); // sayı üret ve diziye aktar
                listBox1.Items.Add(sayı[i]); // diziye aktarılan sayıyı listeye de ekle
                button2.Enabled = true; // buton2 aktif olsun
                ac = true; // sıralama hep küçükten büyüğe olsun
            }

        }
        bool ac = true;
        private void button2_Click(object sender, EventArgs e)
        {
            Array.Sort(sayı); // diziyi küçükten büyüğe sırala
            if (ac == true) ac = false; // ac değişkeni true ise false yap, false ise true yap
            else
            {
                Array.Reverse(sayı); // diziyi büyükten küçüğe sırala
                ac = true;
            }
            foreach (int i in sayı)
                listBox2.Items.Add(i); // sıralanmış diziyi listeye ekle

            textBox1.Text=sayı.Max().ToString(); // dizinin en küçük elemanını textbox1'e yaz
            textBox2.Text = sayı.Sum().ToString(); // dizinin elemanlarının toplamını textbox4'e yaz
            textBox3.Text=sayı.Min().ToString(); // dizinin en büyük elemanını textbox3'ye yaz
            textBox4.Text=sayı.Average().ToString(); // dizinin ortalamasını textbox4'e yaz
            
        }
    }
}
