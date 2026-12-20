/* =========================================================
   06 - ORNEK VERILER
   Tablolar bossa ornek veri ekler. Satislar eklenirken
   trigger stoklari otomatik dusurur.
   ========================================================= */
USE MagazaOtomasyonDB;
GO

IF EXISTS (SELECT 1 FROM dbo.Kategoriler)
BEGIN
    PRINT N'Ornek veriler zaten var, atlandi.';
    RETURN;
END

EXEC dbo.sp_Kategori_Ekle @KategoriAdi = N'Elektronik';
EXEC dbo.sp_Kategori_Ekle @KategoriAdi = N'Giyim';
EXEC dbo.sp_Kategori_Ekle @KategoriAdi = N'Kırtasiye';
EXEC dbo.sp_Kategori_Ekle @KategoriAdi = N'Ev & Yaşam';

INSERT INTO dbo.Urunler (UrunAdi, KategoriID, Fiyat, Stok)
SELECT v.UrunAdi, k.KategoriID, v.Fiyat, v.Stok
FROM (VALUES
    (N'Kablosuz Kulaklık',     N'Elektronik', 1299.90,  40),
    (N'Akıllı Saat',           N'Elektronik', 3499.00,  25),
    (N'Bluetooth Hoparlör',    N'Elektronik',  899.50,  30),
    (N'Kapüşonlu Sweatshirt',  N'Giyim',       649.90,  60),
    (N'Kot Pantolon',          N'Giyim',       799.00,  45),
    (N'Defter Seti (5''li)',   N'Kırtasiye',   149.90, 150),
    (N'Kalem Seti (12''li)',   N'Kırtasiye',    89.90, 200),
    (N'Kahve Makinesi',        N'Ev & Yaşam', 4299.00,  15),
    (N'Masa Lambası',          N'Ev & Yaşam',  459.00,  35),
    (N'Termos 750 ml',         N'Ev & Yaşam',  349.90,  50)
) AS v (UrunAdi, KategoriAdi, Fiyat, Stok)
INNER JOIN dbo.Kategoriler AS k ON k.KategoriAdi = v.KategoriAdi;

EXEC dbo.sp_Musteri_Ekle N'Ahmet',  N'Yılmaz', N'0532 111 22 33', N'ahmet.yilmaz@example.com';
EXEC dbo.sp_Musteri_Ekle N'Ayşe',   N'Kaya',   N'0533 222 33 44', N'ayse.kaya@example.com';
EXEC dbo.sp_Musteri_Ekle N'Mehmet', N'Demir',  N'0534 333 44 55', N'mehmet.demir@example.com';
EXEC dbo.sp_Musteri_Ekle N'Zeynep', N'Çelik',  N'0535 444 55 66', N'zeynep.celik@example.com';
EXEC dbo.sp_Musteri_Ekle N'Can',    N'Şahin',  N'0536 555 66 77', NULL;
EXEC dbo.sp_Musteri_Ekle N'Elif',   N'Arslan', N'0537 666 77 88', N'elif.arslan@example.com';

-- Satislar: tek INSERT ile cok satir -> trigger set-based calisir
INSERT INTO dbo.Satislar (MusteriID, UrunID, Adet, BirimFiyat, SatisTarihi)
SELECT m.MusteriID, u.UrunID, v.Adet, u.Fiyat, DATEADD(DAY, -v.GunOnce, SYSDATETIME())
FROM (VALUES
    (N'ahmet.yilmaz@example.com', N'Kablosuz Kulaklık',    1, 40),
    (N'ahmet.yilmaz@example.com', N'Defter Seti (5''li)',  3, 35),
    (N'ayse.kaya@example.com',    N'Kalem Seti (12''li)', 10, 30),
    (N'ayse.kaya@example.com',    N'Defter Seti (5''li)',  6, 30),
    (N'ayse.kaya@example.com',    N'Termos 750 ml',        2, 12),
    (N'mehmet.demir@example.com', N'Akıllı Saat',          1, 25),
    (N'mehmet.demir@example.com', N'Kot Pantolon',         2, 20),
    (N'zeynep.celik@example.com', N'Kahve Makinesi',       1, 18),
    (N'zeynep.celik@example.com', N'Masa Lambası',         2, 15),
    (N'zeynep.celik@example.com', N'Kapüşonlu Sweatshirt', 3, 10),
    (N'elif.arslan@example.com',  N'Bluetooth Hoparlör',   1,  8),
    (N'elif.arslan@example.com',  N'Kalem Seti (12''li)',  4,  5),
    (N'ahmet.yilmaz@example.com', N'Kapüşonlu Sweatshirt', 1,  3),
    (N'mehmet.demir@example.com', N'Termos 750 ml',        1,  2)
) AS v (Email, UrunAdi, Adet, GunOnce)
INNER JOIN dbo.Musteriler AS m ON m.Email   = v.Email
INNER JOIN dbo.Urunler    AS u ON u.UrunAdi = v.UrunAdi;

-- Can Sahin'in e-postasi yok, ayri ekleniyor (procedure ile)
DECLARE @CanID  INT = (SELECT MusteriID FROM dbo.Musteriler WHERE Ad = N'Can' AND Soyad = N'Şahin');
DECLARE @KulakID INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunAdi = N'Kablosuz Kulaklık');
EXEC dbo.sp_Satis_Ekle @MusteriID = @CanID, @UrunID = @KulakID, @Adet = 2;

-- Fiyat log trigger'ini ornekle: iki urune zam
UPDATE dbo.Urunler SET Fiyat = 1399.90 WHERE UrunAdi = N'Kablosuz Kulaklık';
UPDATE dbo.Urunler SET Fiyat =   99.90 WHERE UrunAdi = N'Kalem Seti (12''li)';

PRINT N'06 - Ornek veriler eklendi.';
GO
