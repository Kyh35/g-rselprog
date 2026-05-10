using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _4._2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double s1 = Convert.ToDouble(kilo.Text);
            double s2 = Convert.ToDouble(boy.Text);//metre
            double BMI = s1 / (s2 * s2);
            


            BMItext.Text = BMI.ToString();
            if (BMI > 10 && BMI < 18.5)
                durumunuz.Text = "Zayıf";
            else if (18.5 <= BMI && BMI < 24.9)
                durumunuz.Text = "Normal";
            else if (24.9 <= BMI && BMI < 29.9)
                durumunuz.Text = "Kilou";
            else if (50 < BMI && 30 <= BMI)
                durumunuz.Text = "Obez";
            else 
                durumunuz.Text = "Hata";

            
            

            }
    }
}
