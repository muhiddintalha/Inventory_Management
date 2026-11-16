using System;

namespace InventoryManagement.Models
{
    /// <summary>
    /// Son kullanma tarihi olan ürün (KALITIM: Product'tan türer).
    /// Temel sınıfa ek olarak tarih bilgisini tutar ve stok durumu ile stok değeri
    /// hesaplarını kendi kurallarına göre ezer (ÇOK BİÇİMLİLİK).
    /// </summary>
    public class PerishableProduct : Product
    {
        /// <summary>Son kullanma tarihine kaç gün kala "yaklaşıyor" uyarısı verileceği.</summary>
        public const int ExpiryWarningDays = 30;

        private DateTime _expiryDate;

        /// <summary>Stoksuz yeni bir son kullanma tarihli ürün oluşturur.</summary>
        public PerishableProduct(string code, string name, string category, decimal unitPrice, int criticalLevel, DateTime expiryDate)
            : this(code, name, category, unitPrice, criticalLevel, 0, expiryDate)
        {
        }

        /// <summary>Başlangıç stokuyla yeni bir son kullanma tarihli ürün oluşturur.</summary>
        public PerishableProduct(string code, string name, string category, decimal unitPrice, int criticalLevel, int initialQuantity, DateTime expiryDate)
            : base(code, name, category, unitPrice, criticalLevel, initialQuantity)
        {
            ExpiryDate = expiryDate;
        }

        /// <summary>Son kullanma tarihi. Saat bilgisi atılır, yalnızca gün tutulur.</summary>
        public DateTime ExpiryDate
        {
            get { return _expiryDate; }
            set { _expiryDate = value.Date; }
        }

        /// <summary>Son kullanma tarihine kalan gün sayısı. Tarih geçmişse negatiftir.</summary>
        public int DaysUntilExpiry
        {
            get { return (_expiryDate - DateTime.Today).Days; }
        }

        /// <summary>Son kullanma tarihi geçmişse true döner.</summary>
        public bool IsExpired
        {
            get { return DaysUntilExpiry < 0; }
        }

        /// <summary>Abstract üyenin bu sınıfa özgü karşılığı.</summary>
        public override string TypeName
        {
            get { return "Son kullanma tarihli"; }
        }

        /// <summary>
        /// Temel sınıfın stok durumu kuralına son kullanma tarihi kurallarını ekler.
        /// Öncelik sırası: tarihi geçmiş, tükenmiş/kritik, tarihi yaklaşıyor, normal.
        /// </summary>
        public override StockStatus GetStatus()
        {
            if (IsExpired)
            {
                return StockStatus.Expired;
            }

            StockStatus quantityStatus = base.GetStatus();

            if (quantityStatus != StockStatus.Normal)
            {
                return quantityStatus;
            }

            if (DaysUntilExpiry <= ExpiryWarningDays)
            {
                return StockStatus.ExpiringSoon;
            }

            return StockStatus.Normal;
        }

        /// <summary>Tarihi geçmiş ürün satılamayacağı için stok değeri sıfır kabul edilir.</summary>
        public override decimal CalculateStockValue()
        {
            if (IsExpired)
            {
                return 0m;
            }

            return base.CalculateStockValue();
        }

        /// <summary>Abstract metodun bu sınıfa özgü karşılığı.</summary>
        public override string GetDetailText()
        {
            string dateText = _expiryDate.ToString("dd.MM.yyyy");

            if (IsExpired)
            {
                return "Son kullanma tarihi geçti (" + dateText + ")";
            }

            return "Son kullanma: " + dateText + " · " + DaysUntilExpiry + " gün kaldı";
        }
    }
}
