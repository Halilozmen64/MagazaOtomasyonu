/* =========================================================
   02 - INDEXLER
   Sik kullanilan arama / JOIN / siralama kolonlari icin.
   ========================================================= */
USE MagazaOtomasyonDB;
GO

-- Urunler: kategoriye gore JOIN ve filtre
CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID
    ON dbo.Urunler (KategoriID);

-- Urunler: "en pahali urun" raporu icin fiyata gore azalan siralama
CREATE NONCLUSTERED INDEX IX_Urunler_Fiyat
    ON dbo.Urunler (Fiyat DESC)
    INCLUDE (UrunAdi, Stok);

-- Urunler: urun adina gore arama
CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi
    ON dbo.Urunler (UrunAdi);

-- Musteriler: soyad + ad ile arama / siralama
CREATE NONCLUSTERED INDEX IX_Musteriler_SoyadAd
    ON dbo.Musteriler (Soyad, Ad);

-- Musteriler: e-posta tekrar edemez (bos olanlar haric) -> filtreli UNIQUE index
CREATE UNIQUE NONCLUSTERED INDEX UX_Musteriler_Email
    ON dbo.Musteriler (Email)
    WHERE Email IS NOT NULL;

-- Satislar: "en cok urun alan musteri" raporu (MusteriID'ye gore SUM(Adet))
CREATE NONCLUSTERED INDEX IX_Satislar_MusteriID
    ON dbo.Satislar (MusteriID)
    INCLUDE (Adet);

-- Satislar: urun bazli satis raporlari
CREATE NONCLUSTERED INDEX IX_Satislar_UrunID
    ON dbo.Satislar (UrunID)
    INCLUDE (Adet, BirimFiyat);

-- Satislar: tarih araligi raporu
CREATE NONCLUSTERED INDEX IX_Satislar_SatisTarihi
    ON dbo.Satislar (SatisTarihi);
GO

PRINT N'02 - Indexler olusturuldu.';
GO
