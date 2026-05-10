using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _28._04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Progressbar_Click(object sender, EventArgs e)
        {
            foreach(Form cocuk in this.MdiChildren)
                cocuk.Close();
            Form2 frm = new Form2();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            //çizimler

            foreach (Form cocuk in this.MdiChildren)
                cocuk.Close();
            Form3 frm = new Form3();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            foreach (Form cocuk in this.MdiChildren)
                cocuk.Close();
            Form4 frm = new Form4();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            foreach (Form cocuk in this.MdiChildren)
                cocuk.Close();
            Form5 frm = new Form5();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            foreach (Form cocuk in this.MdiChildren)
                cocuk.Close();
            Form6 frm = new Form6();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
