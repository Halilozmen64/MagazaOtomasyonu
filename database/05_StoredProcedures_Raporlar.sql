/* =========================================================
   05 - OZEL SORGULAR (RAPOR STORED PROCEDURE'LERI)
   ========================================================= */
USE MagazaOtomasyonDB;
GO

-- En pahali urun (esit fiyatli birden fazla urun varsa hepsi gelir)
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnPahaliUrun
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) WITH TIES
           u.UrunID,
           u.UrunAdi,
           k.KategoriAdi,
           u.Fiyat,
           u.Stok
    FROM dbo.Urunler AS u
    INNER JOIN dbo.Kategoriler AS k ON k.KategoriID = u.KategoriID
    ORDER BY u.Fiyat DESC;
END
GO

-- En cok urun (toplam adet) satin alan musteri
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokUrunAlanMusteri
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) WITH TIES
           m.MusteriID,
           m.Ad + N' ' + m.Soyad AS Musteri,
           SUM(s.Adet)           AS ToplamAdet,
           COUNT(*)              AS SatisSayisi,
           SUM(s.Toplam)         AS ToplamTutar
    FROM dbo.Satislar AS s
    INNER JOIN dbo.Musteriler AS m ON m.MusteriID = s.MusteriID
    GROUP BY m.MusteriID, m.Ad, m.Soyad
    ORDER BY SUM(s.Adet) DESC;
END
GO

-- En cok satan N urun
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokSatanUrunler
    @Adet INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Adet)
           u.UrunID,
           u.UrunAdi,
           SUM(s.Adet)   AS SatilanAdet,
           SUM(s.Toplam) AS Ciro
    FROM dbo.Satislar AS s
    INNER JOIN dbo.Urunler AS u ON u.UrunID = s.UrunID
    GROUP BY u.UrunID, u.UrunAdi
    ORDER BY SUM(s.Adet) DESC;
END
GO

-- Kategori bazli ciro (hic satisi olmayan kategoriler de 0 ile gelir)
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KategoriBazliCiro
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.KategoriAdi,
           ISNULL(SUM(s.Adet), 0)   AS SatilanAdet,
           ISNULL(SUM(s.Toplam), 0) AS Ciro
    FROM dbo.Kategoriler AS k
    LEFT JOIN dbo.Urunler  AS u ON u.KategoriID = k.KategoriID
    LEFT JOIN dbo.Satislar AS s ON s.UrunID     = u.UrunID
    GROUP BY k.KategoriAdi
    ORDER BY Ciro DESC;
END
GO

-- Stogu belirli esigin altina dusen urunler
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_StokuAzalanUrunler
    @Esik INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunID,
           u.UrunAdi,
           k.KategoriAdi,
           u.Stok
    FROM dbo.Urunler AS u
    INNER JOIN dbo.Kategoriler AS k ON k.KategoriID = u.KategoriID
    WHERE u.Stok <= @Esik
    ORDER BY u.Stok ASC;
END
GO

-- Iki tarih arasindaki satislar (bitis gunu dahil)
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_TarihAraligiSatislar
    @Baslangic DATE,
    @Bitis     DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.SatisID,
           m.Ad + N' ' + m.Soyad AS Musteri,
           u.UrunAdi,
           s.Adet,
           s.BirimFiyat,
           s.Toplam,
           s.SatisTarihi
    FROM dbo.Satislar AS s
    INNER JOIN dbo.Musteriler AS m ON m.MusteriID = s.MusteriID
    INNER JOIN dbo.Urunler    AS u ON u.UrunID    = s.UrunID
    WHERE s.SatisTarihi >= @Baslangic
      AND s.SatisTarihi <  DATEADD(DAY, 1, @Bitis)
    ORDER BY s.SatisTarihi;
END
GO

-- Fiyat degisim gecmisi (trg_Urunler_FiyatLog tarafindan doldurulur)
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_FiyatDegisimleri
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.LogID,
           u.UrunAdi,
           l.EskiFiyat,
           l.YeniFiyat,
           l.YeniFiyat - l.EskiFiyat AS Fark,
           l.DegisimTarihi
    FROM dbo.UrunFiyatLog AS l
    INNER JOIN dbo.Urunler AS u ON u.UrunID = l.UrunID
    ORDER BY l.DegisimTarihi DESC, l.LogID DESC;
END
GO

PRINT N'05 - Rapor stored procedure''leri olusturuldu.';
GO
