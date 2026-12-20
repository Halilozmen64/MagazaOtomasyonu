namespace MagazaOtomasyonu.Forms
{
    partial class FrmRaporlar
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
            pnlSol = new Panel();
            dgvRapor = new DataGridView();
            lblSonuc = new Label();
            btnEnPahali = new Button();
            btnEnCokAlan = new Button();
            lblTopN = new Label();
            nudTopN = new NumericUpDown();
            btnCokSatan = new Button();
            btnKategoriCiro = new Button();
            lblEsik = new Label();
            nudEsik = new NumericUpDown();
            btnAzStok = new Button();
            lblBaslangic = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            btnTarih = new Button();
            btnFiyatLog = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTopN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEsik).BeginInit();
            pnlSol.SuspendLayout();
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
            lblBaslik.Size = new Size(1100, 48);
            lblBaslik.Text = "Raporlar";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSol
            // 
            pnlSol.AutoScroll = true;
            pnlSol.BackColor = Color.White;
            pnlSol.Controls.Add(btnFiyatLog);
            pnlSol.Controls.Add(btnTarih);
            pnlSol.Controls.Add(dtpBitis);
            pnlSol.Controls.Add(lblBitis);
            pnlSol.Controls.Add(dtpBaslangic);
            pnlSol.Controls.Add(lblBaslangic);
            pnlSol.Controls.Add(btnAzStok);
            pnlSol.Controls.Add(nudEsik);
            pnlSol.Controls.Add(lblEsik);
            pnlSol.Controls.Add(btnKategoriCiro);
            pnlSol.Controls.Add(btnCokSatan);
            pnlSol.Controls.Add(nudTopN);
            pnlSol.Controls.Add(lblTopN);
            pnlSol.Controls.Add(btnEnCokAlan);
            pnlSol.Controls.Add(btnEnPahali);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 48);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(285, 562);
            // 
            // dgvRapor
            // 
            dgvRapor.Dock = DockStyle.Fill;
            dgvRapor.Location = new Point(285, 48);
            dgvRapor.Name = "dgvRapor";
            dgvRapor.Size = new Size(815, 532);
            // 
            // lblSonuc
            // 
            lblSonuc.Dock = DockStyle.Bottom;
            lblSonuc.Location = new Point(285, 580);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Padding = new Padding(10, 0, 0, 0);
            lblSonuc.Size = new Size(815, 30);
            lblSonuc.Text = "Soldan bir rapor seçin.";
            lblSonuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnEnPahali
            // 
            btnEnPahali.BackColor = Color.FromArgb(239, 246, 255);
            btnEnPahali.Cursor = Cursors.Hand;
            btnEnPahali.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnEnPahali.FlatStyle = FlatStyle.Flat;
            btnEnPahali.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEnPahali.ForeColor = Color.FromArgb(30, 64, 175);
            btnEnPahali.Location = new Point(15, 15);
            btnEnPahali.Name = "btnEnPahali";
            btnEnPahali.Size = new Size(250, 38);
            btnEnPahali.TabIndex = 0;
            btnEnPahali.Text = "En Pahalı Ürün";
            btnEnPahali.UseVisualStyleBackColor = false;
            btnEnPahali.Click += btnEnPahali_Click;
            // 
            // btnEnCokAlan
            // 
            btnEnCokAlan.BackColor = Color.FromArgb(239, 246, 255);
            btnEnCokAlan.Cursor = Cursors.Hand;
            btnEnCokAlan.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnEnCokAlan.FlatStyle = FlatStyle.Flat;
            btnEnCokAlan.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEnCokAlan.ForeColor = Color.FromArgb(30, 64, 175);
            btnEnCokAlan.Location = new Point(15, 60);
            btnEnCokAlan.Name = "btnEnCokAlan";
            btnEnCokAlan.Size = new Size(250, 38);
            btnEnCokAlan.TabIndex = 1;
            btnEnCokAlan.Text = "En Çok Ürün Alan Müşteri";
            btnEnCokAlan.UseVisualStyleBackColor = false;
            btnEnCokAlan.Click += btnEnCokAlan_Click;
            // 
            // lblTopN
            // 
            lblTopN.AutoSize = true;
            lblTopN.Location = new Point(15, 110);
            lblTopN.Name = "lblTopN";
            lblTopN.Text = "Listelenecek ürün sayısı:";
            // 
            // nudTopN
            // 
            nudTopN.Location = new Point(15, 130);
            nudTopN.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudTopN.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTopN.Name = "nudTopN";
            nudTopN.Size = new Size(250, 23);
            nudTopN.TabIndex = 2;
            nudTopN.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnCokSatan
            // 
            btnCokSatan.BackColor = Color.FromArgb(239, 246, 255);
            btnCokSatan.Cursor = Cursors.Hand;
            btnCokSatan.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnCokSatan.FlatStyle = FlatStyle.Flat;
            btnCokSatan.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCokSatan.ForeColor = Color.FromArgb(30, 64, 175);
            btnCokSatan.Location = new Point(15, 162);
            btnCokSatan.Name = "btnCokSatan";
            btnCokSatan.Size = new Size(250, 38);
            btnCokSatan.TabIndex = 3;
            btnCokSatan.Text = "En Çok Satan Ürünler";
            btnCokSatan.UseVisualStyleBackColor = false;
            btnCokSatan.Click += btnCokSatan_Click;
            // 
            // btnKategoriCiro
            // 
            btnKategoriCiro.BackColor = Color.FromArgb(239, 246, 255);
            btnKategoriCiro.Cursor = Cursors.Hand;
            btnKategoriCiro.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnKategoriCiro.FlatStyle = FlatStyle.Flat;
            btnKategoriCiro.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnKategoriCiro.ForeColor = Color.FromArgb(30, 64, 175);
            btnKategoriCiro.Location = new Point(15, 207);
            btnKategoriCiro.Name = "btnKategoriCiro";
            btnKategoriCiro.Size = new Size(250, 38);
            btnKategoriCiro.TabIndex = 4;
            btnKategoriCiro.Text = "Kategori Bazlı Ciro";
            btnKategoriCiro.UseVisualStyleBackColor = false;
            btnKategoriCiro.Click += btnKategoriCiro_Click;
            // 
            // lblEsik
            // 
            lblEsik.AutoSize = true;
            lblEsik.Location = new Point(15, 257);
            lblEsik.Name = "lblEsik";
            lblEsik.Text = "Stok eşiği (bu değer ve altı):";
            // 
            // nudEsik
            // 
            nudEsik.Location = new Point(15, 277);
            nudEsik.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudEsik.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudEsik.Name = "nudEsik";
            nudEsik.Size = new Size(250, 23);
            nudEsik.TabIndex = 5;
            nudEsik.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnAzStok
            // 
            btnAzStok.BackColor = Color.FromArgb(239, 246, 255);
            btnAzStok.Cursor = Cursors.Hand;
            btnAzStok.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnAzStok.FlatStyle = FlatStyle.Flat;
            btnAzStok.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAzStok.ForeColor = Color.FromArgb(30, 64, 175);
            btnAzStok.Location = new Point(15, 309);
            btnAzStok.Name = "btnAzStok";
            btnAzStok.Size = new Size(250, 38);
            btnAzStok.TabIndex = 6;
            btnAzStok.Text = "Stoğu Azalan Ürünler";
            btnAzStok.UseVisualStyleBackColor = false;
            btnAzStok.Click += btnAzStok_Click;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(15, 359);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Text = "Başlangıç tarihi:";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(15, 379);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(250, 23);
            dtpBaslangic.TabIndex = 7;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(15, 409);
            lblBitis.Name = "lblBitis";
            lblBitis.Text = "Bitiş tarihi:";
            // 
            // dtpBitis
            // 
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(15, 429);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(250, 23);
            dtpBitis.TabIndex = 8;
            // 
            // btnTarih
            // 
            btnTarih.BackColor = Color.FromArgb(239, 246, 255);
            btnTarih.Cursor = Cursors.Hand;
            btnTarih.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnTarih.FlatStyle = FlatStyle.Flat;
            btnTarih.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnTarih.ForeColor = Color.FromArgb(30, 64, 175);
            btnTarih.Location = new Point(15, 461);
            btnTarih.Name = "btnTarih";
            btnTarih.Size = new Size(250, 38);
            btnTarih.TabIndex = 9;
            btnTarih.Text = "Tarih Aralığı Satışlar";
            btnTarih.UseVisualStyleBackColor = false;
            btnTarih.Click += btnTarih_Click;
            // 
            // btnFiyatLog
            // 
            btnFiyatLog.BackColor = Color.FromArgb(239, 246, 255);
            btnFiyatLog.Cursor = Cursors.Hand;
            btnFiyatLog.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnFiyatLog.FlatStyle = FlatStyle.Flat;
            btnFiyatLog.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnFiyatLog.ForeColor = Color.FromArgb(30, 64, 175);
            btnFiyatLog.Location = new Point(15, 506);
            btnFiyatLog.Name = "btnFiyatLog";
            btnFiyatLog.Size = new Size(250, 38);
            btnFiyatLog.TabIndex = 10;
            btnFiyatLog.Text = "Fiyat Değişim Geçmişi";
            btnFiyatLog.UseVisualStyleBackColor = false;
            btnFiyatLog.Click += btnFiyatLog_Click;
            // 
            // FrmRaporlar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 610);
            Controls.Add(dgvRapor);
            Controls.Add(lblSonuc);
            Controls.Add(pnlSol);
            Controls.Add(lblBaslik);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 600);
            Name = "FrmRaporlar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Raporlar";
            Load += FrmRaporlar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTopN).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEsik).EndInit();
            pnlSol.ResumeLayout(false);
            pnlSol.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslik;
        private Panel pnlSol;
        private DataGridView dgvRapor;
        private Label lblSonuc;
        private Button btnEnPahali;
        private Button btnEnCokAlan;
        private Label lblTopN;
        private NumericUpDown nudTopN;
        private Button btnCokSatan;
        private Button btnKategoriCiro;
        private Label lblEsik;
        private NumericUpDown nudEsik;
        private Button btnAzStok;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Button btnTarih;
        private Button btnFiyatLog;
    }
}
