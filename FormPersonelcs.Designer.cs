namespace ErensocksQC
{
    partial class FormPersonelcs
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
            lblPersonelBaşlık = new Label();
            lblPersonelAdi = new Label();
            txtPersonelAdi = new TextBox();
            lblGörevi = new Label();
            txtGörevi = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            btnPersonelKaydet = new Button();
            dgvPersonel = new DataGridView();
            btnPersonelSil = new Button();
            btnPersonelDüzenle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).BeginInit();
            SuspendLayout();
            // 
            // lblPersonelBaşlık
            // 
            lblPersonelBaşlık.AutoSize = true;
            lblPersonelBaşlık.Location = new Point(390, 29);
            lblPersonelBaşlık.Margin = new Padding(4, 0, 4, 0);
            lblPersonelBaşlık.Name = "lblPersonelBaşlık";
            lblPersonelBaşlık.Size = new Size(146, 25);
            lblPersonelBaşlık.TabIndex = 0;
            lblPersonelBaşlık.Text = "PERSONEL TAKİP";
            // 
            // lblPersonelAdi
            // 
            lblPersonelAdi.AutoSize = true;
            lblPersonelAdi.Location = new Point(28, 85);
            lblPersonelAdi.Margin = new Padding(4, 0, 4, 0);
            lblPersonelAdi.Name = "lblPersonelAdi";
            lblPersonelAdi.Size = new Size(140, 25);
            lblPersonelAdi.TabIndex = 1;
            lblPersonelAdi.Text = "PERSONEL ADI :";
            // 
            // txtPersonelAdi
            // 
            txtPersonelAdi.Location = new Point(210, 90);
            txtPersonelAdi.Margin = new Padding(4, 4, 4, 4);
            txtPersonelAdi.Name = "txtPersonelAdi";
            txtPersonelAdi.Size = new Size(155, 31);
            txtPersonelAdi.TabIndex = 2;
            // 
            // lblGörevi
            // 
            lblGörevi.AutoSize = true;
            lblGörevi.Location = new Point(20, 156);
            lblGörevi.Margin = new Padding(4, 0, 4, 0);
            lblGörevi.Name = "lblGörevi";
            lblGörevi.Size = new Size(72, 25);
            lblGörevi.TabIndex = 3;
            lblGörevi.Text = "Görevi :";
            // 
            // txtGörevi
            // 
            txtGörevi.Location = new Point(210, 154);
            txtGörevi.Margin = new Padding(4, 4, 4, 4);
            txtGörevi.Name = "txtGörevi";
            txtGörevi.Size = new Size(155, 31);
            txtGörevi.TabIndex = 4;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(24, 229);
            lblTelefon.Margin = new Padding(4, 0, 4, 0);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(92, 25);
            lblTelefon.TabIndex = 5;
            lblTelefon.Text = "TELEFON :";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(212, 229);
            txtTelefon.Margin = new Padding(4, 4, 4, 4);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(155, 31);
            txtTelefon.TabIndex = 6;
            // 
            // btnPersonelKaydet
            // 
            btnPersonelKaydet.Location = new Point(25, 326);
            btnPersonelKaydet.Margin = new Padding(4, 4, 4, 4);
            btnPersonelKaydet.Name = "btnPersonelKaydet";
            btnPersonelKaydet.Size = new Size(254, 36);
            btnPersonelKaydet.TabIndex = 7;
            btnPersonelKaydet.Text = "PERSONEL KAYDET";
            btnPersonelKaydet.UseVisualStyleBackColor = true;
            btnPersonelKaydet.Click += btnPersonelKaydet_Click;
            // 
            // dgvPersonel
            // 
            dgvPersonel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonel.Location = new Point(520, 85);
            dgvPersonel.Margin = new Padding(4, 4, 4, 4);
            dgvPersonel.Name = "dgvPersonel";
            dgvPersonel.RowHeadersWidth = 51;
            dgvPersonel.Size = new Size(375, 235);
            dgvPersonel.TabIndex = 8;
            dgvPersonel.CellClick += dgvPersonel_CellClick;
            // 
            // btnPersonelSil
            // 
            btnPersonelSil.Location = new Point(19, 382);
            btnPersonelSil.Margin = new Padding(4, 4, 4, 4);
            btnPersonelSil.Name = "btnPersonelSil";
            btnPersonelSil.Size = new Size(260, 36);
            btnPersonelSil.TabIndex = 9;
            btnPersonelSil.Text = "PERSONEL SİL ";
            btnPersonelSil.UseVisualStyleBackColor = true;
            btnPersonelSil.Click += btnPersonelSil_Click;
            // 
            // btnPersonelDüzenle
            // 
            btnPersonelDüzenle.Location = new Point(324, 382);
            btnPersonelDüzenle.Margin = new Padding(4, 4, 4, 4);
            btnPersonelDüzenle.Name = "btnPersonelDüzenle";
            btnPersonelDüzenle.Size = new Size(249, 36);
            btnPersonelDüzenle.TabIndex = 10;
            btnPersonelDüzenle.Text = "PERSONEL DÜZENLE";
            btnPersonelDüzenle.UseVisualStyleBackColor = true;
            btnPersonelDüzenle.Click += btnPersonelDüzenle_Click;
            // 
            // FormPersonelcs
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(btnPersonelDüzenle);
            Controls.Add(btnPersonelSil);
            Controls.Add(dgvPersonel);
            Controls.Add(btnPersonelKaydet);
            Controls.Add(txtTelefon);
            Controls.Add(lblTelefon);
            Controls.Add(txtGörevi);
            Controls.Add(lblGörevi);
            Controls.Add(txtPersonelAdi);
            Controls.Add(lblPersonelAdi);
            Controls.Add(lblPersonelBaşlık);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FormPersonelcs";
            Text = "FormPersonelcs";
            Load += FormPersonelcs_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPersonelBaşlık;
        private Label lblPersonelAdi;
        private TextBox txtPersonelAdi;
        private Label lblGörevi;
        private TextBox txtGörevi;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Button btnPersonelKaydet;
        private DataGridView dgvPersonel;
        private Button btnPersonelSil;
        private Button btnPersonelDüzenle;
    }
}