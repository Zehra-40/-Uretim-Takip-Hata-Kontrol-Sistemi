using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Media;
using System.Windows.Forms;


namespace ErensocksQC
{
    public partial class FormStok : Form
    {
        private System.Windows.Forms.Timer uyariZamani;
        
        private Color normalRenk;
    
      public static int ToplamStok { get; set; } = 0;

        
        public FormStok()
        {
            InitializeComponent();

            normalRenk = this.BackColor;

            uyariZamani = new System.Windows.Forms.Timer();
            uyariZamani.Interval = 1200;
            

            uyariZamani.Tick += (s, e) =>
            {
                this.BackColor = normalRenk;
                uyariZamani.Stop();
            };
        }

        private void FormStok_Load(object sender, EventArgs e)
        {

        }

        private void btnStokEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtUrunAdi.Text))
            {
                MessageBox.Show("Lütfen ürün adını girin.");
                return;
            }

            if (!int.TryParse(txtStokAdedi.Text, out int stok) || stok < 0)
            {
                MessageBox.Show("Geçerli bir stok adedi girin.");
                return;
            }

            if (dgvStok.Columns.Count == 0)
            {
                dgvStok.Columns.Add("UrunAdi", "Ürün Adı");
                dgvStok.Columns.Add("StokAdedi", "Stok Adedi");
            }

            dgvStok.Rows.Add(TxtUrunAdi.Text, stok);
            lstKritikStok.Items.Clear();

            foreach (DataGridViewRow urun in dgvStok.Rows)
            {
                if (urun.IsNewRow) continue;

                int miktar = Convert.ToInt32(urun.Cells[1].Value);

                if (miktar <= 1800)
                {
                    lstKritikStok.Items.Add(
                        urun.Cells[0].Value + " - " + miktar
                    );
                }
            }
            if (stok <= 1800)
            {
                this.BackColor = Color.DarkRed;
                
                this.Refresh();
                
                uyariZamani.Stop();
                uyariZamani.Start();

                MessageBox.Show("KRİTİK STOK UYARISI! Stok miktarı: " + stok);
            }
        }



        private void btnStokÇıkar_Click(object sender, EventArgs e)
        {
            string urunAdi = TxtUrunAdi.Text.Trim();

            if (string.IsNullOrWhiteSpace(urunAdi))
            {
                MessageBox.Show("Lütfen ürün adını girin.");
                return;
            }

            if (!int.TryParse(txtStokÇıkışı.Text, out int cikis) || cikis <= 0)
            {
                MessageBox.Show("Geçerli bir stok çıkış miktarı girin.");
                return;
            }

            foreach (DataGridViewRow satir in dgvStok.Rows)
            {
                if (satir.IsNewRow) continue;

                if (Convert.ToString(satir.Cells[0].Value)
                    .Equals(urunAdi, StringComparison.OrdinalIgnoreCase))
                {
                    int mevcutStok = Convert.ToInt32(satir.Cells[1].Value);

                    if (cikis > mevcutStok)
                    {
                        MessageBox.Show("Yeterli stok yok!");
                        return;
                    }

                    int kalanStok = mevcutStok - cikis;
                    ToplamStok -= cikis;
                    satir.Cells[1].Value = kalanStok;
                    lstKritikStok.Items.Clear();

                    foreach (DataGridViewRow urun in dgvStok.Rows)
                    {
                        if (urun.IsNewRow) continue;

                        int stok = Convert.ToInt32(urun.Cells[1].Value);

                        if (stok <= 1800)
                        {
                            lstKritikStok.Items.Add(
                                urun.Cells[0].Value + " - Kritik Stok: " + stok
                            );
                        }
                    }

                    if (kalanStok <= 1800)
                    {
                        this.BackColor = Color.Red;
                        this.Refresh();

                        System.Media.SystemSounds.Exclamation.Play();

                        uyariZamani.Stop();
                        uyariZamani.Start();
                    }
                    else
                    {
                        MessageBox.Show("Stok çıkışı başarılı. Kalan stok: " + kalanStok);
                    }

                    return;
                }
            }

            MessageBox.Show("Ürün stok listesinde bulunamadı.");
        }
    }
    }
