using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;

namespace _24._04internet
{
    public partial class WebForm1 : System.Web.UI.Page
    {   //global değişkenler
        OleDbConnection baglan = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\kerem\\Desktop\\Database2.accdb");

        protected void Page_Load(object sender, EventArgs e)
        {
            listele();
        }
        void listele()
        {
            //veritabanından datayı çekmek için adapter oluşturduk
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Data", baglan);

            DataTable table = new DataTable();
            da.Fill(table);
            GridView1.DataSource = table;
            GridView1.DataBind();
            baglan.Close();
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            //ekle buttonu
            try
            { 
                OleDbCommand komut = new OleDbCommand("insert into Data (Ad, Soyad, şehir) values (Ad, Soyad,şehir)", baglan);
                komut.Parameters.AddWithValue("Ad", TextBox1.Text);
                komut.Parameters.AddWithValue("Soyad", TextBox2.Text);
                komut.Parameters.AddWithValue("şehir", TextBox3.Text);
                baglan.Open();
                komut.ExecuteNonQuery();
                baglan.Close();
                Response.Write("Kayıt Başarılı");
                listele();

            }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                }

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //çalışmıyo
            //güncelle buttonu
            OleDbCommand komut = new OleDbCommand("update Data set Ad=@Ad, Soyad=@Soyad, şehir=@şehir where Kimlik=@Kimlik", baglan);
            komut.Parameters.AddWithValue("@Kimlik", Convert.ToInt32(GridView1.SelectedRow.Cells[1].Text));
            komut.Parameters.AddWithValue("@Ad", TextBox1.Text);
            komut.Parameters.AddWithValue("@Soyad", TextBox2.Text);
            komut.Parameters.AddWithValue("@şehir", TextBox3.Text);
            baglan.Open();
            komut.ExecuteNonQuery();
            baglan.Close();
            Response.Write("kayıt güncellendi"); 
            listele();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            //sil buttonu
          OleDbCommand komut = new OleDbCommand("delete from Data where Kimlik=@Kimlik", baglan);
            komut.Parameters.AddWithValue("@Kimlik", Convert.ToInt32(GridView1.SelectedRow.Cells[1].Text));
            baglan.Open();
            komut.ExecuteNonQuery();
            baglan.Close();
            Response.Write("kayıt silindi");
            listele();


        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}