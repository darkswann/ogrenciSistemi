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
    public partial class ogrtmnİslem : Form
    {
        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connPath);
        public ogrtmnİslem()
        {
            InitializeComponent();
        }

        void dersleriGetir()
        {
            string sorgu = "SELECT DersId, DersAdi FROM dbo.Dersler";
            SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
            DataTable dt = new DataTable();

            da.Fill(dt); 

            cmbBolum.DataSource = dt;          
            cmbBolum.DisplayMember = "DersAdi"; 
            cmbBolum.ValueMember = "DersId";   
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

        private void ogrtmnİslem_Load(object sender, EventArgs e)
        {
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", connPath);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();

            dersleriGetir();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "" || txtSoyad.Text == "" || cmbBolum.Text == "" || txtTelefon.Text == "" || txtEposta.Text == "" || richAdres.Text == "")
            {
                MessageBox.Show("Lütfen Alanları Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();

                    string sorgu = "INSERT INTO Ogretmenler (Ad,Soyad,BolumBrans,Telefon,Eposta,Maas,Adres) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7)";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", cmbBolum.Text);
                    cmd.Parameters.AddWithValue("@p4", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@p5", txtEposta.Text);
                    cmd.Parameters.AddWithValue("@p6", txtMaas.Text);
                    cmd.Parameters.AddWithValue("@p7", richAdres.Text);
                    cmd.ExecuteNonQuery();

                    LogEkle(txtAd.Text, " Öğretmen eklendi");
                    MessageBox.Show("Öğretmen Eklendi");


                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", connPath);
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

        private void button3_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", connPath);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtID.Text == "")
            {
                MessageBox.Show("Lütfen Güncellenecek Veriyi Seçiniz");
            }
            else
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Ogretmenler SET Ad=@ad, Soyad=@soyad, BolumBrans=@bolum,Telefon=@telefon,EPosta=@eposta,Maas=@maas,Adres=@adres WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@bolum", cmbBolum.Text);
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@eposta", txtEposta.Text);
                    cmd.Parameters.AddWithValue("@maas", Convert.ToDecimal(txtMaas.Text));
                    cmd.Parameters.AddWithValue("@adres", richAdres.Text);
                    cmd.ExecuteNonQuery();

                    LogEkle(txtAd.Text, " Öğretmen güncellendi");
                    MessageBox.Show("Öğretmen Bilgileri Başarıyla Güncellenmiştir");

                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", connPath);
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

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
            txtID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            cmbBolum.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtTelefon.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtEposta.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtMaas.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            richAdres.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            }

            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Lütfen Güncellenecek Veriyi Seçiniz");
            }
            else
            {
                try
                {
                    DialogResult sonuc = MessageBox.Show("Kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (sonuc == DialogResult.Yes)
                    {
                        conn.Open();
                        SqlCommand komut = new SqlCommand("DELETE FROM Ogretmenler WHERE Id=@id", conn);
                        komut.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));
                        komut.ExecuteNonQuery();
                        conn.Close();
                        LogEkle(txtAd.Text, " Öğretmen silindi");
                        MessageBox.Show("Öğretmen Başarıyla Silinmiştir.");
                    }
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", connPath);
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

        private void button9_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "" || txtSoyad.Text == "" || cmbBolum.Text == "" || txtTelefon.Text == "" || txtEposta.Text == "" || richAdres.Text == "")
            {
                MessageBox.Show("Lütfen Alanları Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();

                    string sorgu = "INSERT INTO Ogretmenler (Ad,Soyad,BolumBrans,Telefon,Eposta,Maas,Adres) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7)";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", cmbBolum.Text);
                    cmd.Parameters.AddWithValue("@p4", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@p5", txtEposta.Text);
                    cmd.Parameters.AddWithValue("@p6", txtMaas.Text);
                    cmd.Parameters.AddWithValue("@p7", richAdres.Text);
                    cmd.ExecuteNonQuery();

                    LogEkle(txtAd.Text, " Öğretmen eklendi");
                    MessageBox.Show("Öğretmen Eklendi");


                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ogretmenler", connPath);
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

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            try
            {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Ogretmenler WHERE Ad LIKE '%" + txtArama.Text + "%'",
            connPath);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void txtArama_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Ogretmenler WHERE Ad LIKE '%" + txtArama.Text + "%'",
                connPath);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtAd.Text = "";
            txtSoyad.Text = "";
            cmbBolum.Text = "";
            txtTelefon.Text = "";
            txtEposta.Text = "";
            richAdres.Text = "";
            txtMaas.Text = "";
        }
    }
}
