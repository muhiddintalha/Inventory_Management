using System.Collections.Generic;

namespace InventoryManagement.Models
{
    /// <summary>
    /// Ana ekrandaki özet bilgileri taşır. Değerler sabit yazılmaz;
    /// kurucuya verilen güncel ürün listesinden hesaplanır.
    /// </summary>
    public class InventorySummary
    {
        private readonly Dictionary<string, int> _stockByCategory = new Dictionary<string, int>();
        private readonly int _totalProducts;
        private readonly int _totalStock;
        private readonly int _criticalCount;
        private readonly decimal _totalValue;

        public InventorySummary(IEnumerable<Product> products)
        {
            foreach (Product product in products)
            {
                _totalProducts++;
                _totalStock += product.Quantity;

                if (product.IsBelowCriticalLevel)
                {
                    _criticalCount++;
                }

                // Hangi alt sınıfın hesabının çalışacağına çalışma anında karar verilir (ÇOK BİÇİMLİLİK).
                _totalValue += product.CalculateStockValue();

                if (_stockByCategory.ContainsKey(product.Category))
                {
                    _stockByCategory[product.Category] += product.Quantity;
                }
                else
                {
                    _stockByCategory.Add(product.Category, product.Quantity);
                }
            }
        }

        /// <summary>Kayıtlı ürün sayısı.</summary>
        public int TotalProducts
        {
            get { return _totalProducts; }
        }

        /// <summary>Tüm ürünlerin stok miktarları toplamı.</summary>
        public int TotalStock
        {
            get { return _totalStock; }
        }

        /// <summary>Kritik seviyenin altındaki ürün sayısı.</summary>
        public int CriticalCount
        {
            get { return _criticalCount; }
        }

        /// <summary>Eldeki stokun toplam parasal değeri.</summary>
        public decimal TotalValue
        {
            get { return _totalValue; }
        }

        /// <summary>Kategori adına göre toplam stok miktarı (salt okunur).</summary>
        public IReadOnlyDictionary<string, int> StockByCategory
        {
            get { return _stockByCategory; }
        }
    }
}
