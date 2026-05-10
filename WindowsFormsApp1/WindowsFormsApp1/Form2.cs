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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        void ekle (int adet , int min=0, int max=100) //min max için varsayılan değerler atadık.
        {
        Random rnd = new Random();
            for (int i = 0; i < adet; i++)
            {//min>max olursa yer değiştirme yapılması gerekir.
                listBox1.Items.Add(rnd.Next(min, max));

            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try 
                {
                    int adet = Convert.ToInt32(textBox1.Text);
                    int min = Convert.ToInt32(textBox2.Text);
                    int max = Convert.ToInt32(textBox3.Text);
                ekle(adet); // bu şekilde kullanılır
                ekle(adet, min, max);
                int top=Form1.topla(5, 8); // bu şekilde kullanılır
            }
            catch { }   
            
        }
      }
    }