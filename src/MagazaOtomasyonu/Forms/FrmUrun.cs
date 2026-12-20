using MagazaOtomasyonu.Data;
using MagazaOtomasyonu.Helpers;

namespace MagazaOtomasyonu.Forms
{
    public partial class FrmUrun : Form
    {
        private int _seciliId;

        public FrmUrun()
        {
            InitializeComponent();
        }

        private void FrmUrun_Load(object sender, EventArgs e)
        {
            Ui.GridAyarla(dgvUrunler);
            KategorileriYukle();
            Listele();
        }

        private void KategorileriYukle()
        {
            Ui.Dene(() =>
            {
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = Db.Tablo("sp_Kategori_Listele");
            });
        }

        private void Listele()
        {
            string aranan = txtAra.Text.Trim();
            Ui.Dene(() =>
            {
                dgvUrunler.DataSource = aranan.Length == 0
                    ? Db.Tablo("sp_Urun_Listele")
                    : Db.Tablo("sp_Urun_Ara", Db.P("@Aranan", aranan));
            });
            Ui.KolonGizle(dgvUrunler, "KategoriID");
            Ui.ParaBicimi(dgvUrunler, "Fiyat");
        }

        private void Temizle()
        {
            _seciliId = 0;
            txtUrunAdi.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            nudFiyat.Value = 0;
            nudStok.Value = 0;
            dgvUrunler.ClearSelection();
            txtUrunAdi.Focus();
        }

        private bool SecimVarMi()
        {
            if (_seciliId > 0) return true;
            Ui.Uyari("Önce listeden bir ürün seçin.");
            return false;
        }

        private bool KategoriSeciliMi()
        {
            if (cmbKategori.SelectedValue != null) return true;
            Ui.Uyari("Önce bir kategori ekleyin / seçin.");
            return false;
        }

        private void txtAra_TextChanged(object sender, EventArgs e) => Listele();

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvUrunler.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(satir.Cells["UrunID"].Value);
            txtUrunAdi.Text = Convert.ToString(satir.Cells["UrunAdi"].Value);
            cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            nudFiyat.Value = Math.Min(nudFiyat.Maximum, Convert.ToDecimal(satir.Cells["Fiyat"].Value));
            nudStok.Value = Math.Min(nudStok.Maximum, Convert.ToDecimal(satir.Cells["Stok"].Value));
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!KategoriSeciliMi()) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Urun_Ekle",
                Db.P("@UrunAdi", txtUrunAdi.Text),
                Db.P("@KategoriID", cmbKategori.SelectedValue),
                Db.P("@Fiyat", nudFiyat.Value),
                Db.P("@Stok", (int)nudStok.Value)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi() || !KategoriSeciliMi()) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Urun_Guncelle",
                Db.P("@UrunID", _seciliId),
                Db.P("@UrunAdi", txtUrunAdi.Text),
                Db.P("@KategoriID", cmbKategori.SelectedValue),
                Db.P("@Fiyat", nudFiyat.Value),
                Db.P("@Stok", (int)nudStok.Value)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi()) return;
            if (!Ui.Onay($"\"{txtUrunAdi.Text}\" ürünü silinsin mi?")) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Urun_Sil",
                Db.P("@UrunID", _seciliId)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => Temizle();
    }
}
