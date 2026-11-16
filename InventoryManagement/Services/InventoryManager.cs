using System;
using System.Collections.Generic;
using InventoryManagement.Exceptions;
using InventoryManagement.Helpers;
using InventoryManagement.Interfaces;
using InventoryManagement.Models;

namespace InventoryManagement.Services
{
    /// <summary>
    /// Stok yönetiminin iş mantığı. Ürünleri ve stok hareketlerini uygulama çalıştığı sürece
    /// bellekte, List&lt;T&gt; koleksiyonlarında tutar. IInventoryService sözleşmesini uygular.
    /// </summary>
    public class InventoryManager : IInventoryService
    {
        // Koleksiyonlar private'tır; dışarıya yalnızca salt okunur görünümleri verilir (KAPSÜLLEME).
        private readonly List<Product> _products = new List<Product>();
        private readonly List<StockTransaction> _transactions = new List<StockTransaction>();

        /// <summary>Ürün veya stok bilgisi her değiştiğinde tetiklenir.</summary>
        public event EventHandler InventoryChanged;

        // ---------------------------------------------------------------- Ürün yönetimi

        /// <summary>Kayıtlı tüm ürünleri salt okunur liste olarak döner.</summary>
        public IReadOnlyList<Product> GetAllProducts()
        {
            return _products.AsReadOnly();
        }

        /// <summary>Koda göre ürünü döner; bulunamazsa ProductNotFoundException fırlatır.</summary>
        public Product GetProduct(string code)
        {
            Product product = FindProduct(code);

            if (product == null)
            {
                throw new ProductNotFoundException(TextHelper.NormalizeCode(code));
            }

            return product;
        }

        /// <summary>Verilen kodla kayıtlı bir ürün varsa true döner.</summary>
        public bool CodeExists(string code)
        {
            return FindProduct(code) != null;
        }

        /// <summary>Yeni ürün ekler. Ürün kodunun tekrar etmesine izin verilmez.</summary>
        public void AddProduct(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            if (CodeExists(product.Code))
            {
                throw new DuplicateProductCodeException(product.Code);
            }

            _products.Add(product);
            OnInventoryChanged();
        }

        /// <summary>
        /// Seçilen ürünün bilgilerini günceller. Alanlardan biri geçersizse hiçbir değişiklik
        /// kalıcı olmaz: eski değerler geri yüklenir ve hata çağırana iletilir.
        /// </summary>
        public void UpdateProduct(string code, string name, string category, decimal unitPrice, int criticalLevel, DateTime? expiryDate)
        {
            Product product = GetProduct(code);

            string oldName = product.Name;
            string oldCategory = product.Category;
            decimal oldUnitPrice = product.UnitPrice;
            int oldCriticalLevel = product.CriticalLevel;

            try
            {
                product.Name = name;
                product.Category = category;
                product.UnitPrice = unitPrice;
                product.CriticalLevel = criticalLevel;
            }
            catch (ValidationException)
            {
                product.Name = oldName;
                product.Category = oldCategory;
                product.UnitPrice = oldUnitPrice;
                product.CriticalLevel = oldCriticalLevel;
                throw;
            }

            // Son kullanma tarihi yalnızca bu bilgiyi taşıyan ürün türünde güncellenir.
            PerishableProduct perishable = product as PerishableProduct;

            if (perishable != null && expiryDate.HasValue)
            {
                perishable.ExpiryDate = expiryDate.Value;
            }

            OnInventoryChanged();
        }

        /// <summary>Ürün kaydını siler. Geçmiş stok hareketleri listede kalır.</summary>
        public void DeleteProduct(string code)
        {
            Product product = GetProduct(code);
            _products.Remove(product);
            OnInventoryChanged();
        }

        // ---------------------------------------------------------------- Stok işlemleri

        /// <summary>Seçilen ürüne stok girişi yapar ve oluşan hareketi döner.</summary>
        public StockTransaction StockIn(string code, int quantity, string note)
        {
            StockTransaction transaction = new StockInTransaction(code, quantity, note);
            ProcessTransaction(transaction);
            return transaction;
        }

