

# 🛒 Mağaza Otomasyonu

**C# Windows Forms ve Microsoft SQL Server ile geliştirilen masaüstü mağaza yönetim uygulaması**

!\[C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge\&logo=csharp\&logoColor=white)
!\[.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)
!\[Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge\&logo=windows\&logoColor=white)
!\[SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge\&logo=microsoftsqlserver\&logoColor=white)



\---

## 📌 Proje hakkında

Mağaza Otomasyonu; kategori, ürün, müşteri ve satış işlemlerini tek bir masaüstü uygulamasından yönetmek için geliştirilmiştir. Uygulama arayüzü C# Windows Forms ile, veri katmanı Microsoft SQL Server ile hazırlanmıştır.

Veritabanı işlemleri uygulama tarafında doğrudan SQL metni çalıştırmak yerine **Stored Procedure** kullanılarak yürütülür.

## ✨ Özellikler

|Modül|Açıklama|
|-|-|
|📂 Kategori yönetimi|Kategori ekleme, listeleme, güncelleme ve silme|
|📦 Ürün yönetimi|Ürün, kategori, fiyat ve stok bilgilerinin yönetimi; ürün arama|
|👤 Müşteri yönetimi|Müşteri ekleme, listeleme, güncelleme ve silme|
|🛒 Satış yönetimi|Satış oluşturma, listeleme, güncelleme ve silme; stok hareketlerinin otomatik uygulanması|
|📊 Raporlar|Ürün, müşteri, kategori cirosu, azalan stok ve tarih aralığı raporları|
|🧾 Fiyat geçmişi|Ürün fiyatı değişikliklerinin log tablosunda tutulması|

## 🧰 Kullanılan teknolojiler

* **C#** ve **.NET 8**
* **Windows Forms**
* **Microsoft SQL Server**
* **SQL Server Management Studio (SSMS)**
* `Microsoft.Data.SqlClient`
* Stored Procedures, Trigger, Index ve Foreign Key ilişkileri

## 🗄️ Veritabanı yapısı

