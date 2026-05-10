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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
                /* try
                 {
                     int s1 = Convert.ToInt16(textBox1.Text);
                     int s2 = Convert.ToInt16(textBox2.Text);
                     SONUC_label.Text = (s1 / s2).ToString();
                 }
                 catch
                 {
                     MessageBox.Show("Hata var");
                 }
                */
            //v2
            
             try
            {
                int s1 = Convert.ToInt16(textBox1.Text);
                int s2 = Convert.ToInt16(textBox2.Text);
                SONUC_label.Text = (s1 / s2).ToString();
            }
            catch (Exception ex)
            
                {
                    MessageBox.Show("Hata var" + Environment.NewLine + ex.Message);
                    // MessageBox.Show("Hata var\n" + ex.Message);
                }
            
            //v3
           /* try
            {
                int s1 = Convert.ToInt16(textBox1.Text);
                int s2 = Convert.ToInt16(textBox2.Text);
                SONUC_label.Text = (s1 / s2).ToString();
            }
            catch (OverflowException)
            {
                {
                    MessageBox.Show("Hata var\nSayınız çok büyük ya da çok küçük");
                }
            }
            catch (DivideByZeroException)
            {
                {

                    MessageBox.Show("2.sayıyı sıfırdan farklı gir");
                    textBox2.Clear();

                }
            }
            catch (FormatException)
            {
                {
                    MessageBox.Show("doğru veri gir");

                }
            }
            catch
            {
                MessageBox.Show("ön görülemeyen hata ");
            }
            finally
            {
                MessageBox.Show("kapatılıyor");
                Application.Exit();
            }
            */
        }
    }
}
