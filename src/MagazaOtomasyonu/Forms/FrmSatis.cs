using System.Data;
using MagazaOtomasyonu.Data;
using MagazaOtomasyonu.Helpers;

namespace MagazaOtomasyonu.Forms
{
    public partial class FrmSatis : Form
    {
        private int _seciliId;

        public FrmSatis()
        {
            InitializeComponent();
        }

        private void FrmSatis_Load(object sender, EventArgs e)
        {
            Ui.GridAyarla(dgvSatislar);
            MusterileriYukle();
            UrunleriYukle();
            Listele();
        }

        private void MusterileriYukle()
        {
            Ui.Dene(() =>
            {
                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";
                cmbMusteri.DataSource = Db.Tablo("sp_Musteri_Listele");
            });
        }

        // Stok her satistan sonra degistigi icin urun listesi yeniden yuklenir
        private void UrunleriYukle()
        {
            object secili = cmbUrun.SelectedValue;
            Ui.Dene(() =>
            {
                cmbUrun.DisplayMember = "UrunAdi";
                cmbUrun.ValueMember = "UrunID";
                cmbUrun.DataSource = Db.Tablo("sp_Urun_Listele");
            });
            if (secili != null) cmbUrun.SelectedValue = secili;
            UrunBilgisiGoster();
        }

        private void Listele()
        {
            Ui.Dene(() => dgvSatislar.DataSource = Db.Tablo("sp_Satis_Listele"));
            Ui.KolonGizle(dgvSatislar, "MusteriID", "UrunID");
            Ui.ParaBicimi(dgvSatislar, "BirimFiyat", "Toplam");
            Ui.TarihBicimi(dgvSatislar, "SatisTarihi");
        }

        private void UrunBilgisiGoster()
        {
            if (cmbUrun.SelectedItem is DataRowView urun)
                lblBilgi.Text = $"Birim fiyat: {Convert.ToDecimal(urun["Fiyat"]):N2} TL\nMevcut stok: {urun["Stok"]}";
            else
                lblBilgi.Text = "";
        }

        private void Temizle()
        {
            _seciliId = 0;
            if (cmbMusteri.Items.Count > 0) cmbMusteri.SelectedIndex = 0;
            if (cmbUrun.Items.Count > 0) cmbUrun.SelectedIndex = 0;
            nudAdet.Value = 1;
            dgvSatislar.ClearSelection();
        }

        private bool SecimVarMi()
        {
            if (_seciliId > 0) return true;
            Ui.Uyari("Önce listeden bir satış seçin.");
            return false;
        }

        private bool ComboDoluMu()
        {
            if (cmbMusteri.SelectedValue != null && cmbUrun.SelectedValue != null) return true;
            Ui.Uyari("Satış için önce müşteri ve ürün ekleyin / seçin.");
            return false;
        }

        private void Yenile()
        {
            Listele();
            UrunleriYukle();
            Temizle();
        }

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e) => UrunBilgisiGoster();

        private void dgvSatislar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvSatislar.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(satir.Cells["SatisID"].Value);
            cmbMusteri.SelectedValue = satir.Cells["MusteriID"].Value;
            cmbUrun.SelectedValue = satir.Cells["UrunID"].Value;
            nudAdet.Value = Math.Max(nudAdet.Minimum, Math.Min(nudAdet.Maximum, Convert.ToDecimal(satir.Cells["Adet"].Value)));
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!ComboDoluMu()) return;

            // Stok kontrolu ve stok dusurme trigger tarafindan yapilir
            bool basarili = Ui.Dene(() => Db.Calistir("sp_Satis_Ekle",
                Db.P("@MusteriID", cmbMusteri.SelectedValue),
                Db.P("@UrunID", cmbUrun.SelectedValue),
                Db.P("@Adet", (int)nudAdet.Value)));

            if (basarili) Yenile();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi() || !ComboDoluMu()) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Satis_Guncelle",
                Db.P("@SatisID", _seciliId),
                Db.P("@MusteriID", cmbMusteri.SelectedValue),
                Db.P("@UrunID", cmbUrun.SelectedValue),
                Db.P("@Adet", (int)nudAdet.Value)));

            if (basarili) Yenile();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi()) return;
            if (!Ui.Onay("Seçili satış silinsin mi? (Adet stoğa geri eklenecek)")) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Satis_Sil",
                Db.P("@SatisID", _seciliId)));

            if (basarili) Yenile();
        }

        private void btnTemizle_Click(object sender, EventArgs e) => Temizle();
    }
}
