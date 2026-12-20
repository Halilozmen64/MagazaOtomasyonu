namespace MagazaOtomasyonu.Forms
{
    partial class FrmMusteri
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
            dgvMusteriler = new DataGridView();
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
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
            lblBaslik.Text = "Müşteri İşlemleri";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlSag
            //
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(txtEmail);
            pnlSag.Controls.Add(lblEmail);
            pnlSag.Controls.Add(txtTelefon);
            pnlSag.Controls.Add(lblTelefon);
            pnlSag.Controls.Add(txtSoyad);
            pnlSag.Controls.Add(lblSoyad);
            pnlSag.Controls.Add(txtAd);
            pnlSag.Controls.Add(lblAd);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(700, 48);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(300, 422);
            //
            // dgvMusteriler
            //
            dgvMusteriler.Dock = DockStyle.Fill;
            dgvMusteriler.Location = new Point(0, 48);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(700, 422);
            dgvMusteriler.CellClick += dgvMusteriler_CellClick;
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(15, 15);
            lblAd.Name = "lblAd";
            lblAd.Text = "Ad:";
            //
            // txtAd
            //
            txtAd.Location = new Point(15, 35);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(265, 23);
            txtAd.TabIndex = 0;
            txtAd.MaxLength = 50;
            //
            // lblSoyad
            //
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(15, 70);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Text = "Soyad:";
            //
            // txtSoyad
            //
            txtSoyad.Location = new Point(15, 90);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(265, 23);
            txtSoyad.TabIndex = 1;
            txtSoyad.MaxLength = 50;
            //
            // lblTelefon
            //
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(15, 125);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Text = "Telefon:";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(15, 145);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(265, 23);
            txtTelefon.TabIndex = 2;
            txtTelefon.MaxLength = 20;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 180);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "E-posta:";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(15, 200);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(265, 23);
            txtEmail.TabIndex = 3;
            txtEmail.MaxLength = 100;
            //
            // btnEkle
            //
            btnEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(15, 245);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(130, 38);
            btnEkle.TabIndex = 4;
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
            btnGuncelle.Location = new Point(150, 245);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(130, 38);
            btnGuncelle.TabIndex = 5;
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
            btnSil.Location = new Point(15, 290);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(130, 38);
            btnSil.TabIndex = 6;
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
            btnTemizle.Location = new Point(150, 290);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 38);
            btnTemizle.TabIndex = 7;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            //
            // FrmMusteri
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1000, 470);
            Controls.Add(dgvMusteriler);
            Controls.Add(pnlSag);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 470);
            Name = "FrmMusteri";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Müşteri İşlemleri";
            Load += FrmMusteri_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslik;
        private Panel pnlSag;
        private DataGridView dgvMusteriler;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
    }
}
