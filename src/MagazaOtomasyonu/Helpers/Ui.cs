using Microsoft.Data.SqlClient;

namespace MagazaOtomasyonu.Helpers
{
    /// <summary>Formlarda tekrar eden arayuz islemleri.</summary>
    internal static class Ui
    {
        /// <summary>Islemi calistirir, veritabani hatasini kullaniciya gosterir.</summary>
        public static bool Dene(Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (SqlException ex)
            {
                // THROW ile gelen kendi mesajlarimiz ilk hatada olur
                string mesaj = ex.Errors.Count > 0 ? ex.Errors[0].Message : ex.Message;
                MessageBox.Show(mesaj, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void Bilgi(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Uyari(string mesaj) =>
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static bool Onay(string mesaj) =>
            MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>DataGridView'i salt okunur, tam satir secimli hale getirir.</summary>
        public static void GridAyarla(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 246, 252);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        /// <summary>Kullaniciya gosterilmesi gerekmeyen (ID gibi) kolonlari gizler.</summary>
        public static void KolonGizle(DataGridView dgv, params string[] kolonlar)
        {
            foreach (var kolon in kolonlar)
                if (dgv.Columns.Contains(kolon))
                    dgv.Columns[kolon].Visible = false;
        }

        /// <summary>Para kolonlarini "1.299,90" bicimine getirir.</summary>
        public static void ParaBicimi(DataGridView dgv, params string[] kolonlar)
        {
            foreach (var kolon in kolonlar)
                if (dgv.Columns.Contains(kolon))
                    dgv.Columns[kolon].DefaultCellStyle.Format = "N2";
        }

        /// <summary>Tarih kolonlarini "gg.aa.yyyy ss:dd" bicimine getirir.</summary>
        public static void TarihBicimi(DataGridView dgv, params string[] kolonlar)
        {
            foreach (var kolon in kolonlar)
                if (dgv.Columns.Contains(kolon))
                    dgv.Columns[kolon].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }
    }
}
