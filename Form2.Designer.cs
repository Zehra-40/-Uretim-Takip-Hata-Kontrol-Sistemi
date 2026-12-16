namespace ErensocksQC
{
    partial class Frmüretim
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
            label2 = new Label();
            txtürünadı = new TextBox();
            label3 = new Label();
            txtadet = new TextBox();
            üretimtarihi = new Label();
            dtmüretimtarihi = new DateTimePicker();
            txtpersoneladı = new Label();
            btnüretimikaydet = new Button();
            comboBox1 = new ComboBox();
            dgvUretim = new DataGridView();
            Urunadı = new DataGridViewTextBoxColumn();
            Uretilenadet = new DataGridViewTextBoxColumn();
            Uretimtarihi = new DataGridViewTextBoxColumn();
            personeladi = new DataGridViewTextBoxColumn();
            lbltoplamüretim = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUretim).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Green;
            label1.Location = new Point(36, 38);
            label1.Name = "label1";
            label1.Size = new Size(368, 41);
            label1.TabIndex = 0;
            label1.Text = "ÜRETİM KAYIT BİLGİLERİ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(21, 108);
            label2.Name = "label2";
            label2.Size = new Size(121, 28);
            label2.TabIndex = 1;
            label2.Text = "ÜRÜN ADI :";
            // 
            // txtürünadı
            // 
            txtürünadı.Location = new Point(217, 112);
            txtürünadı.Name = "txtürünadı";
            txtürünadı.Size = new Size(125, 27);
            txtürünadı.TabIndex = 2;
            txtürünadı.TextChanged += txtürünadı_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(21, 173);
            label3.Name = "label3";
            label3.Size = new Size(174, 28);
            label3.TabIndex = 3;
            label3.Text = "ÜRETİLEN ADET :";
            // 
            // txtadet
            // 
            txtadet.Location = new Point(201, 177);
            txtadet.Name = "txtadet";
            txtadet.Size = new Size(125, 27);
            txtadet.TabIndex = 4;
            // 
            // üretimtarihi
            // 
            üretimtarihi.AutoSize = true;
            üretimtarihi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            üretimtarihi.Location = new Point(28, 239);
            üretimtarihi.Name = "üretimtarihi";
            üretimtarihi.Size = new Size(169, 28);
            üretimtarihi.TabIndex = 5;
            üretimtarihi.Text = "ÜRETİM TARİHİ :";
            // 
            // dtmüretimtarihi
            // 
            dtmüretimtarihi.Location = new Point(215, 242);
            dtmüretimtarihi.Name = "dtmüretimtarihi";
            dtmüretimtarihi.Size = new Size(250, 27);
            dtmüretimtarihi.TabIndex = 6;
            // 
            // txtpersoneladı
            // 
            txtpersoneladı.AutoSize = true;
            txtpersoneladı.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtpersoneladı.Location = new Point(39, 303);
            txtpersoneladı.Name = "txtpersoneladı";
            txtpersoneladı.Size = new Size(163, 28);
            txtpersoneladı.TabIndex = 7;
            txtpersoneladı.Text = "PERSONEL ADI :";
            txtpersoneladı.Click += txtpersoneladı_Click;
            // 
            // btnüretimikaydet
            // 
            btnüretimikaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnüretimikaydet.ForeColor = Color.Green;
            btnüretimikaydet.Location = new Point(28, 348);
            btnüretimikaydet.Name = "btnüretimikaydet";
            btnüretimikaydet.Size = new Size(258, 35);
            btnüretimikaydet.TabIndex = 8;
            btnüretimikaydet.Text = "ÜRETİMİ KAYDET";
            btnüretimikaydet.UseVisualStyleBackColor = true;
            btnüretimikaydet.Click += btnüretimikaydet_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "* UĞUR", "* UMUT", "* BUSE", "* SUDE", "* ARAS" });
            comboBox1.Location = new Point(217, 303);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 9;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dgvUretim
            // 
            dgvUretim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUretim.Columns.AddRange(new DataGridViewColumn[] { Urunadı, Uretilenadet, Uretimtarihi, personeladi });
            dgvUretim.Location = new Point(48, 412);
            dgvUretim.Name = "dgvUretim";
            dgvUretim.RowHeadersWidth = 51;
            dgvUretim.Size = new Size(554, 188);
            dgvUretim.TabIndex = 10;
            // 
            // Urunadı
            // 
            Urunadı.HeaderText = "ürün adı";
            Urunadı.MinimumWidth = 6;
            Urunadı.Name = "Urunadı";
            Urunadı.Width = 125;
            // 
            // Uretilenadet
            // 
            Uretilenadet.HeaderText = "üretilen adet";
            Uretilenadet.MinimumWidth = 6;
            Uretilenadet.Name = "Uretilenadet";
            Uretilenadet.Width = 125;
            // 
            // Uretimtarihi
            // 
            Uretimtarihi.HeaderText = "üretim tarihi";
            Uretimtarihi.MinimumWidth = 6;
            Uretimtarihi.Name = "Uretimtarihi";
            Uretimtarihi.Width = 125;
            // 
            // personeladi
            // 
            personeladi.HeaderText = "personel adı";
            personeladi.MinimumWidth = 6;
            personeladi.Name = "personeladi";
            personeladi.Width = 125;
            // 
            // lbltoplamüretim
            // 
            lbltoplamüretim.AutoSize = true;
            lbltoplamüretim.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbltoplamüretim.Location = new Point(523, 88);
            lbltoplamüretim.Name = "lbltoplamüretim";
            lbltoplamüretim.Size = new Size(197, 28);
            lbltoplamüretim.TabIndex = 11;
            lbltoplamüretim.Text = "TOPLAM ÜRETİM :0";
            lbltoplamüretim.Click += lbltoplamüretim_Click;
            // 
            // Frmüretim
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(800, 612);
            Controls.Add(lbltoplamüretim);
            Controls.Add(dgvUretim);
            Controls.Add(comboBox1);
            Controls.Add(btnüretimikaydet);
            Controls.Add(txtpersoneladı);
            Controls.Add(dtmüretimtarihi);
            Controls.Add(üretimtarihi);
            Controls.Add(txtadet);
            Controls.Add(label3);
            Controls.Add(txtürünadı);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frmüretim";
            Text = "EREN SOCKS - ÜRETİM TAKİP";
            Load += Frmüretim_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUretim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtürünadı;
        private Label label3;
        private TextBox txtadet;
        private Label üretimtarihi;
        private DateTimePicker dtmüretimtarihi;
        private Label txtpersoneladı;
        private Button btnüretimikaydet;
        private ComboBox comboBox1;
        private DataGridView dgvUretim;
        private DataGridViewTextBoxColumn Urunadı;
        private DataGridViewTextBoxColumn Uretilenadet;
        private DataGridViewTextBoxColumn Uretimtarihi;
        private DataGridViewTextBoxColumn personeladi;
        private Label lbltoplamüretim;
    }
}