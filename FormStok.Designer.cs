namespace ErensocksQC
{
    partial class FormStok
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
            lblStokBaşlik = new Label();
            lblUrunAdi = new Label();
            TxtUrunAdi = new TextBox();
            lblStokadedi = new Label();
            txtStokAdedi = new TextBox();
            lblStokGirişi = new Label();
            txtStokGirişi = new TextBox();
            lblStokÇıkışı = new Label();
            txtStokÇıkışı = new TextBox();
            btnStokEkle = new Button();
            btnStokÇıkar = new Button();
            dgvStok = new DataGridView();
            lstKritikStok = new ListBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStok).BeginInit();
            SuspendLayout();
            // 
            // lblStokBaşlik
            // 
            lblStokBaşlik.AutoSize = true;
            lblStokBaşlik.Location = new Point(12, 9);
            lblStokBaşlik.Name = "lblStokBaşlik";
            lblStokBaşlik.Size = new Size(76, 20);
            lblStokBaşlik.TabIndex = 0;
            lblStokBaşlik.Text = "Stok Takip";
            // 
            // lblUrunAdi
            // 
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Location = new Point(12, 52);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Size = new Size(74, 20);
            lblUrunAdi.TabIndex = 1;
            lblUrunAdi.Text = "Ürün Adı :";
            // 
            // TxtUrunAdi
            // 
            TxtUrunAdi.Location = new Point(110, 52);
            TxtUrunAdi.Name = "TxtUrunAdi";
            TxtUrunAdi.Size = new Size(125, 27);
            TxtUrunAdi.TabIndex = 2;
            // 
            // lblStokadedi
            // 
            lblStokadedi.AutoSize = true;
            lblStokadedi.Location = new Point(3, 103);
            lblStokadedi.Name = "lblStokadedi";
            lblStokadedi.Size = new Size(85, 20);
            lblStokadedi.TabIndex = 3;
            lblStokadedi.Text = "Stok Adedi:";
            // 
            // txtStokAdedi
            // 
            txtStokAdedi.Location = new Point(110, 103);
            txtStokAdedi.Name = "txtStokAdedi";
            txtStokAdedi.Size = new Size(125, 27);
            txtStokAdedi.TabIndex = 4;
            // 
            // lblStokGirişi
            // 
            lblStokGirişi.AutoSize = true;
            lblStokGirişi.Location = new Point(3, 150);
            lblStokGirişi.Name = "lblStokGirişi";
            lblStokGirişi.Size = new Size(82, 20);
            lblStokGirişi.TabIndex = 5;
            lblStokGirişi.Text = "Stok Girişi :";
            // 
            // txtStokGirişi
            // 
            txtStokGirişi.Location = new Point(116, 150);
            txtStokGirişi.Name = "txtStokGirişi";
            txtStokGirişi.Size = new Size(125, 27);
            txtStokGirişi.TabIndex = 6;
            // 
            // lblStokÇıkışı
            // 
            lblStokÇıkışı.AutoSize = true;
            lblStokÇıkışı.Location = new Point(9, 199);
            lblStokÇıkışı.Name = "lblStokÇıkışı";
            lblStokÇıkışı.Size = new Size(83, 20);
            lblStokÇıkışı.TabIndex = 7;
            lblStokÇıkışı.Text = "Stok Çıkışı :";
            // 
            // txtStokÇıkışı
            // 
            txtStokÇıkışı.Location = new Point(111, 202);
            txtStokÇıkışı.Name = "txtStokÇıkışı";
            txtStokÇıkışı.Size = new Size(125, 27);
            txtStokÇıkışı.TabIndex = 8;
            // 
            // btnStokEkle
            // 
            btnStokEkle.Location = new Point(9, 261);
            btnStokEkle.Name = "btnStokEkle";
            btnStokEkle.Size = new Size(94, 29);
            btnStokEkle.TabIndex = 9;
            btnStokEkle.Text = "STOK EKLE";
            btnStokEkle.UseVisualStyleBackColor = true;
            btnStokEkle.Click += btnStokEkle_Click;
            // 
            // btnStokÇıkar
            // 
            btnStokÇıkar.Location = new Point(3, 319);
            btnStokÇıkar.Name = "btnStokÇıkar";
            btnStokÇıkar.Size = new Size(152, 29);
            btnStokÇıkar.TabIndex = 10;
            btnStokÇıkar.Text = "STOK ÇIKAR";
            btnStokÇıkar.UseVisualStyleBackColor = true;
            btnStokÇıkar.Click += btnStokÇıkar_Click;
            // 
            // dgvStok
            // 
            dgvStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStok.Location = new Point(353, 9);
            dgvStok.Name = "dgvStok";
            dgvStok.RowHeadersWidth = 51;
            dgvStok.Size = new Size(435, 244);
            dgvStok.TabIndex = 11;
            // 
            // lstKritikStok
            // 
            lstKritikStok.FormattingEnabled = true;
            lstKritikStok.Location = new Point(353, 301);
            lstKritikStok.Name = "lstKritikStok";
            lstKritikStok.Size = new Size(435, 144);
            lstKritikStok.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(460, 270);
            label1.Name = "label1";
            label1.Size = new Size(163, 20);
            label1.TabIndex = 13;
            label1.Text = "KRİTİK STOK ÜRÜNLERİ";
            // 
            // FormStok
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(lstKritikStok);
            Controls.Add(dgvStok);
            Controls.Add(btnStokÇıkar);
            Controls.Add(btnStokEkle);
            Controls.Add(txtStokÇıkışı);
            Controls.Add(lblStokÇıkışı);
            Controls.Add(txtStokGirişi);
            Controls.Add(lblStokGirişi);
            Controls.Add(txtStokAdedi);
            Controls.Add(lblStokadedi);
            Controls.Add(TxtUrunAdi);
            Controls.Add(lblUrunAdi);
            Controls.Add(lblStokBaşlik);
            Name = "FormStok";
            Text = "FormStok";
            Load += FormStok_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStok).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStokBaşlik;
        private Label lblUrunAdi;
        private TextBox TxtUrunAdi;
        private Label lblStokadedi;
        private TextBox txtStokAdedi;
        private Label lblStokGirişi;
        private TextBox txtStokGirişi;
        private Label lblStokÇıkışı;
        private TextBox txtStokÇıkışı;
        private Button btnStokEkle;
        private Button btnStokÇıkar;
        private DataGridView dgvStok;
        private ListBox lstKritikStok;
        private Label label1;
    }
}