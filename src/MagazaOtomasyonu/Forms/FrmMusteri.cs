using MagazaOtomasyonu.Data;
using MagazaOtomasyonu.Helpers;

namespace MagazaOtomasyonu.Forms
{
    public partial class FrmMusteri : Form
    {
        private int _seciliId;

        public FrmMusteri()
        {
            InitializeComponent();
        }

        private void FrmMusteri_Load(object sender, EventArgs e)
        {
            Ui.GridAyarla(dgvMusteriler);
            Listele();
        }

        private void Listele()
        {
            Ui.Dene(() => dgvMusteriler.DataSource = Db.Tablo("sp_Musteri_Listele"));
            Ui.KolonGizle(dgvMusteriler, "AdSoyad");
            Ui.TarihBicimi(dgvMusteriler, "KayitTarihi");
        }

        private void Temizle()
        {
            _seciliId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            dgvMusteriler.ClearSelection();
            txtAd.Focus();
        }

        private bool SecimVarMi()
        {
            if (_seciliId > 0) return true;
            Ui.Uyari("Önce listeden bir müşteri seçin.");
            return false;
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvMusteriler.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(satir.Cells["MusteriID"].Value);
            txtAd.Text = Convert.ToString(satir.Cells["Ad"].Value);
            txtSoyad.Text = Convert.ToString(satir.Cells["Soyad"].Value);
            txtTelefon.Text = Convert.ToString(satir.Cells["Telefon"].Value);
            txtEmail.Text = Convert.ToString(satir.Cells["Email"].Value);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            bool basarili = Ui.Dene(() => Db.Calistir("sp_Musteri_Ekle",
                Db.P("@Ad", txtAd.Text),
                Db.P("@Soyad", txtSoyad.Text),
                Db.P("@Telefon", txtTelefon.Text),
                Db.P("@Email", txtEmail.Text)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi()) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Musteri_Guncelle",
                Db.P("@MusteriID", _seciliId),
                Db.P("@Ad", txtAd.Text),
                Db.P("@Soyad", txtSoyad.Text),
                Db.P("@Telefon", txtTelefon.Text),
                Db.P("@Email", txtEmail.Text)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!SecimVarMi()) return;
            if (!Ui.Onay($"{txtAd.Text} {txtSoyad.Text} silinsin mi?")) return;

            bool basarili = Ui.Dene(() => Db.Calistir("sp_Musteri_Sil",
                Db.P("@MusteriID", _seciliId)));

            if (basarili)
            {
                Listele();
                Temizle();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => Temizle();
    }
}
