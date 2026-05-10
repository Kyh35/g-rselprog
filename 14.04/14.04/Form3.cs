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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_MouseMove(object sender, MouseEventArgs e)
        {
            textBox1.Text=e.X.ToString(); // mouse'un x koordinatını textbox1'e yaz
            textBox2.Text=e.Y.ToString(); // mouse'un y koordinatını textbox2'ye yaz
        }
    }
}
