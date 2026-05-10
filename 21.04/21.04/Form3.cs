using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _21._04
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //richTextBox1.Text+=listBox1.SelectedItem + "\n";
            richTextBox1.Text += listBox1.SelectedItem+Environment.NewLine;
            richTextBox1.AppendText(listBox1.SelectedItem + "\n");
        }

        private void font_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            richTextBox1.SelectionFont = fontDialog1.Font;
            //richTextBox1.Font = fontDialog1.Font;
            textBox1.Font = fontDialog1.Font;

        }

        private void RENK_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            richTextBox1.SelectionColor = colorDialog1.Color;
            textBox1.ForeColor=colorDialog1.Color;

        }

        private void arkaplan_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            richTextBox1.SelectionBackColor=colorDialog1.Color;
            textBox1.BackColor=colorDialog1.Color;
        }

        private void kes_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void kopyala_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
            textBox1.Copy();
        }

        private void gerial_Click(object sender, EventArgs e)
        {
            richTextBox1.Undo();
            textBox1.Undo();
        }

        private void yapıştır_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
            textBox1.Paste();
        }

        private void temizle_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            textBox1.Clear();
        }
    }
}
