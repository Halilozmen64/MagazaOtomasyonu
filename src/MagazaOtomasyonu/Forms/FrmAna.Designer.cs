namespace MagazaOtomasyonu.Forms
{
    partial class FrmAna
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            lblBaslik = new Label();
            btnKategoriler = new Button();
            btnUrunler = new Button();
            btnMusteriler = new Button();
            btnSatislar = new Button();
            btnRaporlar = new Button();
            btnCikis = new Button();
            lblDurum = new Label();
            pnlUst.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(37, 99, 235);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(640, 100);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(178, 27);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(289, 37);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Mağaza Otomasyonu";
            // 
            // btnKategoriler
            // 
            btnKategoriler.BackColor = Color.White;
            btnKategoriler.Cursor = Cursors.Hand;
            btnKategoriler.FlatStyle = FlatStyle.Flat;
            btnKategoriler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKategoriler.Location = new Point(30, 125);
            btnKategoriler.Name = "btnKategoriler";
            btnKategoriler.Size = new Size(280, 60);
            btnKategoriler.TabIndex = 1;
            btnKategoriler.Text = "Kategoriler";
            btnKategoriler.UseVisualStyleBackColor = false;
            btnKategoriler.Click += btnKategoriler_Click;
            // 
            // btnUrunler
            // 
            btnUrunler.BackColor = Color.White;
            btnUrunler.Cursor = Cursors.Hand;
            btnUrunler.FlatStyle = FlatStyle.Flat;
            btnUrunler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUrunler.Location = new Point(330, 125);
            btnUrunler.Name = "btnUrunler";
            btnUrunler.Size = new Size(280, 60);
            btnUrunler.TabIndex = 2;
            btnUrunler.Text = "Ürünler";
            btnUrunler.UseVisualStyleBackColor = false;
            btnUrunler.Click += btnUrunler_Click;
            // 
            // btnMusteriler
            // 
            btnMusteriler.BackColor = Color.White;
            btnMusteriler.Cursor = Cursors.Hand;
            btnMusteriler.FlatStyle = FlatStyle.Flat;
            btnMusteriler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMusteriler.Location = new Point(30, 200);
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.Size = new Size(280, 60);
            btnMusteriler.TabIndex = 3;
            btnMusteriler.Text = "Müşteriler";
            btnMusteriler.UseVisualStyleBackColor = false;
            btnMusteriler.Click += btnMusteriler_Click;
            // 
            // btnSatislar
            // 
            btnSatislar.BackColor = Color.White;
            btnSatislar.Cursor = Cursors.Hand;
            btnSatislar.FlatStyle = FlatStyle.Flat;
            btnSatislar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSatislar.Location = new Point(330, 200);
            btnSatislar.Name = "btnSatislar";
            btnSatislar.Size = new Size(280, 60);
            btnSatislar.TabIndex = 4;
            btnSatislar.Text = "Satışlar";
            btnSatislar.UseVisualStyleBackColor = false;
            btnSatislar.Click += btnSatislar_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.BackColor = Color.White;
            btnRaporlar.Cursor = Cursors.Hand;
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRaporlar.Location = new Point(30, 275);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(280, 60);
            btnRaporlar.TabIndex = 5;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.UseVisualStyleBackColor = false;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(254, 226, 226);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCikis.Location = new Point(330, 275);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(280, 60);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // lblDurum
            // 
            lblDurum.Dock = DockStyle.Bottom;
            lblDurum.Font = new Font("Segoe UI", 9F);
            lblDurum.Location = new Point(0, 360);
            lblDurum.Name = "lblDurum";
            lblDurum.Padding = new Padding(10, 0, 0, 0);
            lblDurum.Size = new Size(640, 30);
            lblDurum.TabIndex = 7;
            lblDurum.Text = "Bağlantı kontrol ediliyor...";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmAna
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(640, 390);
            Controls.Add(lblDurum);
            Controls.Add(btnCikis);
            Controls.Add(btnRaporlar);
            Controls.Add(btnSatislar);
            Controls.Add(btnMusteriler);
            Controls.Add(btnUrunler);
            Controls.Add(btnKategoriler);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mağaza Otomasyonu";
            Load += FrmAna_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Button btnKategoriler;
        private Button btnUrunler;
        private Button btnMusteriler;
        private Button btnSatislar;
        private Button btnRaporlar;
        private Button btnCikis;
        private Label lblDurum;
    }
}
