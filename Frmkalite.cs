using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Linq;
using System.Media;
using OpenCvSharp;
using System.Drawing;
using OpenCvSharp.Extensions;
namespace ErensocksQC
{
    public partial class Frmkalite : Form
    {
        private VideoCapture kamera;
        private Mat goruntu;
        private System.Windows.Forms.Timer kameraZamani;

        private DataTable tablo = new DataTable();
        private System.Windows.Forms.Timer uyariZamani;
        private Color normalRenk;
        private string dosyaYolu = "hatali_kayitlar.txt";
        private string fotografKlasoru = "HataFotograflari";
        public static int ToplamHataliAdetHesapla()
        {
            string dosyaYolu = "hatali_kayitlar.txt";

            if (!File.Exists(dosyaYolu))
                return 0;

            int toplam = 0;

            foreach (string satir in File.ReadAllLines(dosyaYolu))
            {
                string[] parcalar = satir.Split(';');

                if (parcalar.Length >= 2 &&
                    int.TryParse(parcalar[1], out int adet))
                {
                    toplam += adet;
                }
            }

            return toplam;
        }
        public Frmkalite()
        {
            InitializeComponent();
            HataliTabloHazirla();
            HataliKayitlariYukle();

            normalRenk = this.BackColor;

            uyariZamani = new System.Windows.Forms.Timer();
            uyariZamani.Interval = 1200;

            uyariZamani.Tick += (s, e) =>
            {
                this.BackColor = normalRenk;
                uyariZamani.Stop();
            };
        }



        private void Frmkalite_Load(object sender, EventArgs e)
        {

        }
        private void UyariGoster()
        {
            this.BackColor = Color.Red;

            System.Media.SystemSounds.Exclamation.Play();

            uyariZamani.Stop();
            uyariZamani.Start();
        }
        private void HataliTabloHazirla()
        { 
        
            dgvHataliUrunler.Columns.Add("Ürün Adı", "Ürün Adı");
            dgvHataliUrunler.Columns.Add("Adet", "Adet");
            dgvHataliUrunler.Columns.Add("Tarih", "Tarih");
            dgvHataliUrunler.Columns.Add("hata nedeni", "hata nedenini yaz");
            dgvHataliUrunler.Columns.Add("FotografYolu", "Fotoğraf Yolu");
            dgvHataliUrunler.AutoSizeColumnsMode =
    DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvHataliUrunler.ScrollBars = ScrollBars.Both;
            dgvHataliUrunler.AllowUserToResizeColumns = true;
        }
        private void HataliKayitlariYukle()
        {
            if (!File.Exists(dosyaYolu))
                return;

            foreach (string satir in File.ReadAllLines(dosyaYolu))
            {
                string[] parcalar = satir.Split(';');

                if (parcalar.Length == 5 &&
                     int.TryParse(parcalar[1], out int yuklenenAdet))
                {
                    dgvHataliUrunler.Rows.Add(
       parcalar[0],
       yuklenenAdet,
       parcalar[2],
       parcalar[3],
       parcalar[4]
   );

                }
            }

            lblToplamHatali.Text = "Toplam Hatalı Adet: " +
                dgvHataliUrunler.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Sum(r => Convert.ToInt32(r.Cells[1].Value)).ToString();
        }

