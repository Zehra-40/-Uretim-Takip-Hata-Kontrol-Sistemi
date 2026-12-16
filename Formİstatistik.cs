using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ErensocksQC
{
    public partial class Formİstatistik : Form
    {
        public Formİstatistik()
        {
            InitializeComponent();
        }

        private void btnİstatistikGüncelle_Click(object sender, EventArgs e)
        {
            lblToplamStokDeger.Text =
                FormStok.ToplamStok.ToString();

            lblToplamPersonelDeger.Text =
                FormPersonelcs.ToplamPersonel.ToString();

            lblToplamHatalıDeger.Text =
                Frmkalite.ToplamHataliAdetHesapla().ToString();
        }
    }
}
    