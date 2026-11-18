<p align="center">
  <img src="docs/banner.svg" alt="Depo Kontrol Merkezi - Stok Yönetim Sistemi" width="100%">
</p>

<p align="center">
  <img src="docs/badges.svg" alt="C# Windows Forms · .NET Framework 4.8 · GDI+ ile özel çizim · harici kütüphane yok">
</p>

<p align="center">
  <b>Ürünleri raflarda gör, stok giriş ve çıkışlarını tek ekrandan yönet.</b><br>
  .NET Programlama - I (BGT331) dersi proje ödevi · C# ve Windows Forms ile geliştirilmiş masaüstü stok yönetim uygulaması
</p>

<p align="center">
  <a href="#ekranlar">Ekranlar</a> ·
  <a href="#özellikler">Özellikler</a> ·
  <a href="#nesne-tabanlı-tasarım">Nesne tabanlı tasarım</a> ·
  <a href="#kurulum-ve-çalıştırma">Kurulum</a> ·
  <a href="#klasör-yapısı">Klasör yapısı</a>
</p>

<p align="center"><img src="docs/divider.svg" alt="" width="100%"></p>

## Ekranlar

<p align="center">
  <img src="docs/screenshots/ana-ekran.png" alt="Ana ekran: özet kartları, kategori dağılımı, raf haritası, stok paneli ve son hareketler" width="100%">
</p>

<p align="center"><i>Ana ekran: her kasa bir ürün, doluluk stok miktarını gösterir. Kritik seviyenin altındaki kasalar uyarı şeridiyle yanıp söner.</i></p>

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/urunler.png" alt="Ürünler ekranı: arama, kategori filtresi, ürün tablosu ve ürün formu"></td>
    <td width="50%"><img src="docs/screenshots/silme-onayi.png" alt="Silme onayı penceresi"></td>
  </tr>
  <tr>
    <td align="center"><b>Ürünler</b><br>Arama, kategori ve kritik stok filtresi; tabloda seviye çubuğu ve durum rozeti</td>
    <td align="center"><b>Silme onayı</b><br>Geri alınamayan işlemlerde arka plan kararır ve onay istenir</td>
  </tr>
</table>

### İşlemler

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/03-urun-eklendi.png" alt="Yeni ürün eklendi"></td>
    <td width="50%"><img src="docs/screenshots/06-arama.png" alt="Ürün arama"></td>
  </tr>
  <tr>
    <td align="center"><b>Ürün ekleme</b><br>Yeni ürün 0 stokla eklenir, başarı bildirimi gösterilir</td>
    <td align="center"><b>Arama</b><br>Ad veya koda göre, Türkçe harf duyarlı arama</td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/08-stok-girisi.png" alt="Stok girişi"></td>
    <td><img src="docs/screenshots/10-yetersiz-stok.png" alt="Yetersiz stok hatası"></td>
  </tr>
  <tr>
    <td align="center"><b>Stok girişi</b><br>Özet kartları, raf haritası ve son hareketler anında güncellenir</td>
    <td align="center"><b>Yetersiz stok</b><br>Mevcut stoktan fazla çıkış engellenir, uygulama kapanmaz</td>
  </tr>
  <tr>
    <td><img src="docs/screenshots/07-kritik-stok.png" alt="Kritik stok görünümü"></td>
    <td><img src="docs/screenshots/11-stok-hareketleri.png" alt="Stok hareketleri"></td>
  </tr>
  <tr>
    <td align="center"><b>Kritik stok</b><br>Kritik seviyenin altındaki ürünler tek tıkla</td>
    <td align="center"><b>Stok hareketleri</b><br>Tüm giriş ve çıkışlar, işlem öncesi ve sonrası stokla</td>
  </tr>
</table>

<table>
  <tr>
    <td width="33%" align="center"><img src="docs/screenshots/04-dogrulama-hatasi.png" alt="Doğrulama hatası" width="240"></td>
    <td width="33%" align="center"><img src="docs/screenshots/05-urun-guncellendi.png" alt="Ürün güncellendi" width="240"></td>
    <td width="34%" valign="middle"><b>Doğrulama ve güncelleme</b><br><br>Geçersiz fiyat girildiğinde kayıt yapılmaz ve form üzerinde açıklayıcı bir hata mesajı gösterilir. Seçilen ürünün bilgileri aynı formdan güncellenir; ürün kodu ve tipi kayıttan sonra değiştirilemez.</td>
  </tr>
