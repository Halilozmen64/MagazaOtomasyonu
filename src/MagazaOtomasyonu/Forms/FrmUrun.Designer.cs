namespace MagazaOtomasyonu.Forms
{
    partial class FrmUrun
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
            lblBaslik = new Label();
            pnlSag = new Panel();
            dgvUrunler = new DataGridView();
            lblAra = new Label();
            txtAra = new TextBox();
            lblAyrac = new Label();
            lblUrunAdi = new Label();
            txtUrunAdi = new TextBox();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            lblFiyat = new Label();
            nudFiyat = new NumericUpDown();
            lblStok = new Label();
            nudStok = new NumericUpDown();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).BeginInit();
            pnlSag.SuspendLayout();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.BackColor = Color.FromArgb(37, 99, 235);
            lblBaslik.Dock = DockStyle.Top;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(0, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Padding = new Padding(12, 0, 0, 0);
            lblBaslik.Size = new Size(1000, 48);
            lblBaslik.Text = "Ürün İşlemleri";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlSag
            //
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(nudStok);
            pnlSag.Controls.Add(lblStok);
            pnlSag.Controls.Add(nudFiyat);
            pnlSag.Controls.Add(lblFiyat);
            pnlSag.Controls.Add(cmbKategori);
            pnlSag.Controls.Add(lblKategori);
            pnlSag.Controls.Add(txtUrunAdi);
            pnlSag.Controls.Add(lblUrunAdi);
            pnlSag.Controls.Add(lblAyrac);
            pnlSag.Controls.Add(txtAra);
            pnlSag.Controls.Add(lblAra);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(700, 48);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(300, 447);
            //
            // dgvUrunler
            //
            dgvUrunler.Dock = DockStyle.Fill;
            dgvUrunler.Location = new Point(0, 48);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.Size = new Size(700, 447);
            dgvUrunler.CellClick += dgvUrunler_CellClick;
            //
            // lblAra
            //
            lblAra.AutoSize = true;
            lblAra.Location = new Point(15, 15);
            lblAra.Name = "lblAra";
            lblAra.Text = "Ürün / kategori ara:";
            //
            // txtAra
            //
            txtAra.Location = new Point(15, 35);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(265, 23);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += txtAra_TextChanged;
            //
            // lblAyrac
            //
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(15, 72);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(265, 2);
            //
            // lblUrunAdi
            //
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Location = new Point(15, 85);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Text = "Ürün Adı:";
            //
            // txtUrunAdi
            //
            txtUrunAdi.Location = new Point(15, 105);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(265, 23);
            txtUrunAdi.TabIndex = 1;
            txtUrunAdi.MaxLength = 100;
            //
            // lblKategori
            //
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(15, 140);
            lblKategori.Name = "lblKategori";
            lblKategori.Text = "Kategori:";
            //
            // cmbKategori
            //
            cmbKategori.Location = new Point(15, 160);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(265, 23);
            cmbKategori.TabIndex = 2;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            //
            // lblFiyat
            //
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(15, 195);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Text = "Fiyat (TL):";
            //
            // nudFiyat
            //
            nudFiyat.Location = new Point(15, 215);
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(265, 23);
            nudFiyat.TabIndex = 3;
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudFiyat.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudFiyat.ThousandsSeparator = true;
            nudFiyat.TextAlign = HorizontalAlignment.Right;
            //
            // lblStok
            //
            lblStok.AutoSize = true;
            lblStok.Location = new Point(15, 250);
            lblStok.Name = "lblStok";
            lblStok.Text = "Stok:";
            //
            // nudStok
            //
            nudStok.Location = new Point(15, 270);
            nudStok.Name = "nudStok";
            nudStok.Size = new Size(265, 23);
            nudStok.TabIndex = 4;
            nudStok.DecimalPlaces = 0;
            nudStok.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStok.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudStok.ThousandsSeparator = true;
            nudStok.TextAlign = HorizontalAlignment.Right;
            //
            // btnEkle
            //
            btnEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(15, 315);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(130, 38);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            //
            // btnGuncelle
            //
            btnGuncelle.BackColor = Color.FromArgb(37, 99, 235);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(150, 315);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(130, 38);
            btnGuncelle.TabIndex = 6;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            //
            // btnSil
            //
            btnSil.BackColor = Color.FromArgb(220, 38, 38);
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(15, 360);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(130, 38);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            //
            // btnTemizle
            //
            btnTemizle.BackColor = Color.FromArgb(100, 116, 139);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(150, 360);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 38);
            btnTemizle.TabIndex = 8;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            //
            // FrmUrun
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1000, 495);
            Controls.Add(dgvUrunler);
            Controls.Add(pnlSag);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 495);
            Name = "FrmUrun";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ürün İşlemleri";
            Load += FrmUrun_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).EndInit();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslik;
        private Panel pnlSag;
        private DataGridView dgvUrunler;
        private Label lblAra;
        private TextBox txtAra;
        private Label lblAyrac;
        private Label lblUrunAdi;
        private TextBox txtUrunAdi;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblFiyat;
        private NumericUpDown nudFiyat;
        private Label lblStok;
        private NumericUpDown nudStok;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
    }
}