        /// <summary>Seçilen üründen stok çıkışı yapar ve oluşan hareketi döner.</summary>
        public StockTransaction StockOut(string code, int quantity, string note)
        {
            StockTransaction transaction = new StockOutTransaction(code, quantity, note);
            ProcessTransaction(transaction);
            return transaction;
        }

        /// <summary>
        /// Giriş ya da çıkış fark etmeksizin bir stok hareketini işler.
        /// Hareketin türünü bu metot bilmez; doğru davranışı transaction.Apply seçer (ÇOK BİÇİMLİLİK).
        /// Hareket başarısız olursa (ör. yetersiz stok) geçmişe eklenmez.
        /// </summary>
        public void ProcessTransaction(StockTransaction transaction)
        {
            if (transaction == null)
            {
                throw new ArgumentNullException("transaction");
            }

            Product product = GetProduct(transaction.ProductCode);
            transaction.Apply(product);
            _transactions.Add(transaction);
            OnInventoryChanged();
        }

        /// <summary>Tüm stok hareketlerini (eskiden yeniye) salt okunur liste olarak döner.</summary>
        public IReadOnlyList<StockTransaction> GetTransactions()
        {
            return _transactions.AsReadOnly();
        }

        /// <summary>En yeni hareket başta olacak şekilde son hareketleri döner.</summary>
        public List<StockTransaction> GetRecentTransactions(int count)
        {
            List<StockTransaction> sorted = new List<StockTransaction>(_transactions);
            sorted.Sort(CompareByDateDescending);

            if (count < sorted.Count)
            {
                sorted.RemoveRange(count, sorted.Count - count);
            }

            return sorted;
        }

        // ---------------------------------------------------------------- Arama, filtreleme, özet

        /// <summary>
        /// Ürünleri ada/koda göre arar, kategoriye göre süzer ve istenirse
        /// yalnızca kritik seviyenin altındakileri döner.
        /// </summary>
        public List<Product> SearchProducts(string keyword, string category, bool onlyCritical)
        {
            List<Product> result = new List<Product>();
            bool filterByCategory = !string.IsNullOrWhiteSpace(category) && category != ProductCategories.All;

            foreach (Product product in _products)
            {
                if (!product.Matches(keyword))
                {
                    continue;
                }

                if (filterByCategory && !string.Equals(product.Category, category, StringComparison.CurrentCultureIgnoreCase))
                {
                    continue;
                }

                if (onlyCritical && !product.IsBelowCriticalLevel)
                {
                    continue;
                }

                result.Add(product);
            }

            return result;
        }

        /// <summary>Stoku kritik seviyenin altında olan ürünleri döner.</summary>
        public List<Product> GetCriticalProducts()
        {
            return SearchProducts(null, ProductCategories.All, true);
        }

        /// <summary>Hazır kategorileri ve ürünlerde kullanılan diğer kategorileri döner.</summary>
        public List<string> GetCategories()
        {
            List<string> categories = new List<string>(ProductCategories.Defaults);

            foreach (Product product in _products)
            {
                if (!categories.Contains(product.Category))
                {
                    categories.Add(product.Category);
                }
            }

            return categories;
        }

        /// <summary>Ana ekran özetini güncel ürün kayıtlarından hesaplar.</summary>
        public InventorySummary GetSummary()
        {
            return new InventorySummary(_products);
        }

        // ---------------------------------------------------------------- Yardımcı metotlar

        /// <summary>Koda göre ürünü arar; bulamazsa null döner.</summary>
        private Product FindProduct(string code)
        {
            string normalized = TextHelper.NormalizeCode(code);

            foreach (Product product in _products)
            {
                if (product.Code == normalized)
                {
                    return product;
                }
            }

            return null;
        }

        /// <summary>Sıralama ölçütü: tarihi yeni olan önce, aynı tarihte numarası büyük olan önce.</summary>
        private static int CompareByDateDescending(StockTransaction first, StockTransaction second)
        {
            int byDate = second.Date.CompareTo(first.Date);

            if (byDate != 0)
            {
                return byDate;
            }

            return second.Id.CompareTo(first.Id);
        }

        /// <summary>InventoryChanged olayını tetikler.</summary>
        protected virtual void OnInventoryChanged()
        {
            EventHandler handler = InventoryChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