</table>

Tüm ekran görüntüleri `docs/screenshots/` klasöründe, açıklamalarıyla birlikte proje raporunda (`docs/Proje_Raporu.pdf`) yer alır.

## Özellikler

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>Ürün yönetimi</h3>
      <ul>
        <li>Ürün ekleme, listeleme, güncelleme ve silme</li>
        <li>Benzersiz ürün kodu; tekrar eden kod reddedilir</li>
        <li>Standart ve son kullanma tarihli ürün tipleri</li>
        <li>Boş alan, geçersiz fiyat ve tarih için anlık doğrulama</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>Stok işlemleri</h3>
      <ul>
        <li>Stok girişi ve stok çıkışı</li>
        <li>İşlemden önce yeni miktarın önizlemesi (ör. <code>6 → 21</code>)</li>
        <li>Mevcut stoktan fazla çıkış engellenir; stok negatife düşmez</li>
        <li>Tüm hareketlerin tarihli geçmişi</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <h3>Arama ve takip</h3>
      <ul>
        <li>Ürün adı veya koduna göre arama (Türkçe harf duyarlı)</li>
        <li>Kategoriye göre filtreleme</li>
        <li>Kritik seviyenin altındaki ürünler için ayrı görünüm</li>
        <li>Menüde güncel kritik ürün sayısı</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>Ana ekran özeti</h3>
      <ul>
        <li>Toplam ürün, toplam stok ve kritik ürün sayısı</li>
        <li>Kategorilere göre stok dağılımı grafiği</li>
        <li>Raf haritası ve son hareketler</li>
        <li>Değerler sabit değildir; her işlemde güncel kayıtlardan hesaplanır</li>
      </ul>
    </td>
  </tr>
</table>

Veriler uygulama çalıştığı sürece bellekte (`List<T>`) tutulur; veritabanı veya dosya kullanılmaz. Uygulama örnek ürünlerle açılır.

## Tasarım

Arayüzde hazır bir tema kütüphanesi kullanılmadı; bütün görünüm standart Windows Forms kontrollerinden türetilen sınıflarla ve GDI+ çizimiyle oluşturuldu.

| Öğe | Nasıl yapıldı |
|---|---|
| Raf haritası | `ShelfMap` kontrolü kasaları kendisi çizer; doluluk animasyonla değişir, kritik kasalar zamanlayıcıyla yanıp söner |
| Özet kartları ve grafik | `KpiCard` sayıları sayarak günceller; `DonutChart` halkayı dönerek açar |
| Tablo | `DataGridView` üzerinde `CellPainting` olayıyla seviye çubuğu ve durum rozeti |
| Butonlar ve girişler | `Button`, `ComboBox`, `CheckBox`, `NumericUpDown` sınıflarından türetilmiş temalı kontroller |
| Bildirim ve onay | İşlem sonuçları köşede kayan bildirimle, silme onayı arka planı karartan pencereyle gösterilir |
| Pencere | Kenarlıksız form; başlık çubuğu, taşıma ve boyutlandırma kodla yazıldı. Yüksek çözünürlüklü ekranlar için ölçekleme desteklenir |

## Nesne tabanlı tasarım

| İlke | Projedeki karşılığı |
|---|---|
| **Kapsülleme** | `Product` alanları `private`; değerler doğrulama yapan property'lerle değişir. `Quantity` dışarıdan atanamaz, yalnızca `AddStock` / `RemoveStock` ile değişir. `InventoryManager` listelerini dışarıya salt okunur verir. |
| **Kalıtım** | `Product` → `StandardProduct`, `PerishableProduct` · `StockTransaction` → `StockInTransaction`, `StockOutTransaction` |
| **Çok biçimlilik** | `GetStatus()` ve `CalculateStockValue()` alt sınıfta `override` edilir. `InventoryManager.ProcessTransaction`, hareketin türünü bilmeden `transaction.Apply(product)` çağırır; giriş artırır, çıkış azaltır. |
| **Soyutlama** | `Product` ve `StockTransaction` abstract sınıflardır. Formlar somut sınıfı değil `IInventoryService` arayüzünü tanır; arama `ISearchable` üzerinden yapılır. |

