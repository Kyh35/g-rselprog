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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {
            //tooltip açılınca meydana gelir
            textBox1.Enabled = true;


        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        
        {
            if (e.KeyChar==(char)Keys.Enter) //Enter tuşuna basılıp basılmadığını kontrol eder
            {
                if (textBox1.Text != "")
                {
                    MessageBox.Show("Merhaba " + textBox1.Text);
                    textBox2.Enabled = true;
                }
                else
                    MessageBox.Show("Boş bırakma !");
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                int s = textBox2.Text.Length;
                    if (s<=16 && s>=0)
                    {bool buyuk = false,kucuk = false,
                    rakam = false,sembol = false;
                    foreach (char c in textBox2.Text) //textBox2'deki her karakteri tek tek kontrol eder
                    {
                        if (char.IsUpper(c))
                        { buyuk = true; } //büyükharf koşulunu sağladı
                        if (char.IsLower(c))
                        { kucuk = true; }//küçükharf koşulunu sağladı
                        if (char.IsDigit(c))
                        { rakam = true; } //rakam koşulunu sağladı
                        if (char.IsPunctuation(c))
                        { sembol = true; } //sembol koşulunu sağladı
                    }
                    if (buyuk && kucuk && rakam && sembol)
                    {
                        MessageBox.Show("Şifre oluşturuldu");
                    }
                    else
                        MessageBox.Show("Şifre koşullarını sağlamıyor");




                }
                    else
                        MessageBox.Show("Uzunluk doğru değil");
            }
        }
    }
}
