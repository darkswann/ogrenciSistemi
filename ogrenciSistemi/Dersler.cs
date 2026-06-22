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
    public partial class Dersler : Form
    {
        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection conn = new SqlConnection(connPath);
        public Dersler()
        {
            InitializeComponent();
        }

        void LogEkle(string kullanici, string islem)
        {
            using (SqlConnection conn = new SqlConnection(mainMenu.connPath))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO IslemGecmisi (kullanici, islem) VALUES (@k, @i)", conn);

                cmd.Parameters.AddWithValue("@k", kullanici);
                cmd.Parameters.AddWithValue("@i", islem);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        void ogretmenGetir()
        {
            string sorgu = "SELECT Id, (Ad + ' ' + Soyad) AS OgretmenAdi FROM dbo.Ogretmenler";
            SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbOgr.DataSource = dt;
            cmbOgr.DisplayMember = "OgretmenAdi"; 
            cmbOgr.ValueMember = "Id";             
        }
        private void Dersler_Load(object sender, EventArgs e)
        {
            cmbOgr.SelectedIndex = -1;
            string query = @"
                    SELECT 
    d.DersId,
    d.DersAdi,
    d.Kredi,
    (o.Ad + ' ' + o.Soyad) AS OgretmenAdi
FROM dbo.Dersler d
INNER JOIN dbo.Ogretmenler o ON d.OgretmenId = o.Id";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            ogretmenGetir();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtDersAdi.Text == "" || cmbOgr.Text == "")
            {
                MessageBox.Show("Lütfen Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();
                    string sorgu = "INSERT INTO Dersler (DersAdi, OgretmenId) values (@p1, @p2)";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue("@p1", txtDersAdi.Text);


                    cmd.Parameters.AddWithValue("@p2", cmbOgr.SelectedValue);

                    cmd.ExecuteNonQuery();

                    LogEkle(txtDersAdi.Text, " Dersi Eklendi");
                    MessageBox.Show("Ders Eklendi");


                    string yenilemeSorgusu = @"SELECT 
    d.DersId,
    d.DersAdi,
    d.Kredi,
    d.OgretmenId,
    (o.Ad + ' ' + o.Soyad) AS OgretmenAdi
FROM dbo.Dersler d
INNER JOIN dbo.Ogretmenler o ON d.OgretmenId = o.Id";

                    SqlDataAdapter da = new SqlDataAdapter(yenilemeSorgusu, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    conn.Close();
                }
                catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtDersAdi.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString();
                cmbOgr.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(txtDersAdi.Text == "" || cmbOgr.Text == "")
            {
                MessageBox.Show("Lütfen Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();
                    string sorgu = @"UPDATE Dersler 
                 SET DersAdi = @p1, 
                     OgretmenId = (SELECT Id FROM Ogretmenler WHERE (Ad + ' ' + Soyad) = @p2) 
                 WHERE DersId = @p3";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p1", txtDersAdi.Text);
                    cmd.Parameters.AddWithValue("@p2", cmbOgr.Text);
                    cmd.Parameters.AddWithValue("@p3", dataGridView1.CurrentRow.Cells[0].Value);

                    cmd.ExecuteNonQuery();
                    LogEkle(txtDersAdi.Text, " dersi güncellendi");
                    MessageBox.Show("Ders Güncellendi");


                    string yenilemeSorgusu = @"SELECT d.DersId, d.DersAdi, d.Kredi, (o.Ad + ' ' + o.Soyad) AS OgretmenAdi 
                           FROM dbo.Dersler d 
                           INNER JOIN dbo.Ogretmenler o ON d.OgretmenId = o.Id";

                    SqlDataAdapter da = new SqlDataAdapter(yenilemeSorgusu, conn);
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
            if (txtDersAdi.Text == "" || cmbOgr.Text == "")
            {
                MessageBox.Show("Lütfen Boş Bırakmayınız");
            }
            else
            {
                try
                {
                    conn.Open();
                    string sorgu = "DELETE FROM Dersler WHERE DersId = @p1";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p1", dataGridView1.CurrentRow.Cells[0].Value);
                    cmd.ExecuteNonQuery();
                    LogEkle(txtDersAdi.Text, " dersi silindi");
                    MessageBox.Show("Ders Silindi");
                    txtDersAdi.Clear();
                    cmbOgr.SelectedIndex = -1;
                    string yenilemeSorgusu = @"SELECT d.DersId, d.DersAdi, d.Kredi, (o.Ad + ' ' + o.Soyad) AS OgretmenAdi 
                           FROM dbo.Dersler d 
                           INNER JOIN dbo.Ogretmenler o ON d.OgretmenId = o.Id";

                    SqlDataAdapter da = new SqlDataAdapter(yenilemeSorgusu, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    conn.Close();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
