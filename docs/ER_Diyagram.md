# ER Diyagramı — MagazaOtomasyonDB

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : "içerir"
    Urunler     ||--o{ Satislar : "satılır"
    Musteriler  ||--o{ Satislar : "satın alır"
    Urunler     ||--o{ UrunFiyatLog : "fiyat geçmişi"

    Kategoriler {
        int KategoriID PK
        nvarchar KategoriAdi UK
    }
    Urunler {
        int UrunID PK
        nvarchar UrunAdi
        int KategoriID FK
        decimal Fiyat
        int Stok
    }
    Musteriler {
        int MusteriID PK
        nvarchar Ad
        nvarchar Soyad
        nvarchar Telefon
        nvarchar Email UK
        datetime2 KayitTarihi
    }
    Satislar {
        int SatisID PK
        int MusteriID FK
        int UrunID FK
        int Adet
        decimal BirimFiyat
        datetime2 SatisTarihi
        decimal Toplam "computed"
    }
    UrunFiyatLog {
        int LogID PK
        int UrunID FK
        decimal EskiFiyat
        decimal YeniFiyat
        datetime2 DegisimTarihi
    }
```

## İlişkiler

| Ana tablo   | Bağlı tablo  | Tür   | Foreign Key              | Açıklama |
|-------------|--------------|-------|--------------------------|----------|
| Kategoriler | Urunler      | 1 – N | `FK_Urunler_Kategoriler` | Her ürün bir kategoriye aittir |
| Musteriler  | Satislar     | 1 – N | `FK_Satislar_Musteriler` | Bir müşterinin birden çok satışı olabilir |
| Urunler     | Satislar     | 1 – N | `FK_Satislar_Urunler`    | Bir ürün birçok satışta yer alabilir |
| Urunler     | UrunFiyatLog | 1 – N | `FK_UrunFiyatLog_Urunler` (ON DELETE CASCADE) | Fiyat değişimleri trigger ile loglanır |

`Satislar` tablosu, `Musteriler` ile `Urunler` arasındaki **N – N** ilişkiyi çözen ara tablodur.

> SSMS'te görsel diyagram için: **MagazaOtomasyonDB → Database Diagrams → New Database Diagram** → tüm tabloları ekleyin, ekran görüntüsünü `docs/screenshots/diyagram.png` olarak kaydedin.
