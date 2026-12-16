namespace ErensocksQC
{
    partial class Frmkalite
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblToplamHatali = new Label();
            txtUrunadi = new TextBox();
            txtHataliAdet = new TextBox();
            txtHataNedeni = new TextBox();
            dtpHatatarihi = new DateTimePicker();
            btnHataliKaydet = new Button();
            dgvHataliUrunler = new DataGridView();
            btnkaydet = new Button();
            btnlistele = new Button();
            btnsil = new Button();
            btnExcelAktar = new Button();
            btnkameraaç = new Button();
            pickamera = new PictureBox();
            bTnfotoğrafçek = new Button();
            btnResimYukle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHataliUrunler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pickamera).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(214, 3);
            label1.Name = "label1";
            label1.Size = new Size(220, 20);
            label1.TabIndex = 0;
            label1.Text = "KALİTE KONTROL HATALI ÜRÜN";
            // 
            // lblToplamHatali
            // 
            lblToplamHatali.AutoSize = true;
            lblToplamHatali.Location = new Point(3, 157);
            lblToplamHatali.Name = "lblToplamHatali";
            lblToplamHatali.Size = new Size(154, 20);
            lblToplamHatali.TabIndex = 1;
            lblToplamHatali.Text = "Toplam Hatalı Adet :0";
            // 
            // txtUrunadi
            // 
            txtUrunadi.Location = new Point(601, 323);
            txtUrunadi.Name = "txtUrunadi";
            txtUrunadi.Size = new Size(125, 27);
            txtUrunadi.TabIndex = 2;
            // 
            // txtHataliAdet
            // 
            txtHataliAdet.Location = new Point(601, 411);
            txtHataliAdet.Name = "txtHataliAdet";
            txtHataliAdet.Size = new Size(125, 27);
            txtHataliAdet.TabIndex = 3;
            // 
            // txtHataNedeni
            // 
            txtHataNedeni.Location = new Point(601, 374);
            txtHataNedeni.Name = "txtHataNedeni";
            txtHataNedeni.Size = new Size(125, 27);
            txtHataNedeni.TabIndex = 4;
            // 
            // dtpHatatarihi
            // 
            dtpHatatarihi.Location = new Point(13, 22);
            dtpHatatarihi.Name = "dtpHatatarihi";
            dtpHatatarihi.Size = new Size(250, 27);
            dtpHatatarihi.TabIndex = 5;
            // 
            // btnHataliKaydet
            // 
            btnHataliKaydet.Location = new Point(12, 55);
            btnHataliKaydet.Name = "btnHataliKaydet";
            btnHataliKaydet.Size = new Size(251, 29);
            btnHataliKaydet.TabIndex = 6;
            btnHataliKaydet.Text = "btnHataliKaydet";
            btnHataliKaydet.UseVisualStyleBackColor = true;
            // 
            // dgvHataliUrunler
            // 
            dgvHataliUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHataliUrunler.Location = new Point(269, 26);
            dgvHataliUrunler.Name = "dgvHataliUrunler";
            dgvHataliUrunler.RowHeadersWidth = 51;
            dgvHataliUrunler.Size = new Size(519, 280);
            dgvHataliUrunler.TabIndex = 7;
            // 
            // btnkaydet
            // 
            btnkaydet.Location = new Point(16, 90);
            btnkaydet.Name = "btnkaydet";
            btnkaydet.Size = new Size(94, 29);
            btnkaydet.TabIndex = 8;
            btnkaydet.Text = "kaydet";
            btnkaydet.UseVisualStyleBackColor = true;
            btnHataliKaydet.Click += btnHatalıKaydet_Click;
            btnHataliKaydet.Text = "HATALI KAYDET";
            btnkaydet.Click += btnHatalıKaydet_Click;
            // 
            // btnlistele
            // 
            btnlistele.Location = new Point(12, 125);
            btnlistele.Name = "btnlistele";
            btnlistele.Size = new Size(94, 29);
            btnlistele.TabIndex = 9;
            btnlistele.Text = "Listele";
            btnlistele.UseVisualStyleBackColor = true;
            btnlistele.Click += btnlistele_Click;
            // 
            // btnsil
            // 
            btnsil.Location = new Point(16, 225);
            btnsil.Name = "btnsil";
            btnsil.Size = new Size(94, 29);
            btnsil.TabIndex = 10;
            btnsil.Text = "button sil";
            btnsil.UseVisualStyleBackColor = true;
            btnsil.Click += btnsil_Click;
            // 
            // btnExcelAktar
            // 
            btnExcelAktar.Location = new Point(-7, 190);
            btnExcelAktar.Name = "btnExcelAktar";
            btnExcelAktar.Size = new Size(185, 29);
            btnExcelAktar.TabIndex = 11;
            btnExcelAktar.Text = "Excel'e Aktar";
            btnExcelAktar.UseVisualStyleBackColor = true;
            btnExcelAktar.Click += btnExcelAktar_Click;
            // 
            // btnkameraaç
            // 
            btnkameraaç.Location = new Point(16, 277);
            btnkameraaç.Name = "btnkameraaç";
            btnkameraaç.Size = new Size(190, 29);
            btnkameraaç.TabIndex = 13;
            btnkameraaç.Text = "KAMERAYI AÇ";
            btnkameraaç.UseVisualStyleBackColor = true;
            btnkameraaç.Click += btnKameraAc_Click;
            // 
            // pickamera
            // 
            pickamera.Location = new Point(236, 351);
            pickamera.Name = "pickamera";
            pickamera.Size = new Size(125, 62);
            pickamera.SizeMode = PictureBoxSizeMode.Zoom;
            pickamera.TabIndex = 12;
            pickamera.TabStop = false;
            // 
            // bTnfotoğrafçek
            // 
            bTnfotoğrafçek.Location = new Point(16, 323);
            bTnfotoğrafçek.Name = "bTnfotoğrafçek";
            bTnfotoğrafçek.Size = new Size(190, 29);
            bTnfotoğrafçek.TabIndex = 14;
            bTnfotoğrafçek.Text = "FOTOĞRAF ÇEK";
            bTnfotoğrafçek.UseVisualStyleBackColor = true;
            bTnfotoğrafçek.Click += btnfotografçek_Click;
            // 
            // btnResimYukle
            // 
            btnResimYukle.Location = new Point(16, 384);
            btnResimYukle.Name = "btnResimYukle";
            btnResimYukle.Size = new Size(190, 29);
            btnResimYukle.TabIndex = 15;
            btnResimYukle.Text = "RESİM YÜKLE";
            btnResimYukle.UseVisualStyleBackColor = true;
            btnResimYukle.Click += btnResimYukle_Click;
            // 
            // Frmkalite
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnResimYukle);
            Controls.Add(bTnfotoğrafçek);
            Controls.Add(btnkameraaç);
            Controls.Add(pickamera);
            Controls.Add(btnExcelAktar);
            Controls.Add(btnsil);
            Controls.Add(btnlistele);
            Controls.Add(btnkaydet);
            Controls.Add(dgvHataliUrunler);
            Controls.Add(btnHataliKaydet);
            Controls.Add(dtpHatatarihi);
            Controls.Add(txtHataNedeni);
            Controls.Add(txtHataliAdet);
            Controls.Add(txtUrunadi);
            Controls.Add(lblToplamHatali);
            Controls.Add(label1);
            Name = "Frmkalite";
            Text = "Frmkalite";
            Load += Frmkalite_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHataliUrunler).EndInit();
            ((System.ComponentModel.ISupportInitialize)pickamera).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblToplamHatali;
        private TextBox txtUrunadi;
        private TextBox txtHataliAdet;
        private TextBox txtHataNedeni;
        private DateTimePicker dtpHatatarihi;
        private Button btnHataliKaydet;
        private DataGridView dgvHataliUrunler;
        private Button btnkaydet;
        private Button btnlistele;
        private Button btnsil;
        private Button btnExcelAktar;
        private PictureBox pickamera;
        private Button btnkameraaç;
        private Button bTnfotoğrafçek;
        private Button btnResimYukle;
    }
}