```mermaid
classDiagram
    direction LR

    class ISearchable {
        <<interface>>
        +Matches(keyword) bool
    }
    class IInventoryService {
        <<interface>>
        +AddProduct(product)
        +UpdateProduct(code, values)
        +DeleteProduct(code)
        +StockIn(code, quantity)
        +StockOut(code, quantity)
        +SearchProducts(keyword, category, onlyCritical)
        +GetSummary() InventorySummary
    }
    class Product {
        <<abstract>>
        -string code
        -int quantity
        +AddStock(amount)
        +RemoveStock(amount)
        +GetStatus() StockStatus
        +CalculateStockValue() decimal
        +GetDetailText() string*
    }
    class StandardProduct
    class PerishableProduct {
        +DateTime ExpiryDate
        +GetStatus() StockStatus
        +CalculateStockValue() decimal
    }
    class StockTransaction {
        <<abstract>>
        +Apply(product)
        #ChangeStock(product)*
    }
    class StockInTransaction
    class StockOutTransaction
    class InventoryManager {
        -List~Product~ products
        -List~StockTransaction~ transactions
        +ProcessTransaction(transaction)
    }

    ISearchable <|.. Product
    ISearchable <|.. StockTransaction
    Product <|-- StandardProduct
    Product <|-- PerishableProduct
    StockTransaction <|-- StockInTransaction
    StockTransaction <|-- StockOutTransaction
    IInventoryService <|.. InventoryManager
    InventoryManager o-- Product
    InventoryManager o-- StockTransaction
    StockTransaction ..> Product : Apply
```

Hata yönetimi için uygulamaya özgü istisnalar kullanılır: `ValidationException`, `DuplicateProductCodeException`, `InsufficientStockException`, `ProductNotFoundException`. Formlar bu hataları `try-catch` ile yakalayıp kullanıcıya anlaşılır bir mesaj gösterir; uygulama kapanmaz. Stok çıkışı kontrolünün Visual Studio hata ayıklayıcısıyla (kesme noktası, Yereller ve İzle pencereleri) incelenmesi raporun 8. bölümünde anlatılmıştır.

## Kurulum ve çalıştırma

### Hazır uygulamayı çalıştırma

Derlenmiş uygulama [`02_Application`](02_Application) klasöründedir. `InventoryManagement.exe` dosyasını `InventoryManagement.exe.config` ile aynı klasörde tutup çift tıklayarak çalıştırabilirsiniz. Windows 10 ve 11'de yüklü gelen .NET Framework 4.8 dışında kurulum gerekmez.

### Kaynak koddan derleme

1. Depoyu bilgisayarınıza indirin veya klonlayın.
2. `InventoryManagement.sln` dosyasını Visual Studio ile açın.
3. **Build > Build Solution** (Ctrl+Shift+B) ile derleyin.
4. **F5** ile çalıştırın.

Gereksinim: Visual Studio'da ".NET masaüstü geliştirme" iş yükü ve .NET Framework 4.8 geliştirici paketi. NuGet paketi veya ek kurulum gerekmez.

| Bileşen | Sürüm |
|---|---|
| Dil | C# |
| Çatı | .NET Framework 4.8 |
| Arayüz | Windows Forms (WinForms) |
| Geliştirme ortamı | Visual Studio |

## Klasör yapısı

```
InventoryManagement.sln
02_Application/           Derlenmiş uygulama (InventoryManagement.exe)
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
docs/
└── screenshots/          Ekran görüntüleri
```

<p align="center"><img src="docs/divider.svg" alt="" width="100%"></p>

## Öğrenci

| | |
|---|---|
| **Ad Soyad** | Muhiddin Talha Yılmaz |
| **Okul No** | 24083002 |
| **Ders** | .NET Programlama - I (BGT331) |
| **Proje raporu** | [docs/Proje_Raporu.pdf](docs/Proje_Raporu.pdf) |
| **GitHub** | https://github.com/muhiddintalha/24083002_MuhiddinTalhaYilmaz_InventoryManagement |
