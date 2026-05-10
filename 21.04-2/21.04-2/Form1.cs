using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _21._04_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        int s = 0;
        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            s++;
            Form f=new Form();
            f.Text = "SAYFA" + s;
            f.MdiParent = this; //açılan formu bu forma bağladık
            f.Show();
        }

        private void tümünüKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form cocuk in this.MdiChildren)
            {
                cocuk.Close();
                s= 0; s++;
            }
        }

        private void adToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void yatayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            foreach (Form cocuk in this.MdiChildren)
            {
                cocuk.Close(); //önceden açılmış form varsa kapatır

            }
            Form2 frm = new Form2();
            frm.MdiParent = this; 
            frm.Show();

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            foreach (Form cocuk in this.MdiChildren)
            {
                cocuk.Close(); //önceden açılmış form varsa kapatır

            }

            Form3 frm = new Form3();
            frm.MdiParent = this;
            frm.Show();

        }
    }
}
