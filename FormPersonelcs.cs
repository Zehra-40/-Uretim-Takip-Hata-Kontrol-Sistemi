using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ErensocksQC
{
    public partial class FormPersonelcs : Form

    {
        public static int ToplamPersonel = 0;
        public FormPersonelcs()
        {
            InitializeComponent();
        }

        private void btnPersonelKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPersonelAdi.Text))
            {
                MessageBox.Show("Lütfen personel adını girin.");
                return;
            }

            if (dgvPersonel.Columns.Count == 0)
            {
                dgvPersonel.Columns.Add("PersonelAdi", "Personel Adı");
                dgvPersonel.Columns.Add("Gorevi", "Görevi");
                dgvPersonel.Columns.Add("Telefon", "Telefon");
            }

            dgvPersonel.Rows.Add(
                txtPersonelAdi.Text,
                txtGörevi.Text,
                txtTelefon.Text
                );
            ToplamPersonel++;


            MessageBox.Show("Personel başarıyla kaydedildi!");

            txtPersonelAdi.Clear();
            txtGörevi.Clear();
            txtTelefon.Clear();
        }

        private void btnPersonelSil_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.CurrentRow == null ||
    dgvPersonel.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen silinecek personeli seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili personeli silmek istiyor musunuz?",
                "Personel Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                ToplamPersonel--;
                dgvPersonel.Rows.Remove(dgvPersonel.CurrentRow);
                MessageBox.Show("Personel başarıyla silindi!");
            }
        }

        private void btnPersonelDüzenle_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.CurrentRow == null ||
    dgvPersonel.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen düzenlenecek personeli seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPersonelAdi.Text))
            {
                MessageBox.Show("Personel adı boş olamaz.");
                return;
            }

            dgvPersonel.CurrentRow.Cells[0].Value = txtPersonelAdi.Text;
            dgvPersonel.CurrentRow.Cells[1].Value = txtGörevi.Text;
            dgvPersonel.CurrentRow.Cells[2].Value = txtTelefon.Text;

            MessageBox.Show("Personel bilgileri güncellendi!");
        }

        private void dgvPersonel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvPersonel.Rows[e.RowIndex];

            if (satir.IsNewRow) return;

            txtPersonelAdi.Text = Convert.ToString(satir.Cells[0].Value);
            txtGörevi.Text = Convert.ToString(satir.Cells[1].Value);
            txtTelefon.Text = Convert.ToString(satir.Cells[2].Value);
        }

        private void FormPersonelcs_Load(object sender, EventArgs e)
        {

        }
    }
}
