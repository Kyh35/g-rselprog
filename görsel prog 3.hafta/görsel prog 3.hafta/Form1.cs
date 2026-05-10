using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace görsel_prog_3.hafta
{
    public partial class Toplma : Form
    {
        public Toplma()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
            {

                //textbox3.text=textbox1.text+textbox2.text;
                /*.text olan herşey string olarak gelir bu nedenle yukarıdaki işlem 
                 metin birleştirmeden hata vermez , ancak istenilen işlem yapılmaz*/
                int s1 = Convert.ToInt32(textBox1.Text);
                //txtbx1 deki veriyi okur tamsayıya çevirir ve tamsayı tipindeki değişkene aktarır
                int s2 = Convert.ToInt32(textBox2.Text);
                int top = s1 + s2;
                textBox3.Text = top.ToString();
            }
        
        
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
