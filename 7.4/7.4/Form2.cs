using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _7._4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {/*
            int[] s = new int[5];
            s[0] = 4 ; s[2] = 7; // s[5] = 5; indis hatası verir
            foreach (int i in s) 
                listBox1.Items.Add(i);
            *//*
            string[] günler = {"Salı" , "Perşembe", "Cuma" };
            günler[1] = "Çarşamba";
            foreach (string g in günler)
                listBox1.Items.Add(g);
            */
            
    //Kullanıcının belirttiği sayıda çift sayılar 0'dan başlayarak listeye ekleniyor büyükten küçüğe sıralanıyor
            
            int s = Convert.ToInt32(textBox1.Text); //kullanıcı eleman sayısını belirledi
            int[]dizi = new int[s];              
            for (int i=0; i<s;i++) // döngü değişkeni aynı zamanda dizinin indisidir.
            {
                dizi[i] = 2 * i; 

            }
            Array.Sort(dizi); //diziyi küçükten büyüğe sıralar
            Array.Reverse(dizi); //diziyi ters çevirir 
            foreach(int i in dizi)
                listBox1.Items.Add(i);
        }
    }
}
