namespace ErensocksQC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenü = new Panel();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            Btnüretimtakip = new Button();
            button1 = new Button();
            label1 = new Label();
            PNLICERIK = new Panel();
            pictureBox1 = new PictureBox();
            lblstokmiktarı = new Label();
            lblhatalıürün = new Label();
            lbltoplamüretim = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            LBLBAŞLIK = new Label();
            btnİstatistik = new Button();
            pnlMenü.SuspendLayout();
            PNLICERIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlMenü
            // 
            pnlMenü.BackColor = Color.FromArgb(47, 93, 80);
            pnlMenü.Controls.Add(btnİstatistik);
            pnlMenü.Controls.Add(button7);
            pnlMenü.Controls.Add(button6);
            pnlMenü.Controls.Add(button5);
            pnlMenü.Controls.Add(button4);
            pnlMenü.Controls.Add(button3);
            pnlMenü.Controls.Add(Btnüretimtakip);
            pnlMenü.Controls.Add(button1);
            pnlMenü.Controls.Add(label1);
            pnlMenü.Dock = DockStyle.Left;
            pnlMenü.Location = new Point(0, 0);
            pnlMenü.Name = "pnlMenü";
            pnlMenü.Size = new Size(250, 863);
            pnlMenü.TabIndex = 0;
            pnlMenü.Paint += pnlMenü_Paint;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(192, 0, 0);
            button7.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button7.ForeColor = Color.Ivory;
            button7.Location = new Point(16, 355);
            button7.Name = "button7";
            button7.Size = new Size(206, 37);
            button7.TabIndex = 7;
            button7.Text = "ÇIKIŞ";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button6.ForeColor = Color.Green;
            button6.Location = new Point(16, 303);
            button6.Name = "button6";
            button6.Size = new Size(206, 29);
            button6.TabIndex = 6;
            button6.Text = "RAPORLAR";
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button5.ForeColor = Color.Green;
            button5.Location = new Point(16, 251);
            button5.Name = "button5";
            button5.Size = new Size(207, 29);
            button5.TabIndex = 5;
            button5.Text = "PERSONEL TAKİP";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button4.ForeColor = Color.Green;
            button4.Location = new Point(16, 198);
            button4.Name = "button4";
            button4.Size = new Size(213, 29);
            button4.TabIndex = 4;
            button4.Text = "STOK TAKİP";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.ForeColor = Color.Green;
            button3.Location = new Point(16, 147);
            button3.Name = "button3";
            button3.Size = new Size(213, 29);
            button3.TabIndex = 3;
            button3.Text = "KALİTE KONTROL";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnkalitekontrol_Click;
            // 
            // Btnüretimtakip
            // 
            Btnüretimtakip.BackColor = Color.White;
            Btnüretimtakip.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            Btnüretimtakip.ForeColor = Color.Green;
            Btnüretimtakip.Location = new Point(16, 98);
            Btnüretimtakip.Name = "Btnüretimtakip";
            Btnüretimtakip.Size = new Size(207, 29);
            Btnüretimtakip.TabIndex = 2;
            Btnüretimtakip.Text = "ÜRETİM TAKİP";
            Btnüretimtakip.UseVisualStyleBackColor = false;
            Btnüretimtakip.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.Green;
            button1.Location = new Point(16, 49);
            button1.Name = "button1";
            button1.Size = new Size(207, 29);
            button1.TabIndex = 1;
            button1.Text = "ANA SAYFA";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(38, 9);
            label1.Name = "label1";
            label1.Size = new Size(149, 31);
            label1.TabIndex = 0;
            label1.Text = "EREN SOCKS";
            // 
            // PNLICERIK
            // 
            PNLICERIK.Controls.Add(pictureBox1);
            PNLICERIK.Controls.Add(lblstokmiktarı);
            PNLICERIK.Controls.Add(lblhatalıürün);
            PNLICERIK.Controls.Add(lbltoplamüretim);
            PNLICERIK.Controls.Add(label5);
            PNLICERIK.Controls.Add(label4);
            PNLICERIK.Controls.Add(label3);
            PNLICERIK.Controls.Add(label2);
            PNLICERIK.Controls.Add(LBLBAŞLIK);
            PNLICERIK.Location = new Point(256, 9);
            PNLICERIK.Name = "PNLICERIK";
            PNLICERIK.Size = new Size(1112, 827);
            PNLICERIK.TabIndex = 1;
            PNLICERIK.Paint += PNLICERIK_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = Properties.Resources.Eren_Socks_Kalite_Kontrol_Dashboard;
            pictureBox1.Location = new Point(3, 215);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1090, 627);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // lblstokmiktarı
            // 
            lblstokmiktarı.AutoSize = true;
            lblstokmiktarı.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblstokmiktarı.Location = new Point(543, 172);
            lblstokmiktarı.Name = "lblstokmiktarı";
            lblstokmiktarı.Size = new Size(40, 46);
            lblstokmiktarı.TabIndex = 7;
            lblstokmiktarı.Text = "0";
            // 
            // lblhatalıürün
            // 
            lblhatalıürün.AutoSize = true;
            lblhatalıürün.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblhatalıürün.Location = new Point(334, 166);
            lblhatalıürün.Name = "lblhatalıürün";
            lblhatalıürün.Size = new Size(40, 46);
            lblhatalıürün.TabIndex = 6;
            lblhatalıürün.Text = "0";
            // 
            // lbltoplamüretim
            // 
            lbltoplamüretim.AccessibleRole = AccessibleRole.MenuBar;
            lbltoplamüretim.AutoSize = true;
            lbltoplamüretim.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbltoplamüretim.Location = new Point(112, 166);
            lbltoplamüretim.Name = "lbltoplamüretim";
            lbltoplamüretim.Size = new Size(40, 46);
            lbltoplamüretim.TabIndex = 5;
            lbltoplamüretim.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.ForeColor = Color.Green;
            label5.Location = new Point(488, 135);
            label5.Name = "label5";
            label5.Size = new Size(170, 31);
            label5.TabIndex = 4;
            label5.Text = "STOK MİKTARI";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.Green;
            label4.Location = new Point(278, 135);
            label4.Name = "label4";
            label4.Size = new Size(171, 31);
            label4.TabIndex = 3;
            label4.Text = "HATALI ÜRÜN ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(49, 135);
            label3.Name = "label3";
            label3.Size = new Size(200, 31);
            label3.TabIndex = 2;
            label3.Text = "TOPLAM ÜRETİM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.Green;
            label2.Location = new Point(49, 86);
            label2.Name = "label2";
            label2.Size = new Size(534, 31);
            label2.TabIndex = 1;
            label2.Text = "EREN SOCKS YÖNETİM PANELİNE HOŞ GELDİNİZ";
            // 
            // LBLBAŞLIK
            // 
            LBLBAŞLIK.AutoSize = true;
            LBLBAŞLIK.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            LBLBAŞLIK.ForeColor = Color.Green;
            LBLBAŞLIK.Location = new Point(49, 28);
            LBLBAŞLIK.Name = "LBLBAŞLIK";
            LBLBAŞLIK.Size = new Size(825, 38);
            LBLBAŞLIK.TabIndex = 0;
            LBLBAŞLIK.Text = "EREN SOCKS KALİTE KONTROL VE ÜRETİM YÖNETİM SİSTEMİ";
            // 
            // btnİstatistik
            // 
            btnİstatistik.BackColor = Color.White;
            btnİstatistik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnİstatistik.ForeColor = Color.Green;
            btnİstatistik.Location = new Point(10, 412);
            btnİstatistik.Name = "btnİstatistik";
            btnİstatistik.Size = new Size(219, 35);
            btnİstatistik.TabIndex = 8;
            btnİstatistik.Text = "İSTATİSTİK";
            btnİstatistik.UseVisualStyleBackColor = false;
            btnİstatistik.Click += btnİstatistik_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 244, 234);
            ClientSize = new Size(1372, 863);
            Controls.Add(PNLICERIK);
            Controls.Add(pnlMenü);
            Name = "Form1";
            Text = "EREN SOCKS  / KALİTE KONTROL SİSTEMİ";
            Load += Form1_Load;
            pnlMenü.ResumeLayout(false);
            pnlMenü.PerformLayout();
            PNLICERIK.ResumeLayout(false);
            PNLICERIK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenü;
        private Label label1;
        private Button Btnüretimtakip;
        private Button button1;
        private Button button4;
        private Button button3;
        private Button button7;
        private Button button6;
        private Button button5;
        private Panel PNLICERIK;
        private Label LBLBAŞLIK;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label lblstokmiktarı;
        private Label lblhatalıürün;
        private Label lbltoplamüretim;
        private PictureBox pictureBox1;
        private Button btnİstatistik;
    }
}
