using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MagazaOtomasyonu.Data
{
    /// <summary>
    /// Veritabani erisim katmani.
    /// Uygulamada HIC SQL sorgusu yazilmaz; tum komutlar
    /// CommandType.StoredProcedure ile stored procedure adi + parametreler uzerinden calisir.
    /// </summary>
    internal static class Db
    {
        private static string BaglantiCumlesi =>
            ConfigurationManager.ConnectionStrings["MagazaDB"].ConnectionString;

        private static SqlCommand KomutOlustur(SqlConnection baglanti, string procedureAdi, SqlParameter[] parametreler)
        {
            var komut = new SqlCommand(procedureAdi, baglanti)
            {
                CommandType = CommandType.StoredProcedure
            };
            if (parametreler != null && parametreler.Length > 0)
                komut.Parameters.AddRange(parametreler);
            return komut;
        }

        /// <summary>Listeleme/rapor procedure'lerini calistirip DataTable dondurur.</summary>
        public static DataTable Tablo(string procedureAdi, params SqlParameter[] parametreler)
        {
            using var baglanti = new SqlConnection(BaglantiCumlesi);
            using var komut = KomutOlustur(baglanti, procedureAdi, parametreler);
            using var adapter = new SqlDataAdapter(komut);
            var tablo = new DataTable();
            adapter.Fill(tablo);
            return tablo;
        }

        /// <summary>Ekle/guncelle/sil procedure'lerini calistirir.</summary>
        public static void Calistir(string procedureAdi, params SqlParameter[] parametreler)
        {
            using var baglanti = new SqlConnection(BaglantiCumlesi);
            using var komut = KomutOlustur(baglanti, procedureAdi, parametreler);
            baglanti.Open();
            komut.ExecuteNonQuery();
        }

        /// <summary>Kisa yoldan parametre olusturur (null -> DBNull).</summary>
        public static SqlParameter P(string ad, object deger) =>
            new SqlParameter(ad, deger ?? DBNull.Value);

        /// <summary>Sadece baglantinin acilip acilmadigini kontrol eder (sorgu calistirmaz).</summary>
        public static bool BaglantiTest(out string hata)
        {
            try
            {
                using var baglanti = new SqlConnection(BaglantiCumlesi);
                baglanti.Open();
                hata = null;
                return true;
            }
            catch (Exception ex)
            {
                hata = ex.Message;
                return false;
            }
        }
    }
}
