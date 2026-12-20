using System.Data;
using Microsoft.Data.SqlClient;
using MagazaOtomasyonu.Data;
using MagazaOtomasyonu.Helpers;

namespace MagazaOtomasyonu.Forms
{
    /// <summary>
    /// Ozel sorgular. Her rapor ayri bir stored procedure'dur (05_StoredProcedures_Raporlar.sql).
    /// </summary>
    public partial class FrmRaporlar : Form
    {
        private static readonly string[] ParaKolonlari =
            { "Fiyat", "Ciro", "ToplamTutar", "BirimFiyat", "Toplam", "EskiFiyat", "YeniFiyat", "Fark" };

        private static readonly string[] TarihKolonlari = { "SatisTarihi", "DegisimTarihi" };

        public FrmRaporlar()
        {
            InitializeComponent();
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            Ui.GridAyarla(dgvRapor);
            dtpBaslangic.Value = DateTime.Today.AddMonths(-1);
            dtpBitis.Value = DateTime.Today;
        }

        private void RaporGoster(string raporAdi, string procedureAdi, params SqlParameter[] parametreler)
        {
            DataTable sonuc = null;
            if (!Ui.Dene(() => sonuc = Db.Tablo(procedureAdi, parametreler))) return;

            dgvRapor.DataSource = sonuc;
            Ui.ParaBicimi(dgvRapor, ParaKolonlari);
            Ui.TarihBicimi(dgvRapor, TarihKolonlari);

            lblBaslik.Text = "Raporlar — " + raporAdi;
            lblSonuc.Text = sonuc.Rows.Count == 0
                ? "Kayıt bulunamadı."
                : $"{sonuc.Rows.Count} kayıt listelendi.";
        }

        private void btnEnPahali_Click(object sender, EventArgs e) =>
            RaporGoster("En Pahalı Ürün", "sp_Rapor_EnPahaliUrun");

        private void btnEnCokAlan_Click(object sender, EventArgs e) =>
            RaporGoster("En Çok Ürün Alan Müşteri", "sp_Rapor_EnCokUrunAlanMusteri");

        private void btnCokSatan_Click(object sender, EventArgs e) =>
            RaporGoster($"En Çok Satan {(int)nudTopN.Value} Ürün", "sp_Rapor_EnCokSatanUrunler",
                Db.P("@Adet", (int)nudTopN.Value));

        private void btnKategoriCiro_Click(object sender, EventArgs e) =>
            RaporGoster("Kategori Bazlı Ciro", "sp_Rapor_KategoriBazliCiro");

        private void btnAzStok_Click(object sender, EventArgs e) =>
            RaporGoster($"Stoğu {(int)nudEsik.Value} ve Altı Olan Ürünler", "sp_Rapor_StokuAzalanUrunler",
                Db.P("@Esik", (int)nudEsik.Value));

        private void btnTarih_Click(object sender, EventArgs e)
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                Ui.Uyari("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
                return;
            }

            RaporGoster($"Satışlar ({dtpBaslangic.Value:dd.MM.yyyy} - {dtpBitis.Value:dd.MM.yyyy})",
                "sp_Rapor_TarihAraligiSatislar",
                Db.P("@Baslangic", dtpBaslangic.Value.Date),
                Db.P("@Bitis", dtpBitis.Value.Date));
        }

        private void btnFiyatLog_Click(object sender, EventArgs e) =>
            RaporGoster("Fiyat Değişim Geçmişi", "sp_Rapor_FiyatDegisimleri");
    }
}
