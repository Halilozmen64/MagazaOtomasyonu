/* =========================================================
   04 - CRUD STORED PROCEDURE'LER
   Uygulama tum ekleme/listeleme/guncelleme/silme islemlerini
   SADECE bu procedure'ler uzerinden yapar.
   ========================================================= */
USE MagazaOtomasyonDB;
GO

/* =================== KATEGORI =================== */

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.KategoriID,
           k.KategoriAdi,
           COUNT(u.UrunID) AS UrunSayisi
    FROM dbo.Kategoriler AS k
    LEFT JOIN dbo.Urunler AS u ON u.KategoriID = k.KategoriID
    GROUP BY k.KategoriID, k.KategoriAdi
    ORDER BY k.KategoriAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Ekle
    @KategoriAdi NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @KategoriAdi = LTRIM(RTRIM(@KategoriAdi));

    IF @KategoriAdi IS NULL OR @KategoriAdi = N''
        THROW 50010, N'Kategori adı boş olamaz.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriAdi = @KategoriAdi)
        THROW 50011, N'Bu isimde bir kategori zaten var.', 1;

    INSERT INTO dbo.Kategoriler (KategoriAdi) VALUES (@KategoriAdi);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Guncelle
    @KategoriID  INT,
    @KategoriAdi NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @KategoriAdi = LTRIM(RTRIM(@KategoriAdi));

    IF @KategoriAdi IS NULL OR @KategoriAdi = N''
        THROW 50010, N'Kategori adı boş olamaz.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriAdi = @KategoriAdi AND KategoriID <> @KategoriID)
        THROW 50011, N'Bu isimde bir kategori zaten var.', 1;

    UPDATE dbo.Kategoriler SET KategoriAdi = @KategoriAdi WHERE KategoriID = @KategoriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kategori_Sil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE KategoriID = @KategoriID)
        THROW 50012, N'Bu kategoriye ait ürünler var. Önce ürünleri silin veya başka kategoriye taşıyın.', 1;

    DELETE FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;
END
GO

/* =================== URUN =================== */

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunID,
           u.UrunAdi,
           u.KategoriID,
           k.KategoriAdi,
           u.Fiyat,
           u.Stok
    FROM dbo.Urunler AS u
    INNER JOIN dbo.Kategoriler AS k ON k.KategoriID = u.KategoriID
    ORDER BY u.UrunAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Ara
    @Aranan NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunID,
           u.UrunAdi,
           u.KategoriID,
           k.KategoriAdi,
           u.Fiyat,
           u.Stok
    FROM dbo.Urunler AS u
    INNER JOIN dbo.Kategoriler AS k ON k.KategoriID = u.KategoriID
    WHERE u.UrunAdi LIKE N'%' + @Aranan + N'%'
       OR k.KategoriAdi LIKE N'%' + @Aranan + N'%'
    ORDER BY u.UrunAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Ekle
    @UrunAdi    NVARCHAR(100),
    @KategoriID INT,
    @Fiyat      DECIMAL(10,2),
    @Stok       INT
AS
BEGIN
    SET NOCOUNT ON;
    SET @UrunAdi = LTRIM(RTRIM(@UrunAdi));

    IF @UrunAdi IS NULL OR @UrunAdi = N''
        THROW 50020, N'Ürün adı boş olamaz.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
        THROW 50021, N'Geçerli bir kategori seçin.', 1;

    INSERT INTO dbo.Urunler (UrunAdi, KategoriID, Fiyat, Stok)
    VALUES (@UrunAdi, @KategoriID, @Fiyat, @Stok);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Guncelle
    @UrunID     INT,
    @UrunAdi    NVARCHAR(100),
    @KategoriID INT,
    @Fiyat      DECIMAL(10,2),
    @Stok       INT
AS
BEGIN
    SET NOCOUNT ON;
    SET @UrunAdi = LTRIM(RTRIM(@UrunAdi));

    IF @UrunAdi IS NULL OR @UrunAdi = N''
        THROW 50020, N'Ürün adı boş olamaz.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
        THROW 50021, N'Geçerli bir kategori seçin.', 1;

    UPDATE dbo.Urunler
    SET UrunAdi    = @UrunAdi,
        KategoriID = @KategoriID,
        Fiyat      = @Fiyat,
        Stok       = @Stok
    WHERE UrunID = @UrunID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Urun_Sil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Satislar WHERE UrunID = @UrunID)
        THROW 50022, N'Bu ürüne ait satış kayıtları var, ürün silinemez.', 1;

    DELETE FROM dbo.Urunler WHERE UrunID = @UrunID;
END
GO

