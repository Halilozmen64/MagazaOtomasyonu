namespace MagazaOtomasyonu.Forms
{
    partial class FrmSatis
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
            dgvSatislar = new DataGridView();
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            lblUrun = new Label();
            cmbUrun = new ComboBox();
            lblAdet = new Label();
            nudAdet = new NumericUpDown();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblBilgi = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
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
            lblBaslik.Text = "Satış İşlemleri";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlSag
            //
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(lblBilgi);
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(nudAdet);
            pnlSag.Controls.Add(lblAdet);
            pnlSag.Controls.Add(cmbUrun);
            pnlSag.Controls.Add(lblUrun);
            pnlSag.Controls.Add(cmbMusteri);
            pnlSag.Controls.Add(lblMusteri);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(700, 48);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(300, 422);
            //
            // dgvSatislar
            //
            dgvSatislar.Dock = DockStyle.Fill;
            dgvSatislar.Location = new Point(0, 48);
            dgvSatislar.Name = "dgvSatislar";
            dgvSatislar.Size = new Size(700, 422);
            dgvSatislar.CellClick += dgvSatislar_CellClick;
            //
            // lblMusteri
            //
            lblMusteri.AutoSize = true;
            lblMusteri.Location = new Point(15, 15);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Text = "Müşteri:";
            //
            // cmbMusteri
            //
            cmbMusteri.Location = new Point(15, 35);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(265, 23);
            cmbMusteri.TabIndex = 0;
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            //
            // lblUrun
            //
            lblUrun.AutoSize = true;
            lblUrun.Location = new Point(15, 70);
            lblUrun.Name = "lblUrun";
            lblUrun.Text = "Ürün:";
            //
            // cmbUrun
            //
            cmbUrun.Location = new Point(15, 90);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(265, 23);
            cmbUrun.TabIndex = 1;
            cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrun.SelectedIndexChanged += cmbUrun_SelectedIndexChanged;
            //
            // lblAdet
            //
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(15, 125);
            lblAdet.Name = "lblAdet";
            lblAdet.Text = "Adet:";
            //
            // nudAdet
            //
            nudAdet.Location = new Point(15, 145);
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(265, 23);
            nudAdet.TabIndex = 2;
            nudAdet.DecimalPlaces = 0;
            nudAdet.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.ThousandsSeparator = true;
            nudAdet.TextAlign = HorizontalAlignment.Right;
            //
            // btnEkle
            //
            btnEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(15, 190);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(130, 38);
            btnEkle.TabIndex = 3;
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
            btnGuncelle.Location = new Point(150, 190);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(130, 38);
            btnGuncelle.TabIndex = 4;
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
            btnSil.Location = new Point(15, 235);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(130, 38);
            btnSil.TabIndex = 5;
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
            btnTemizle.Location = new Point(150, 235);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 38);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            //
            // lblBilgi
            //
            lblBilgi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblBilgi.ForeColor = Color.FromArgb(37, 99, 235);
            lblBilgi.Location = new Point(15, 290);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(265, 45);
            lblBilgi.Text = "";
            //
            // FrmSatis
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1000, 470);
            Controls.Add(dgvSatislar);
            Controls.Add(pnlSag);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 470);
            Name = "FrmSatis";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Satış İşlemleri";
            Load += FrmSatis_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslik;
        private Panel pnlSag;
        private DataGridView dgvSatislar;
        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblUrun;
        private ComboBox cmbUrun;
        private Label lblAdet;
        private NumericUpDown nudAdet;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblBilgi;
    }
}
