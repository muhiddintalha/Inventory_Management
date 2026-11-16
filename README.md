# Stok Yönetim Sistemi (Inventory Management System)

.NET Programlama - I (BGT331 / BST301) dersi proje ödevi. C# ve Windows Forms ile geliştirilen, ürün kayıtlarını ve stok giriş/çıkışlarını yöneten bir masaüstü uygulamasıdır.

## Amaç ve temel özellikler

- Ürün ekleme, listeleme, güncelleme ve silme (ürün kodu benzersizdir)
- Stok girişi ve stok çıkışı; mevcut stoktan fazla çıkışa izin verilmez
- Ürün adına/koduna göre arama, kategoriye göre filtreleme
- Kritik stok seviyesinin altındaki ürünlerin ayrıca görüntülenmesi
- Ana ekranda güncel kayıtlardan hesaplanan özet: toplam ürün, toplam stok, kritik ürün sayısı
- Stok hareketleri geçmişi: yapılan tüm giriş ve çıkışların listesi
- Veriler uygulama çalıştığı sürece bellekte (`List<T>`) tutulur; veritabanı veya dosya kullanılmaz

## Arayüz

Arayüz, harici bir kütüphane kullanılmadan GDI+ ile çizilen özel kontrollerden oluşur:

- **Raf haritası:** her ürün bir kasa olarak gösterilir, doluluk stok miktarını yansıtır; kritik seviyenin altındaki kasalar uyarı şeridiyle yanıp söner
- **Özet kartları ve halka grafik:** değerler güncel kayıtlardan hesaplanır ve animasyonla güncellenir
- **Stok paneli:** işlem öncesinde yeni stok miktarını önizler; hatalı işlemde uyarı verir
- **Bildirimler ve onay pencereleri:** işlem sonuçları ekranın köşesinde, silme onayı temaya uygun pencerede gösterilir

## Kullanılan teknoloji ve geliştirme ortamı

| Bileşen | Sürüm |
|---|---|
| Dil | C# |
| Çatı | .NET Framework 4.8 |
| Arayüz | Windows Forms (WinForms) |
| Geliştirme ortamı | Visual Studio 2022 |

Harici kütüphane veya NuGet paketi kullanılmamıştır.

## Projeyi açma ve çalıştırma

1. Depoyu bilgisayarınıza indirin veya klonlayın.
2. `InventoryManagement.sln` dosyasını Visual Studio ile açın.
3. Üst menüden **Build > Build Solution** (Ctrl+Shift+B) ile derleyin.
4. **F5** ile çalıştırın. Uygulama örnek ürünlerle açılır.

Gereksinim: Visual Studio'da ".NET masaüstü geliştirme" iş yükü ve .NET Framework 4.8 geliştirici paketi.

## Klasör yapısı

```
InventoryManagement.sln
InventoryManagement/
├── Program.cs            Uygulamanın giriş noktası
├── Models/               Ürün ve stok hareketi sınıfları
├── Interfaces/           IInventoryService, ISearchable
├── Services/             InventoryManager (iş mantığı), InputValidator, SampleDataLoader
├── Exceptions/           Uygulamaya özgü hata sınıfları
├── Helpers/              Metin ve biçimlendirme yardımcıları
├── Forms/                MainForm (ana pencere), ThemedDialog (mesaj ve onay penceresi)
└── UI/
    ├── AppTheme.cs       Renkler, yazı tipleri, ekran ölçeği
    ├── Gfx.cs            Ortak çizim yardımcıları
    ├── Animator.cs       Animasyon sürücüsü
    ├── Controls/         Özel kontroller (buton, tablo, raf haritası, grafik, bildirim ...)
    └── Pages/            Ekranlar (ana ekran, ürünler, stok hareketleri) ve paneller
```

## Nesne tabanlı tasarım

| İlke | Projedeki karşılığı |
|---|---|
| Kapsülleme | `Product` alanları `private`; değerler doğrulama yapan property'lerle değişir. `Quantity` dışarıdan atanamaz, yalnızca `AddStock` / `RemoveStock` ile değişir. |
| Kalıtım | `Product` → `StandardProduct`, `PerishableProduct`; `StockTransaction` → `StockInTransaction`, `StockOutTransaction` |
| Çok biçimlilik | `GetStatus()`, `CalculateStockValue()`, `GetDetailText()` ve `ChangeStock()` alt sınıflarda `override` edilir; `InventoryManager.ProcessTransaction` hareketin türünü bilmeden `Apply` çağırır. |
| Soyutlama | `Product` ve `StockTransaction` abstract sınıflardır; `IInventoryService` ve `ISearchable` arayüzleri kullanılır. |

## Ekran görüntüleri

Ekran görüntüleri `docs/screenshots/` klasöründe ve proje raporunda yer alacaktır.

## Öğrenci

- **Ad Soyad:** Muhiddin Talha Yılmaz
- **Okul No:** 24083002
- **Ders:** .NET Programlama - I (BGT331)
