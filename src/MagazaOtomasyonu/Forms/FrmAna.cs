using MagazaOtomasyonu.Data;

namespace MagazaOtomasyonu.Forms
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void FrmAna_Load(object sender, EventArgs e)
        {
            if (Db.BaglantiTest(out string hata))
            {
                lblDurum.Text = "● Veritabanı bağlantısı başarılı";
                lblDurum.ForeColor = Color.FromArgb(22, 163, 74);
            }
            else
            {
                lblDurum.Text = "● Veritabanına bağlanılamadı — App.config içindeki bağlantı cümlesini kontrol edin";
                lblDurum.ForeColor = Color.FromArgb(220, 38, 38);
                MessageBox.Show(hata, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Ac(Form form)
        {
            using (form)
                form.ShowDialog();
        }

        private void btnKategoriler_Click(object sender, EventArgs e) => Ac(new FrmKategori());
        private void btnUrunler_Click(object sender, EventArgs e) => Ac(new FrmUrun());
        private void btnMusteriler_Click(object sender, EventArgs e) => Ac(new FrmMusteri());
        private void btnSatislar_Click(object sender, EventArgs e) => Ac(new FrmSatis());
        private void btnRaporlar_Click(object sender, EventArgs e) => Ac(new FrmRaporlar());
        private void btnCikis_Click(object sender, EventArgs e) => Close();
    }
}
