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
    public partial class kullaniciİslemleri : Form
    {
        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connPath);
        public kullaniciİslemleri()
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtKullanici.Text == "" || txtSifre.Text == "" || cmbRol.Text == "")
            {
                MessageBox.Show("Lütfen Alanları Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();

                    string sorgu = "INSERT INTO users (username,passwordd,rolee) values (@p3,@p4,@p5)";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p3", txtKullanici.Text);
                    cmd.Parameters.AddWithValue("@p4", txtSifre.Text);
                    cmd.Parameters.AddWithValue("@p5", cmbRol.Text);
                    cmd.ExecuteNonQuery();


                    LogEkle(txtKullanici.Text, " kullanıcısı eklendi");
                    MessageBox.Show("Kayıt Eklendi");



                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM users", connPath);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void kullaniciİslemleri_Load(object sender, EventArgs e)
        {
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM users", connPath);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(label5.Text == "")
            {
                MessageBox.Show("Lütfen Güncellencek Veriyi Seçiniz");
            }
            else
            {
                try
                {
                    conn.Open();

                    string sorgu = "UPDATE users SET username=@p1, passwordd=@p2, rolee=@p3 WHERE id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue("@p1", txtKullanici.Text);
                    cmd.Parameters.AddWithValue("@p2", txtSifre.Text);
                    cmd.Parameters.AddWithValue("@p3", cmbRol.Text);
                    cmd.Parameters.AddWithValue("@id", label5.Text);

                    cmd.ExecuteNonQuery();

                    LogEkle(txtKullanici.Text, "kullanıcısı güncellendi");
                    MessageBox.Show("Güncelleme başarılı");

                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM users", connPath);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (label5.Text == "")
            {
                MessageBox.Show("Lütfen Silinecek Veriyi Seçiniz");
            }
            else
            {
                try
                {
                    conn.Open();

                    string sorgu = "DELETE FROM users WHERE id=@id";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue("@id", label5.Text);

                    cmd.ExecuteNonQuery();

                    LogEkle(txtKullanici.Text, "kullanıcısı silindi");
                    MessageBox.Show("Silme başarılı");

                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM users", connPath);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                label5.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                txtKullanici.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtSifre.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                cmbRol.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            }

            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