        private void btnHatalıKaydet_Click(object sender, EventArgs e)
        {
            string ürün = txtUrunadi.Text.Trim();
            string adet = txtHataliAdet.Text.Trim();
            string hataNedeni = txtHataNedeni.Text.Trim();

            if (ürün == "" || adet == "" || hataNedeni == "")
            {
                UyariGoster();
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            if (!int.TryParse(adet, out int sayi) || sayi <= 0)
            {
                UyariGoster();
                MessageBox.Show("Adet kısmına geçerli bir sayı giriniz.");
                return;
            }
            string fotografYolu = "";

            if (pickamera.Image != null)
            {
                Directory.CreateDirectory(fotografKlasoru);

                fotografYolu = Path.Combine(
                    fotografKlasoru,
                    Guid.NewGuid().ToString() + ".jpg"
                );

                pickamera.Image.Save(fotografYolu);
            }
            dgvHataliUrunler.Rows.Add(
        ürün,
        sayi,
        dtpHatatarihi.Value.ToShortDateString(),
        hataNedeni,
        fotografYolu
    
            
            );

            File.AppendAllText(dosyaYolu,
       ürün + ";" + sayi + ";" +
       dtpHatatarihi.Value.ToShortDateString() + ";" +
       hataNedeni + ";" +
       fotografYolu + Environment.NewLine);
            lblToplamHatali.Text = "Toplam Hatalı Adet: " +
                dgvHataliUrunler.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Sum(r => Convert.ToInt32(r.Cells[1].Value)).ToString();
            MessageBox.Show("Hatalı ürün ve fotoğraf kaydedildi!");
        }


        private void txtUrunadi_TextChanged(object sender, EventArgs e)
        { }

        private void btnlistele_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hata kayıtları listelendi!");
        }


        private void btnsil_Click(object sender, EventArgs e)
        {
            if (dgvHataliUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kaydı seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili kaydı silmek istiyor musunuz?",
                "Kayıt Sil",
                MessageBoxButtons.YesNo);

            if (cevap == DialogResult.Yes)
            {
                dgvHataliUrunler.Rows.Remove(
                    dgvHataliUrunler.SelectedRows[0]);

                File.WriteAllLines(dosyaYolu,
           dgvHataliUrunler.Rows
           .Cast<DataGridViewRow>()
           .Where(r => !r.IsNewRow)
           .Select(r => string.Join(";",
               r.Cells[0].Value,
               r.Cells[1].Value,
               r.Cells[2].Value,
               r.Cells[3].Value,
               r.Cells[4].Value)));
                lblToplamHatali.Text = "Toplam Hatalı Adet: " +
                    dgvHataliUrunler.Rows.Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .Sum(r => Convert.ToInt32(r.Cells[1].Value)).ToString();
            }
        }
        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Ürün Adı;Adet;Tarih;Hata Nedeni");

            foreach (DataGridViewRow satir in dgvHataliUrunler.Rows)
            {
                if (!satir.IsNewRow)
                {
                    sb.AppendLine(
                        satir.Cells[0].Value + ";" +
                        satir.Cells[1].Value + ";" +
                        satir.Cells[2].Value + ";" +
                        satir.Cells[3].Value);
                }
            }

            File.WriteAllText("HataKayitlari.csv", sb.ToString(), Encoding.UTF8);

            MessageBox.Show("Excel dosyası oluşturuldu!");
        }


        private void btnKameraAc_Click(object sender, EventArgs e)
        {
            kamera = new VideoCapture(0);

            if (!kamera.IsOpened())
            {
                MessageBox.Show("Kamera açılamadı!");
                return;
            }

            goruntu = new Mat();

            kameraZamani = new System.Windows.Forms.Timer();
            kameraZamani.Interval = 30;

            kameraZamani.Tick += (s, ev) =>
            {
                kamera.Read(goruntu);

                if (!goruntu.Empty())
                {
                    pickamera.Image = BitmapConverter.ToBitmap(goruntu);
                }
            };

            kameraZamani.Start();
        }


        private void btnfotografçek_Click(object sender, EventArgs e)
        {
            if (pickamera.Image == null)
            {
                MessageBox.Show("Önce kamerayı açın!");
                return;
            }

            string yol = Application.StartupPath + "\\Fotograf.jpg";

            pickamera.Image.Save(yol);

            MessageBox.Show("Fotoğraf kaydedildi!");
        }


            private void btnResimYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosya = new OpenFileDialog();

            dosya.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dosya.ShowDialog() == DialogResult.OK)
            {
                using (Image secilenResim = Image.FromFile(dosya.FileName))
                {
                    pickamera.Image = new Bitmap(secilenResim);
                }
            }
        }

        private void btnResimYukle_Click_1(object sender, EventArgs e)
        {

        }
    }
}
    



