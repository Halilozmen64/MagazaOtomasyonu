/* =========================================================
   01 - VERITABANI VE TABLOLAR
   Magaza Otomasyonu - MSSQL
   Bu script tablolari SIFIRDAN olusturur (eski tablolar silinir).
   ========================================================= */

IF DB_ID(N'MagazaOtomasyonDB') IS NULL
    CREATE DATABASE MagazaOtomasyonDB;
GO

USE MagazaOtomasyonDB;
GO

-- Tekrar calistirilabilsin diye: once bagimli tablolar silinir
IF OBJECT_ID(N'dbo.Satislar', N'U')      IS NOT NULL DROP TABLE dbo.Satislar;
IF OBJECT_ID(N'dbo.UrunFiyatLog', N'U')  IS NOT NULL DROP TABLE dbo.UrunFiyatLog;
IF OBJECT_ID(N'dbo.Urunler', N'U')       IS NOT NULL DROP TABLE dbo.Urunler;
IF OBJECT_ID(N'dbo.Musteriler', N'U')    IS NOT NULL DROP TABLE dbo.Musteriler;
IF OBJECT_ID(N'dbo.Kategoriler', N'U')   IS NOT NULL DROP TABLE dbo.Kategoriler;
GO

/* ---------- KATEGORILER ---------- */
CREATE TABLE dbo.Kategoriler
(
    KategoriID   INT IDENTITY(1,1) NOT NULL,
    KategoriAdi  NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_Kategoriler      PRIMARY KEY (KategoriID),
    CONSTRAINT UQ_Kategoriler_Adi  UNIQUE (KategoriAdi)
);
GO

/* ---------- URUNLER (Kategoriler 1 - N Urunler) ---------- */
CREATE TABLE dbo.Urunler
(
    UrunID      INT IDENTITY(1,1) NOT NULL,
    UrunAdi     NVARCHAR(100)     NOT NULL,
    KategoriID  INT               NOT NULL,
    Fiyat       DECIMAL(10,2)     NOT NULL,
    Stok        INT               NOT NULL CONSTRAINT DF_Urunler_Stok DEFAULT (0),
    CONSTRAINT PK_Urunler            PRIMARY KEY (UrunID),
    CONSTRAINT FK_Urunler_Kategoriler FOREIGN KEY (KategoriID) REFERENCES dbo.Kategoriler (KategoriID),
    CONSTRAINT CK_Urunler_Fiyat      CHECK (Fiyat >= 0),
    CONSTRAINT CK_Urunler_Stok       CHECK (Stok >= 0)
);
GO

/* ---------- MUSTERILER ---------- */
CREATE TABLE dbo.Musteriler
(
    MusteriID    INT IDENTITY(1,1) NOT NULL,
    Ad           NVARCHAR(50)      NOT NULL,
    Soyad        NVARCHAR(50)      NOT NULL,
    Telefon      NVARCHAR(20)      NULL,
    Email        NVARCHAR(100)     NULL,
    KayitTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_Musteriler_KayitTarihi DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Musteriler PRIMARY KEY (MusteriID)
);
GO

/* ---------- SATISLAR (Musteriler 1 - N Satislar, Urunler 1 - N Satislar) ---------- */
CREATE TABLE dbo.Satislar
(
    SatisID      INT IDENTITY(1,1) NOT NULL,
    MusteriID    INT               NOT NULL,
    UrunID       INT               NOT NULL,
    Adet         INT               NOT NULL,
    BirimFiyat   DECIMAL(10,2)     NOT NULL,
    SatisTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_Satislar_SatisTarihi DEFAULT (SYSDATETIME()),
    Toplam       AS (CAST(Adet * BirimFiyat AS DECIMAL(12,2))) PERSISTED,
    CONSTRAINT PK_Satislar            PRIMARY KEY (SatisID),
    CONSTRAINT FK_Satislar_Musteriler FOREIGN KEY (MusteriID) REFERENCES dbo.Musteriler (MusteriID),
    CONSTRAINT FK_Satislar_Urunler    FOREIGN KEY (UrunID)    REFERENCES dbo.Urunler (UrunID),
    CONSTRAINT CK_Satislar_Adet       CHECK (Adet > 0)
);
GO

/* ---------- URUN FIYAT LOG (trigger tarafindan doldurulur) ---------- */
CREATE TABLE dbo.UrunFiyatLog
(
    LogID          INT IDENTITY(1,1) NOT NULL,
    UrunID         INT               NOT NULL,
    EskiFiyat      DECIMAL(10,2)     NOT NULL,
    YeniFiyat      DECIMAL(10,2)     NOT NULL,
    DegisimTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_UrunFiyatLog_Tarih DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_UrunFiyatLog         PRIMARY KEY (LogID),
    CONSTRAINT FK_UrunFiyatLog_Urunler FOREIGN KEY (UrunID) REFERENCES dbo.Urunler (UrunID) ON DELETE CASCADE
);
GO

PRINT N'01 - Tablolar olusturuldu.';
GO
