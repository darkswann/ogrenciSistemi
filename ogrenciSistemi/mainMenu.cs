using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ogrenciSistemi
{
    public partial class mainMenu : Form
    {
        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connPath);
        public string kc;
        public mainMenu()
        {
            InitializeComponent();
        }


        void LogEkle(string kullanici, string islem)
        {
            using (SqlConnection conn = new SqlConnection(connPath))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO IslemGecmisi (kullanici, islem) VALUES (@k, @i)", conn);

                cmd.Parameters.AddWithValue("@k", kullanici);
                cmd.Parameters.AddWithValue("@i", islem);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ogrislem ogrislem = new ogrislem();
            ogrislem.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            kullaniciİslemleri kci = new kullaniciİslemleri();
            kci.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ogrtmnİslem ogretmen = new ogrtmnİslem();
            ogretmen.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            LogEkle(isim.Text, "Sistemden Çıkış Yaptı");
            this.Close();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Dersler drs = new Dersler();
            drs.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ogrislem ogrislem = new ogrislem();
            ogrislem.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ogrtmnİslem ekle = new ogrtmnİslem();
            ekle.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ogrRapor rapor = new ogrRapor();
            rapor.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Dersler drs = new Dersler();
            drs.Show();
        }

        private void mainMenu_Load(object sender, EventArgs e)
        {
            int saat = DateTime.Now.Hour;
            if(saat >= 6 && saat <= 12)
            {
                label23.Text = "Günaydın!";
            }
            else if (saat >= 12 && saat <= 18)
            {
                label23.Text = "İyi Günler!";
            }
            else
            {
                label23.Text = "İyi Akşamlar";
            }
                isim.Text = kc;

            try
            {
                conn.Open();


                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Ogrenciler", conn);
                lblToplamOgrenci.Text = cmd1.ExecuteScalar().ToString(); // ExecuteScalar ilk satırın ilk sütunun değerini verir.


                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Ogretmenler", conn);
                lblToplamOgretmen.Text = cmd2.ExecuteScalar().ToString();


                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Dersler", conn);
                lblToplamDers.Text = cmd3.ExecuteScalar().ToString();

                conn.Close();


                string klasorYolu = @"C:\Users\sahse\OneDrive\Masaüstü\C# Proje\ogrenciSistemi\Raporlar";


                if (Directory.Exists(klasorYolu)) // Exists : bulunuyomu bulunmuyomu
                {

                    string[] pdfDosyalari = Directory.GetFiles(klasorYolu, "*.pdf");


                    lblToplamRapor.Text = pdfDosyalari.Length.ToString();
                }
                else
                {
                    lblToplamRapor.Text = "0";
                }


                SqlConnection conn2 = new SqlConnection(connPath);


                string sorgu = @"SELECT TOP 1 tarih FROM IslemGecmisi WHERE kullanici = @k ORDER BY tarih DESC";


                SqlCommand cmd4 = new SqlCommand(sorgu, conn2);
                cmd4.Parameters.AddWithValue("@k", kc);

                conn2.Open();

                object sonuc = cmd4.ExecuteScalar();

                if (sonuc != null)
                {
                    sonGiris.Text = Convert.ToDateTime(sonuc).ToString("dd.MM.yyyy HH:mm");
                }
                else
                {
                    sonGiris.Text = "Kayıt yok";
                }

                conn2.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler gelirken hata oluştu: " + ex.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Ayarlar ayarlar = new Ayarlar();
            ayarlar.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ogrRapor rapor = new ogrRapor();
            rapor.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Log log = new Log();
            log.Show();
        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }
    }
}
