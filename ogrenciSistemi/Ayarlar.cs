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

namespace ogrenciSistemi
{
    public partial class Ayarlar : Form
    {
        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection baglanti = new SqlConnection(connPath);
        public Ayarlar()
        {
            InitializeComponent();
        }

        private void Ayarlar_Load(object sender, EventArgs e)
        {
            lblSunucu.Text += @" .\SQLEXPRESS";
            lblVeritabani.Text += " ubys";
            lblKullanici.Text += " admin";
            lblSifre.Text += " 1234";
        }

        private void btnTest_Click(object sender, EventArgs e)
        {

            try
            {
                baglanti.Open();
                MessageBox.Show("Bağlantı Başarılı");
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı Başarısız!\n" + ex.Message);
            }

        }
    }
}
