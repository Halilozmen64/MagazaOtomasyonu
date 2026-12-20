using MagazaOtomasyonu.Data;
using MagazaOtomasyonu.Helpers;

namespace MagazaOtomasyonu.Forms
{
    public partial class FrmKategori : Form
    {
        private int _seciliId;

        public FrmKategori()
        {
            InitializeComponent();
        }

        private void FrmKategori_Load(object sender, EventArgs e)
        {
            Ui.GridAyarla(dgvKategoriler);
            Listele();
        }

        private void Listele()
        {
            Ui.Dene(() => dgvKategoriler.DataSource = Db.Tablo("sp_Kategori_Listele"));
        }

        private void Temizle()
        {
            _seciliId = 0;
            txtKategoriAdi.Clear();
            dgvKategoriler.ClearSelection();
            txtKategoriAdi.Focus();
        }

        private bool SecimVarMi()
        {
            if (_seciliId > 0) return true;
            Ui.Uyari("Önce listeden bir kategori seçin.");
            return false;
        }

        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvKategoriler.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(satir.Cells["KategoriID"].Value);
            txtKategoriAdi.Text = Convert.ToString(satir.Cells["KategoriAdi"].Value);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            bool basarili = Ui.Dene(() => Db.Calistir("sp_Kategori_Ekle",
                Db.P("@KategoriAdi", txtKategoriAdi.Text)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi()) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Kategori_Guncelle",
                Db.P("@KategoriID", _seciliId),
                Db.P("@KategoriAdi", txtKategoriAdi.Text)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi()) return;
            if (!Ui.Onay($"\"{txtKategoriAdi.Text}\" kategorisi silinsin mi?")) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Kategori_Sil",
                Db.P("@KategoriID", _seciliId)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => Temizle();
    }
}