Projede beş temel tablo bulunmaktadır: `Kategoriler`, `Urunler`, `Musteriler`, `Satislar` ve `UrunFiyatLog`.

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : "içerir"
    Urunler ||--o{ Satislar : "satılır"
    Musteriler ||--o{ Satislar : "satın alır"
    Urunler ||--o{ UrunFiyatLog : "fiyat geçmişi"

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
    }
    Satislar {
        int SatisID PK
        int MusteriID FK
        int UrunID FK
        int Adet
        decimal BirimFiyat
        decimal Toplam
    }
    UrunFiyatLog {
        int LogID PK
        int UrunID FK
        decimal EskiFiyat
        decimal YeniFiyat
    }
```

Ayrıntılı tablo ve ilişki açıklamaları: [`docs/ER\_Diyagram.md`](docs/ER_Diyagram.md)

### Veritabanı nesneleri

|Nesne|Adet|Açıklama|
|-|-:|-|
|Tablo|5|Kategori, ürün, müşteri, satış ve fiyat geçmişi|
|CRUD Stored Procedure|17|Ekleme, listeleme, güncelleme ve silme işlemleri|
|Rapor Stored Procedure|7|Özel raporlar|
|Trigger|2|Satışta stok güncelleme ve fiyat değişimini kaydetme|
|Index|8|Sık kullanılan alanlarda arama ve erişimi destekleme|

### Trigger davranışları

* `trg\_Satislar\_StokGuncelle`: Satış ekleme, silme veya güncelleme işlemlerinde stok miktarını günceller. Yeterli stok yoksa işlemi engeller.
* `trg\_Urunler\_FiyatLog`: Ürün fiyatı değiştiğinde eski ve yeni fiyatı `UrunFiyatLog` tablosuna kaydeder.

## 🖼️ Uygulama ekran görüntüleri

Uygulamanın gerçek ekran görüntüleri `docs/screenshots/` klasöründe tutulur. Görseller eklendiğinde bu bölüme ana ekran, ürünler, satışlar ve raporlar ekranları yerleştirilecektir.

> Ekran görüntüsü eklemek için uygulamayı çalıştırın, ilgili form açıkken `Win + Shift + S` ile görüntü alın ve PNG dosyasını `docs/screenshots/` klasörüne kaydedin. Görsel dosyalarını README içinde Markdown ile gösterebilirsiniz.

## 🚀 Kurulum ve çalıştırma

### Gereksinimler

* Windows 10 veya Windows 11
* Visual Studio 2022
* Visual Studio yükleyicisinde **.NET masaüstü geliştirme** iş yükü
* .NET 8 SDK
* Microsoft SQL Server (Express veya Developer sürümü kullanılabilir)
* SQL Server Management Studio (SSMS)

### 1\. Projeyi indirin

GitHub sayfasında **Code → Download ZIP** seçeneğiyle projeyi indirin ve ZIP dosyasını bir klasöre çıkartın. Alternatif olarak GitHub Desktop üzerinden klonlayabilirsiniz.

### 2\. Veritabanını oluşturun

SSMS'i açın, SQL Server örneğinize bağlanın ve `database` klasöründeki dosyaları aşağıdaki sırayla çalıştırın:

1. `01\_Veritabani\_ve\_Tablolar.sql`
2. `02\_Indexler.sql`
3. `03\_Triggerlar.sql`
4. `04\_StoredProcedures\_CRUD.sql`
5. `05\_StoredProcedures\_Raporlar.sql`
6. `06\_OrnekVeriler.sql` *(isteğe bağlı örnek kayıtlar ekler)*

### 3\. SQL Server bağlantısını ayarlayın

`src/MagazaOtomasyonu/App.config` dosyasındaki `Server=` değerini kendi SQL Server kurulumunuza göre düzenleyin.

Örnek bağlantı adresleri:

|SQL Server kurulumu|`Server=` değeri|
|-|-|
|SQL Server Express|`localhost\\SQLEXPRESS`|
|Varsayılan yerel örnek|`localhost` veya `.`|
|LocalDB|`(localdb)\\MSSQLLocalDB`|

Örnek bağlantı satırı:

```xml
<add name="MagazaDB"
     connectionString="Server=localhost;Database=MagazaOtomasyonDB;Trusted\_Connection=True;TrustServerCertificate=True;"
     providerName="Microsoft.Data.SqlClient" />
```

Kendi bilgisayarınıza ait kullanıcı adı, parola veya özel bağlantı bilgilerini herkese açık depoya eklemeyin.

### 4\. Uygulamayı açın

Proje kökündeki `MagazaOtomasyonu.sln` dosyasını Visual Studio ile açın. Gerekli NuGet paketleri geri yüklendikten sonra **F5** tuşuyla çalıştırın.

## 📁 Klasör yapısı

```text
MagazaOtomasyonu/
├── database/
│   ├── 01\_Veritabani\_ve\_Tablolar.sql
│   ├── 02\_Indexler.sql
│   ├── 03\_Triggerlar.sql
│   ├── 04\_StoredProcedures\_CRUD.sql
│   ├── 05\_StoredProcedures\_Raporlar.sql
│   └── 06\_OrnekVeriler.sql
├── docs/
│   ├── ER\_Diyagram.md
│   └── screenshots/
├── src/
│   └── MagazaOtomasyonu/
│       ├── Data/
│       ├── Forms/
│       ├── Helpers/
│       ├── App.config
│       └── MagazaOtomasyonu.csproj
├── .gitignore
├── MagazaOtomasyonu.sln
└── README.md
```

## ℹ️ Notlar

* `bin`, `obj` ve `.vs` gibi Visual Studio tarafından yeniden oluşturulan geçici klasörler Git'e eklenmez.
* SQL scriptleri yukarıdaki sırayla çalıştırılmalıdır.
* Örnek veriler isteğe bağlıdır; gerçek kullanım öncesinde kendi verilerinizi ekleyebilirsiniz.
* Proje Windows masaüstü uygulamasıdır; doğrudan macOS veya Linux üzerinde çalıştırılması hedeflenmemiştir.
---

## 🖼️ Uygulama Ekran Görüntüleri

### Ana Ekran
![Ana Ekran](docs/screenshots/ana-ekran.png)

### Ürünler
![Ürünler](docs/screenshots/urunler.png)

### Müşteriler
![Müşteriler](docs/screenshots/musteriler.png)

### Kategoriler
![Kategoriler](docs/screenshots/kategoriler.png)

### Satışlar
![Satışlar](docs/screenshots/satislar.png)

### Raporlar
![Raporlar](docs/screenshots/raporlar.png)

---

## 🧪 Test Dokümantasyonu

Projenin test senaryoları ve test süreçleri hakkında ayrıntılı bilgiye aşağıdaki dosyadan ulaşabilirsiniz.

[TESTLER.md - Test Dokümantasyonu](docs/TESTLER.md)
