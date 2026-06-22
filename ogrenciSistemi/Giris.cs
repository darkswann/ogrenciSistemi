using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ogrenciSistemi
{
    public partial class Giris : Form
    {
        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connPath);
       public int failCount = 0;
        bool sifreGoster = false;
        public string kullaniciAdi;
        public static string aktifKullanici;

        public Giris()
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

        private void Form1_Load(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = true;
            txtKullanici.Text = Properties.Settings.Default.username;
            txtSifre.Text = Properties.Settings.Default.password;




        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (chkHatirla.Checked)
                {
                    Properties.Settings.Default.username = txtKullanici.Text;
                    Properties.Settings.Default.password = txtSifre.Text;
                    Properties.Settings.Default.Save();
                }
                else
                {
                    Properties.Settings.Default.username = "";
                    Properties.Settings.Default.password = "";
                    Properties.Settings.Default.Save();
                }
                conn.Open();
                string sorgu = "SELECT COUNT(*) FROM users WHERE username = @p1 AND passwordd = @p2";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@p1", txtKullanici.Text);
                cmd.Parameters.AddWithValue("@p2", txtSifre.Text);
                int result = (int)cmd.ExecuteScalar();
                conn.Close();

                if (result > 0)
                {
                    LogEkle(txtKullanici.Text,"Sisteme Giriş Yaptı.");
                    kullaniciAdi = txtKullanici.Text;
                    aktifKullanici = txtKullanici.Text;
                    mainMenu main = new mainMenu();
                    main.kc = txtKullanici.Text;
                    main.Show();
                }
                else
                {
                    failCount++;
                    MessageBox.Show("Kullanıcı Adınız veya Şifrenin Hatalı Kalan Hakkınız : " + failCount);


                    if (failCount >= 3)
                    {
                        MessageBox.Show("Deneme Hakkınızı Doldurdunuz Hesabınız Bloke Olmuştur!");
                        txtKullanici.Enabled = false;
                        txtSifre.Enabled = false;
                        btnGiris.Enabled = false;
                    }
                }
            }

            catch(Exception ex) {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            sifreGoster = !sifreGoster;

            txtSifre.UseSystemPasswordChar = !sifreGoster;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
