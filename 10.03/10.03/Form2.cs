using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10._03
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FOR_Click(object sender, EventArgs e)
        {
            //FOR
            //DÖNGÜ KAÇ KEZ DÖNDÜ SS
            int top = 0;
            //for (int i = 1;i<100;i+=2) top+=i;
            int s = 0; //Döngünün kaç kez döndüğünü saymak için
            int i, j;
            for (i = 1, j = 10; i < 10 && j >= 5;i++,j--) 
            {
                s++;
                top+=i+j; 
            }
            MessageBox.Show("Toplam: " + top);
            MessageBox.Show("Döngü sayısı " + s);
            MessageBox.Show($"i:{i} ve j:{j}");
            int x = 5, y = 0;
            for (; ; ) //sonsuz döngü
            {
            y+=x*5; //50 kez döner ,250 ye kadar 5 in katı olan sayıları toplar
                x++;
                if (x > 50) break;

            }
        }

        private void WHILE_Click(object sender, EventArgs e)
        {
            int i=1,top=0;
            while (i<100)
                {
                top+=i;//top=top+i 
                i +=2; //bu adımı atlarsak sonsuz döngü olur
            }
            int k = 11,top1=0;
            do // k=11 koşulu sağlamadığı halde 1 kez döngüye girdi
            {
                top1+=k; //k=11 koşulu sağlamadığı halde 1 kez döngüye girdi
                k++;
            }
            while (k<10);

        }

        private void AKTAR_Click(object sender, EventArgs e)
        {
            // AKTAR
            foreach(string satir in richTextBox1.Lines) //richtextboxın her satırını tek tek satir değişkenine atar
            {
                listBox1.Items.Add(satir);
                TOPLA.Enabled = true; // ARTIK listbox dolu olduğu için toplama tuşu aktif 
                richTextBox1.Clear();
            }
        }

        private void TOPLA_Click(object sender, EventArgs e)
        {
            int top = 0;
            foreach (var x in listBox1.Items) //listboxın her bir elemanını tek tek x değişkenine atar
            {
                top += Convert.ToInt16(x);
            }
            MessageBox.Show("Toplam: " + top);

        }
    }
}
 