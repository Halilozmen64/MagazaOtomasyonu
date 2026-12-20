namespace MagazaOtomasyonu.Forms
{
    partial class FrmKategori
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
            dgvKategoriler = new DataGridView();
            lblKategoriAdi = new Label();
            txtKategoriAdi = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKategoriler).BeginInit();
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
            lblBaslik.Text = "Kategori İşlemleri";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlSag
            //
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(txtKategoriAdi);
            pnlSag.Controls.Add(lblKategoriAdi);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(700, 48);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(300, 422);
            //
            // dgvKategoriler
            //
            dgvKategoriler.Dock = DockStyle.Fill;
            dgvKategoriler.Location = new Point(0, 48);
            dgvKategoriler.Name = "dgvKategoriler";
            dgvKategoriler.Size = new Size(700, 422);
            dgvKategoriler.CellClick += dgvKategoriler_CellClick;
            //
            // lblKategoriAdi
            //
            lblKategoriAdi.AutoSize = true;
            lblKategoriAdi.Location = new Point(15, 15);
            lblKategoriAdi.Name = "lblKategoriAdi";
            lblKategoriAdi.Text = "Kategori Adı:";
            //
            // txtKategoriAdi
            //
            txtKategoriAdi.Location = new Point(15, 35);
            txtKategoriAdi.Name = "txtKategoriAdi";
            txtKategoriAdi.Size = new Size(265, 23);
            txtKategoriAdi.TabIndex = 0;
            txtKategoriAdi.MaxLength = 50;
            //
            // btnEkle
            //
            btnEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(15, 80);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(130, 38);
            btnEkle.TabIndex = 1;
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
            btnGuncelle.Location = new Point(150, 80);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(130, 38);
            btnGuncelle.TabIndex = 2;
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
            btnSil.Location = new Point(15, 125);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(130, 38);
            btnSil.TabIndex = 3;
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
            btnTemizle.Location = new Point(150, 125);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 38);
            btnTemizle.TabIndex = 4;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            //
            // FrmKategori
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1000, 470);
            Controls.Add(dgvKategoriler);
            Controls.Add(pnlSag);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 470);
            Name = "FrmKategori";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kategori İşlemleri";
            Load += FrmKategori_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKategoriler).EndInit();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslik;
        private Panel pnlSag;
        private DataGridView dgvKategoriler;
        private Label lblKategoriAdi;
        private TextBox txtKategoriAdi;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
    }
}
