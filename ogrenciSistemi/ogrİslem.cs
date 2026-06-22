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

namespace ogrenciSistemi
{
    public partial class ogrislem : Form
    {
        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connPath);
        public ogrislem()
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

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void ogrislem_Load(object sender, EventArgs e)
        {
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogrenciler",connPath);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if(txtNo.Text == "" ||txtAd.Text == "" || txtSoyad.Text == "" || cmbSinif.Text == "" || txtTelefon.Text == "" || txtEposta.Text == "" || richAdres.Text == "")
            {
                MessageBox.Show("Lütfen Alanları Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();

                    string sorgu = "INSERT INTO Ogrenciler (OgrenciNo,Ad,Soyad,Sinif,Telefon,Eposta,Adres) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7)";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p1", txtNo.Text);
                    cmd.Parameters.AddWithValue("@p2", txtAd.Text);
                    cmd.Parameters.AddWithValue("@p3", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p4", cmbSinif.Text);
                    cmd.Parameters.AddWithValue("@p5", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@p6", txtEposta.Text);
                    cmd.Parameters.AddWithValue("@p7", richAdres.Text);
                    cmd.ExecuteNonQuery();


                    LogEkle(txtAd.Text, " Öğrencisi eklendi");
                    MessageBox.Show("Öğrenci Eklendi");


                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogrenciler", connPath);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();
                }

                catch (Exception ex)
                {
                    conn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (txtNo.Text == "" || txtAd.Text == "" || txtSoyad.Text == "" || cmbSinif.Text == "" || txtTelefon.Text == "" || txtEposta.Text == "" || richAdres.Text == "")
            {
                MessageBox.Show("Lütfen Alanları Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();

                    string sorgu = "INSERT INTO Ogrenciler (OgrenciNo,Ad,Soyad,Sinif,Telefon,Eposta,Adres) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7)";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p1", txtNo.Text);
                    cmd.Parameters.AddWithValue("@p2", txtAd.Text);
                    cmd.Parameters.AddWithValue("@p3", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p4", cmbSinif.Text);
                    cmd.Parameters.AddWithValue("@p5", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@p6", txtEposta.Text);
                    cmd.Parameters.AddWithValue("@p7", richAdres.Text);
                    cmd.ExecuteNonQuery();


                    LogEkle(txtAd.Text, " Öğrencisi eklendi");
                    MessageBox.Show("Öğrenci Eklendi");


                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogrenciler", connPath);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();
                }

                catch (Exception ex)
                {
                    conn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNo.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(lbID.Text == "")
            {
                MessageBox.Show("Lütfen Güncellenecek Veriyi Seçiniz");
            }
            else
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Ogrenciler SET Ad=@ad, Soyad=@soyad, Sinif=@bolum,Telefon=@telefon,Eposta=@eposta,Adres=@adres WHERE OgrenciNo=@id", conn);
                    cmd.Parameters.AddWithValue("@id", lbID.Text);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@bolum", cmbSinif.Text);
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@eposta", txtEposta.Text);
                    cmd.Parameters.AddWithValue("@adres", richAdres.Text);
                    cmd.ExecuteNonQuery();

                    LogEkle(txtAd.Text, " Öğrencisinin güncellendi");
                    MessageBox.Show("Öğrenci Bilgileri Başarıyla Güncellenmiştir");

                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogrenciler", connPath);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                    conn.Close();
                }

                catch (Exception ex)
                {
                    conn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            cmbSinif.Text = "";
            txtTelefon.Clear();
            txtEposta.Clear();
            richAdres.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Ogrenciler WHERE Ad LIKE '%" + txtArama.Text + "%'",
                connPath);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                lbID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                txtAd.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtSoyad.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                cmbSinif.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                txtTelefon.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                txtEposta.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                richAdres.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            }

            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lbID.Text == "")
            {
                MessageBox.Show("Lütfen Silinecek Veriyi Seçiniz");
            }
            else
            {
                try
                {
                    DialogResult sonuc = MessageBox.Show("Kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (sonuc == DialogResult.Yes)
                    {
                        conn.Open();
                        SqlCommand komut = new SqlCommand("DELETE FROM Ogrenciler WHERE OgrenciNo=@id", conn);
                        komut.Parameters.AddWithValue("@id", Convert.ToInt32(lbID.Text));
                        komut.ExecuteNonQuery();
                        conn.Close();
                        LogEkle(txtAd.Text, " Öğrencisi Silinmiştir");
                        MessageBox.Show("Öğrenci Başarıyla Silinmiştir.");
                    }
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogrenciler", connPath);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    conn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogrenciler", connPath);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
