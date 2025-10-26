using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OkulYonetim
{
    public partial class FrmOgrenciNotlari : Form
    {
        public FrmOgrenciNotlari()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-29IUMJH\\MSSQL_SERVER;Initial Catalog=OkulYonetimDB;Integrated Security=True");
        public string numara;
        private void FrmOgrenciNotlari_Load(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Select DersAd,Sinav1,Sinav2,Sinav3,Ortalama,Durum From Tbl_Notlar inner join Tbl_Dersler on Tbl_Notlar.Dersid=Tbl_Dersler.Dersid where Ogrenciid=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", FrmOgrenciGiris.Ogrenciid);

        }
    }
}
