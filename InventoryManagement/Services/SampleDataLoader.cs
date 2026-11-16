using System;
using InventoryManagement.Interfaces;
using InventoryManagement.Models;

namespace InventoryManagement.Services
{
    /// <summary>
    /// Uygulama açıldığında belleğe örnek ürünler ve birkaç stok hareketi yükler.
    /// Veriler kalıcı değildir; uygulama kapanınca silinir.
    /// </summary>
    public static class SampleDataLoader
    {
        public static void Load(IInventoryService service)
        {
            DateTime today = DateTime.Today;

            // Elektronik
            service.AddProduct(new StandardProduct("ELK-001", "Kablosuz Mouse", "Elektronik", 349.90m, 15, 42));
            service.AddProduct(new StandardProduct("ELK-002", "Mekanik Klavye", "Elektronik", 1299.00m, 10, 18));
            service.AddProduct(new StandardProduct("ELK-003", "USB-C Kablo 1m", "Elektronik", 129.50m, 40, 100));
            service.AddProduct(new StandardProduct("ELK-004", "27\" Monitör", "Elektronik", 6499.00m, 8, 10));
            service.AddProduct(new StandardProduct("ELK-005", "Webcam 1080p", "Elektronik", 899.00m, 10, 23));
            service.AddProduct(new StandardProduct("ELK-006", "Powerbank 20000mAh", "Elektronik", 749.00m, 12, 31));

            // Kırtasiye
            service.AddProduct(new StandardProduct("KRT-001", "A4 Fotokopi Kağıdı", "Kırtasiye", 189.00m, 60, 140));
            service.AddProduct(new StandardProduct("KRT-002", "Tükenmez Kalem (12 adet)", "Kırtasiye", 96.00m, 80, 310));
            service.AddProduct(new StandardProduct("KRT-003", "Zımba Makinesi", "Kırtasiye", 145.00m, 15, 12));
            service.AddProduct(new StandardProduct("KRT-004", "Spiralli Defter A4", "Kırtasiye", 74.50m, 50, 185));
            service.AddProduct(new StandardProduct("KRT-005", "Koli Bandı", "Kırtasiye", 38.00m, 100, 420));

            // Gıda: son kullanma tarihli ürünler
            service.AddProduct(new PerishableProduct("GDA-001", "Filtre Kahve 500g", "Gıda", 289.00m, 20, 64, today.AddDays(240)));
            service.AddProduct(new PerishableProduct("GDA-002", "Siyah Çay 1kg", "Gıda", 245.00m, 25, 88, today.AddDays(400)));
            service.AddProduct(new PerishableProduct("GDA-003", "Bisküvi (koli)", "Gıda", 410.00m, 12, 9, today.AddDays(75)));
            service.AddProduct(new PerishableProduct("GDA-004", "Su 0,5L (24 adet)", "Gıda", 119.00m, 80, 350, today.AddDays(18)));
            service.AddProduct(new PerishableProduct("GDA-005", "Küp Şeker 1kg", "Gıda", 79.00m, 30, 140, today.AddDays(600)));

            // Temizlik
            service.AddProduct(new StandardProduct("TMZ-001", "Yüzey Temizleyici 5L", "Temizlik", 215.00m, 15, 46));
            service.AddProduct(new StandardProduct("TMZ-002", "Kağıt Havlu (12 adet)", "Temizlik", 268.00m, 20, 72));
            service.AddProduct(new StandardProduct("TMZ-003", "Sıvı Sabun 4L", "Temizlik", 189.00m, 10, 17));
            service.AddProduct(new StandardProduct("TMZ-004", "Çöp Torbası (rulo)", "Temizlik", 42.00m, 60, 260));

            // Hırdavat
            service.AddProduct(new StandardProduct("HRD-001", "Akülü Matkap", "Hırdavat", 2899.00m, 5, 14));
            service.AddProduct(new StandardProduct("HRD-002", "Vida Seti 500 parça", "Hırdavat", 349.00m, 15, 58));
            service.AddProduct(new StandardProduct("HRD-003", "Şerit Metre 5m", "Hırdavat", 119.00m, 25, 96));
            service.AddProduct(new StandardProduct("HRD-004", "İş Eldiveni (çift)", "Hırdavat", 65.00m, 50, 205));

            // Hareket geçmişi boş görünmesin diye birkaç örnek giriş ve çıkış.
            DateTime now = DateTime.Now;
            service.ProcessTransaction(new StockInTransaction("KRT-001", 100, "Tedarikçi teslimatı", now.AddHours(-6)));
            service.ProcessTransaction(new StockOutTransaction("TMZ-003", 12, "Şube sevkiyatı", now.AddHours(-4)));
            service.ProcessTransaction(new StockOutTransaction("ELK-004", 4, "Müşteri siparişi", now.AddHours(-2)));
            service.ProcessTransaction(new StockInTransaction("ELK-003", 60, "Tedarikçi teslimatı", now.AddMinutes(-40)));
        }
    }
}
