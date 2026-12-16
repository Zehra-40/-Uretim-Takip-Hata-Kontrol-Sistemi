using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ErensocksQC
{
    public partial class Frmüretim : Form
    {
        public static int ToplamUretim = 0;
        public Frmüretim()
        {
            InitializeComponent();
        }

        private void txtpersoneladı_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnüretimikaydet_Click(object sender, EventArgs e)
        {

            string ürün = txtürünadı.Text.Trim();
            string adet = txtadet.Text.Trim();
            string personel = comboBox1.Text;
            if (ürün == "" || adet == "" || personel == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }
            if (!int.TryParse(adet, out int sayi) || sayi <= 0)
            {
                MessageBox.Show("Adet kısmına sayı giriniz.");
                return;
            }
            dgvUretim.Rows.Add(
                ürün,
                sayi,
                dtmüretimtarihi.Value.ToShortDateString(),
                personel
                );
            ToplamUretim += sayi;
            

            lbltoplamüretim.Text = "TOPLAM ÜRETİM: " +
                dgvUretim.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Sum(r => Convert.ToInt32(r.Cells[1].Value)).ToString();
            Form1 anaSayfa = Application.OpenForms["Form1"] as Form1;



            if (anaSayfa != null)
            {
                anaSayfa.ToplamUretimiGuncelle();
            }



            { 
                MessageBox.Show("üretim kaydı başarıyla kaydedildi.");
            }
        }

        private void Frmüretim_Load(object sender, EventArgs e)
        {

        }

        private void txtürünadı_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbltoplamüretim_Click(object sender, EventArgs e)
        {

        }
    }
}

            