/* =================== MUSTERI =================== */

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.MusteriID,
           m.Ad,
           m.Soyad,
           m.Ad + N' ' + m.Soyad AS AdSoyad,
           m.Telefon,
           m.Email,
           m.KayitTarihi
    FROM dbo.Musteriler AS m
    ORDER BY m.Ad, m.Soyad;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Ekle
    @Ad      NVARCHAR(50),
    @Soyad   NVARCHAR(50),
    @Telefon NVARCHAR(20)  = NULL,
    @Email   NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ad      = LTRIM(RTRIM(@Ad));
    SET @Soyad   = LTRIM(RTRIM(@Soyad));
    SET @Telefon = NULLIF(LTRIM(RTRIM(@Telefon)), N'');
    SET @Email   = NULLIF(LTRIM(RTRIM(@Email)), N'');

    IF @Ad IS NULL OR @Ad = N'' OR @Soyad IS NULL OR @Soyad = N''
        THROW 50030, N'Ad ve soyad boş olamaz.', 1;

    IF @Email IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Email = @Email)
        THROW 50031, N'Bu e-posta adresi başka bir müşteride kayıtlı.', 1;

    INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Email)
    VALUES (@Ad, @Soyad, @Telefon, @Email);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Guncelle
    @MusteriID INT,
    @Ad        NVARCHAR(50),
    @Soyad     NVARCHAR(50),
    @Telefon   NVARCHAR(20)  = NULL,
    @Email     NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Ad      = LTRIM(RTRIM(@Ad));
    SET @Soyad   = LTRIM(RTRIM(@Soyad));
    SET @Telefon = NULLIF(LTRIM(RTRIM(@Telefon)), N'');
    SET @Email   = NULLIF(LTRIM(RTRIM(@Email)), N'');

    IF @Ad IS NULL OR @Ad = N'' OR @Soyad IS NULL OR @Soyad = N''
        THROW 50030, N'Ad ve soyad boş olamaz.', 1;

    IF @Email IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Email = @Email AND MusteriID <> @MusteriID)
        THROW 50031, N'Bu e-posta adresi başka bir müşteride kayıtlı.', 1;

    UPDATE dbo.Musteriler
    SET Ad = @Ad, Soyad = @Soyad, Telefon = @Telefon, Email = @Email
    WHERE MusteriID = @MusteriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Musteri_Sil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Satislar WHERE MusteriID = @MusteriID)
        THROW 50032, N'Bu müşteriye ait satış kayıtları var, müşteri silinemez.', 1;

    DELETE FROM dbo.Musteriler WHERE MusteriID = @MusteriID;
END
GO

/* =================== SATIS =================== */

CREATE OR ALTER PROCEDURE dbo.sp_Satis_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.SatisID,
           s.MusteriID,
           m.Ad + N' ' + m.Soyad AS Musteri,
           s.UrunID,
           u.UrunAdi,
           s.Adet,
           s.BirimFiyat,
           s.Toplam,
           s.SatisTarihi
    FROM dbo.Satislar AS s
    INNER JOIN dbo.Musteriler AS m ON m.MusteriID = s.MusteriID
    INNER JOIN dbo.Urunler    AS u ON u.UrunID    = s.UrunID
    ORDER BY s.SatisTarihi DESC, s.SatisID DESC;
END
GO

-- Stok dusurme isini trigger yapar (trg_Satislar_StokGuncelle)
CREATE OR ALTER PROCEDURE dbo.sp_Satis_Ekle
    @MusteriID INT,
    @UrunID    INT,
    @Adet      INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Adet IS NULL OR @Adet <= 0
        THROW 50040, N'Adet 0''dan büyük olmalı.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID)
        THROW 50041, N'Geçerli bir müşteri seçin.', 1;

    DECLARE @Fiyat DECIMAL(10,2) = (SELECT Fiyat FROM dbo.Urunler WHERE UrunID = @UrunID);
    IF @Fiyat IS NULL
        THROW 50042, N'Geçerli bir ürün seçin.', 1;

    INSERT INTO dbo.Satislar (MusteriID, UrunID, Adet, BirimFiyat)
    VALUES (@MusteriID, @UrunID, @Adet, @Fiyat);
END
GO

-- Urun degismediyse satis anindaki birim fiyat korunur
CREATE OR ALTER PROCEDURE dbo.sp_Satis_Guncelle
    @SatisID   INT,
    @MusteriID INT,
    @UrunID    INT,
    @Adet      INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Adet IS NULL OR @Adet <= 0
        THROW 50040, N'Adet 0''dan büyük olmalı.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID)
        THROW 50041, N'Geçerli bir müşteri seçin.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
        THROW 50042, N'Geçerli bir ürün seçin.', 1;

    UPDATE s
    SET s.MusteriID  = @MusteriID,
        s.UrunID     = @UrunID,
        s.Adet       = @Adet,
        s.BirimFiyat = CASE WHEN s.UrunID = @UrunID THEN s.BirimFiyat ELSE u.Fiyat END
    FROM dbo.Satislar AS s
    INNER JOIN dbo.Urunler AS u ON u.UrunID = @UrunID
    WHERE s.SatisID = @SatisID;
END
GO

-- Silinen satisin adedi trigger ile stoga geri eklenir
CREATE OR ALTER PROCEDURE dbo.sp_Satis_Sil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Satislar WHERE SatisID = @SatisID;
END
GO

PRINT N'04 - CRUD stored procedure''ler olusturuldu.';
GO
