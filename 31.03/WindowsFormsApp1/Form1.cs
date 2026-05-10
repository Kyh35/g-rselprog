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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled == false) timer1.Enabled = true;
            else timer1.Enabled = false;
            //timer açıksa kapat, kapalıysa aç
        }
        int s = 60;//zamanlayıcı 60 saniyeden geri sayar.

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random r = new Random();
            if (s!=0)
            {
                this.BackColor = Color.FromArgb(r.Next(256), r.Next(256), r.Next(256));
                s--;
                label1.Text = s.ToString();
            }
            else
            {
                for (; ; ) //butondada yazılabilir
                {
                    this.Top += 10; this.Top -= 10; 
                    //formun konumunu değiştirmek için kullanılır, böylece form hareket ediyor gibi görünür.
                    this.Left += 20; this.Left -= 20; 
                    //formun konumunu değiştirmek için kullanılır, böylece form hareket ediyor gibi görünür.
                }
            }
        }
    }
}
