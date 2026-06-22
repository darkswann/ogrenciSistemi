using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Drawing.Printing;
using Excel = Microsoft.Office.Interop.Excel;



using iTextFont = iTextSharp.text.Font;

namespace ogrenciSistemi
{
    public partial class ogrRapor : Form
    {

        public static string connPath = @"Data Source=HUSYNLLL;Initial Catalog=ubys;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection baglanti = new SqlConnection(connPath);

        public ogrRapor()
        {
            InitializeComponent();
        }

        private void ogrRapor_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            string secilen = comboBox4.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(secilen))
            {
                MessageBox.Show("Seçim yap!");
                return;
            }

            string query = "";

            if (secilen == "Öğrenci Listesi")
                query = "SELECT * FROM Ogrenciler";

            else if (secilen == "Öğretmen Listesi")
                query = "SELECT * FROM Ogretmenler";

            else if (secilen == "Ders Listesi")
                query = "SELECT * FROM Dersler";

            else
            {
                MessageBox.Show("Geçersiz seçim!");
                return;
            }

            SqlDataAdapter da = new SqlDataAdapter(query, connPath);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

        }


        private void button2_Click(object sender, EventArgs e)
        {
            string secilenRaporTuru = comboBox4.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(secilenRaporTuru))
            {
                MessageBox.Show("Lütfen rapor türü seç!");
                return;
            }

            DataTable dt = new DataTable();

            try
            {
                if (secilenRaporTuru == "Öğrenci Listesi")
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Ogrenciler",
                        connPath
                    );
                    da.Fill(dt);
                }
                else if (secilenRaporTuru == "Öğretmen Listesi")
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Ogretmenler",
                        connPath
                    );
                    da.Fill(dt);
                }
                else if (secilenRaporTuru == "Ders Listesi")
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Dersler",
                        connPath
                    );
                    da.Fill(dt);
                }
                else
                {
                    MessageBox.Show("Geçersiz seçim!");
                    return;
                }

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Veri bulunamadı!");
                    return;
                }
                string dosyaAdi = secilenRaporTuru + "_Raporu.pdf";

                string dosyaYolu = Path.Combine(
                    @"C:\Users\sahse\OneDrive\Masaüstü\C# Proje\ogrenciSistemi\Raporlar",
                    dosyaAdi
                );
                Document pdfDokuman = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDokuman, new FileStream(dosyaYolu, FileMode.Create));

                pdfDokuman.Open();

                string fontYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "Arial.ttf");
                BaseFont bf = BaseFont.CreateFont(fontYolu, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);

                iTextFont baslikFont = new iTextFont(bf, 18, iTextFont.BOLD);
                iTextFont icerikFont = new iTextFont(bf, 10, iTextFont.NORMAL);
                string baslikText = "";

                switch (secilenRaporTuru)
                {
                    case "Öğrenciler":
                        baslikText = "ÖĞRENCİ RAPORU";
                        break;

                    case "Öğretmenler":
                        baslikText = "ÖĞRETMEN RAPORU";
                        break;

                    case "Dersler":
                        baslikText = "DERS RAPORU";
                        break;

                    default:
                        baslikText = "GENEL RAPOR";
                        break;
                }
                Paragraph baslik = new Paragraph(baslikText + "\n\n", baslikFont);
                baslik.Alignment = Element.ALIGN_CENTER;
                pdfDokuman.Add(baslik);
                Paragraph tarih = new Paragraph(
                    "Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\n\n",
                    icerikFont
                );
                tarih.Alignment = Element.ALIGN_RIGHT;
                pdfDokuman.Add(tarih);

                PdfPTable pdfTablo = new PdfPTable(dt.Columns.Count);
                pdfTablo.WidthPercentage = 100;

                foreach (DataColumn sutun in dt.Columns)
                {
                    PdfPCell hucre = new PdfPCell(new Phrase(sutun.ColumnName, icerikFont));
                    hucre.BackgroundColor = BaseColor.LIGHT_GRAY;
                    pdfTablo.AddCell(hucre);
                }

                foreach (DataRow satir in dt.Rows)
                {
                    foreach (var veri in satir.ItemArray)
                    {
                        pdfTablo.AddCell(new Phrase(veri.ToString(), icerikFont));
                    }
                }

                pdfDokuman.Add(pdfTablo);
                pdfDokuman.Close();

                MessageBox.Show("PDF başarıyla oluşturuldu!\n" + dosyaYolu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }


        private DataTable RaporVerileriniGetir(string raporTuru, string sinif)
        {
            DataTable veriTablosu = new DataTable();


            string sorgu = "SELECT OgrenciNo, Ad, Soyad, Sinif FROM Ogrenciler WHERE 1=1";


            if (!string.IsNullOrEmpty(sinif))
            {
                sorgu += " AND Sinif = @sinif";
            }


            using (SqlConnection baglanti = new SqlConnection(connPath))
            {
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    if (!string.IsNullOrEmpty(sinif))
                    {
                        komut.Parameters.AddWithValue("@sinif", sinif);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(komut))
                    {
                        try
                        {
                            baglanti.Open();
                            da.Fill(veriTablosu);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return null;
                        }
                    }
                }
            }

            return veriTablosu;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string secilen = comboBox4.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(secilen))
            {
                MessageBox.Show("Lütfen rapor seç!");
                return;
            }

            string klasorYolu = @"C:\Users\sahse\OneDrive\Masaüstü\C# Proje\ogrenciSistemi\Raporlar";

            string dosyaAdi = "";

            if (secilen == "Öğrenci Listesi")
                dosyaAdi = "Öğrenci Listesi_Raporu.pdf";

            else if (secilen == "Öğretmen Listesi")
                dosyaAdi = "Öğretmen Listesi_Raporu.pdf";

            else if (secilen == "Ders Listesi")
                dosyaAdi = "Ders Listesi_Raporu.pdf";

            else
            {
                MessageBox.Show("Geçersiz seçim!");
                return;
            }

            string dosyaYolu = Path.Combine(klasorYolu, dosyaAdi);

            if (File.Exists(dosyaYolu))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = dosyaYolu,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show("PDF bulunamadı:\n" + dosyaYolu);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Excel.Application excel = new Excel.Application();
            excel.Visible = true;

            Excel.Workbook kitap = excel.Workbooks.Add();
            Excel.Worksheet sayfa = (Excel.Worksheet)kitap.Worksheets[1];

            // başlık verisi cekildi
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                sayfa.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;
            }
            // veriler cekildi
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    sayfa.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value;
                }
            }
        }
    }
    }