namespace ErensocksQC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Activated += Form1_Activated;
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            ToplamUretimiGuncelle();
            HataliUrunGuncelle();
            StokMiktariGuncelle();
        }
        private void pnlMenü_Paint(object sender, PaintEventArgs e)
        {

        }



        private void button2_Click(object sender, EventArgs e)
        {
            Frmüretim frm = new Frmüretim();
            frm.Show();
        }

        public void ToplamUretimiGuncelle()
        {
            lbltoplamüretim.Text = Frmüretim.ToplamUretim.ToString();
        }

        
        public void HataliUrunGuncelle()
        {
            lblhatalıürün.Text =
                Frmkalite.ToplamHataliAdetHesapla().ToString();
        }

        public void StokMiktariGuncelle()
        {
            lblstokmiktarı.Text =
                FormStok.ToplamStok.ToString();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            ToplamUretimiGuncelle();
            HataliUrunGuncelle();
            StokMiktariGuncelle();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormPersonelcs personelForm = new FormPersonelcs();
            personelForm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
           Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnkalitekontrol_Click(object sender, EventArgs e)
        {
            Frmkalite frm = new Frmkalite();
            frm.Show();
        }

        private void PNLICERIK_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormStok stokForm = new FormStok();
            stokForm.ShowDialog();

        }

        private void btnİstatistik_Click(object sender, EventArgs e)
        {
            Formİstatistik istatistikForm = new Formİstatistik();
            istatistikForm.ShowDialog();
        }
    }
}