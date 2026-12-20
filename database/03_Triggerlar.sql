/* =========================================================
   03 - TRIGGERLAR
   ========================================================= */
USE MagazaOtomasyonDB;
GO

/* ---------------------------------------------------------
   trg_Satislar_StokGuncelle
   Satis eklenince stok duser, silinince geri gelir,
   guncellenince aradaki fark kadar stok degisir.
   Stok yetmezse islem iptal edilir (THROW -> transaction geri alinir).
   Cok satirli INSERT/UPDATE/DELETE'i de dogru isler (set-based).
   --------------------------------------------------------- */
CREATE OR ALTER TRIGGER dbo.trg_Satislar_StokGuncelle
ON dbo.Satislar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
        RETURN;

    -- Urun bazinda net stok degisimi: inserted -> stoktan dus, deleted -> stoga ekle
    DECLARE @Degisim TABLE (UrunID INT PRIMARY KEY, Miktar INT NOT NULL);

    INSERT INTO @Degisim (UrunID, Miktar)
    SELECT x.UrunID, SUM(x.Miktar)
    FROM (
        SELECT UrunID, -Adet AS Miktar FROM inserted
        UNION ALL
        SELECT UrunID,  Adet AS Miktar FROM deleted
    ) AS x
    GROUP BY x.UrunID;

    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler AS u
        INNER JOIN @Degisim AS d ON d.UrunID = u.UrunID
        WHERE u.Stok + d.Miktar < 0
    )
    BEGIN
        ;THROW 50001, N'Yetersiz stok! Satış adedi mevcut stoktan fazla olamaz.', 1;
    END

    UPDATE u
    SET u.Stok = u.Stok + d.Miktar
    FROM dbo.Urunler AS u
    INNER JOIN @Degisim AS d ON d.UrunID = u.UrunID
    WHERE d.Miktar <> 0;
END
GO

/* ---------------------------------------------------------
   trg_Urunler_FiyatLog
   Bir urunun fiyati degistiginde eski/yeni fiyati loglar.
   --------------------------------------------------------- */
CREATE OR ALTER TRIGGER dbo.trg_Urunler_FiyatLog
ON dbo.Urunler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(Fiyat)
        RETURN;

    INSERT INTO dbo.UrunFiyatLog (UrunID, EskiFiyat, YeniFiyat)
    SELECT i.UrunID, d.Fiyat, i.Fiyat
    FROM inserted AS i
    INNER JOIN deleted AS d ON d.UrunID = i.UrunID
    WHERE i.Fiyat <> d.Fiyat;
END
GO

PRINT N'03 - Triggerlar olusturuldu.';
GO
