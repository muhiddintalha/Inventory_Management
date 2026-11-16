using InventoryManagement.Exceptions;
using InventoryManagement.Helpers;
using InventoryManagement.Interfaces;

namespace InventoryManagement.Models
{
    /// <summary>
    /// Tüm ürün türlerinin ortak temel sınıfı (SOYUTLAMA).
    /// Doğrudan nesnesi oluşturulamaz; StandardProduct ve PerishableProduct bu sınıftan türer (KALITIM).
    /// Alanlar private tutulur ve yalnızca doğrulama yapan property'ler üzerinden değişir (KAPSÜLLEME).
    /// </summary>
    public abstract class Product : ISearchable
    {
        /// <summary>Ürün kodunun alabileceği en fazla karakter sayısı.</summary>
        public const int MaxCodeLength = 15;

        // Alanlara sınıf dışından doğrudan erişilemez.
        private readonly string _code;
        private string _name;
        private string _category;
        private decimal _unitPrice;
        private int _criticalLevel;
        private int _quantity;

        /// <summary>Stoksuz (0 adet) yeni bir ürün oluşturur.</summary>
        protected Product(string code, string name, string category, decimal unitPrice, int criticalLevel)
            : this(code, name, category, unitPrice, criticalLevel, 0)
        {
        }

        /// <summary>Başlangıç stok miktarıyla yeni bir ürün oluşturur.</summary>
        protected Product(string code, string name, string category, decimal unitPrice, int criticalLevel, int initialQuantity)
        {
            _code = ValidateCode(code);

            // Atamalar property'ler üzerinden yapılır; böylece doğrulama kuralları kurucuda da geçerlidir.
            Name = name;
            Category = category;
            UnitPrice = unitPrice;
            CriticalLevel = criticalLevel;

            if (initialQuantity < 0)
            {
                throw new ValidationException("Başlangıç stok miktarı negatif olamaz.");
            }

            _quantity = initialQuantity;
        }

        /// <summary>Benzersiz ürün kodu. Ürün oluşturulduktan sonra değiştirilemez.</summary>
        public string Code
        {
            get { return _code; }
        }

        /// <summary>Ürün adı. Boş bırakılamaz.</summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ValidationException("Ürün adı boş bırakılamaz.");
                }

                _name = value.Trim();
            }
        }

        /// <summary>Ürün kategorisi. Boş bırakılamaz.</summary>
        public string Category
        {
            get { return _category; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ValidationException("Kategori boş bırakılamaz.");
                }

                _category = value.Trim();
            }
        }

        /// <summary>Birim fiyat. Negatif olamaz.</summary>
        public decimal UnitPrice
        {
            get { return _unitPrice; }
            set
            {
                if (value < 0)
                {
                    throw new ValidationException("Birim fiyat negatif olamaz.");
                }

                _unitPrice = value;
            }
        }

        /// <summary>Kritik stok seviyesi. Stok bu değerin altına düşerse ürün "kritik" sayılır.</summary>
        public int CriticalLevel
        {
            get { return _criticalLevel; }
            set
            {
                if (value < 0)
                {
                    throw new ValidationException("Kritik seviye negatif olamaz.");
                }

                _criticalLevel = value;
            }
        }

        /// <summary>
        /// Mevcut stok miktarı. Set erişimcisi yoktur: miktar yalnızca
        /// AddStock ve RemoveStock metotlarıyla, kurallar denetlenerek değişir.
        /// </summary>
        public int Quantity
        {
            get { return _quantity; }
        }

        /// <summary>Stok, kritik seviyenin altındaysa true döner.</summary>
        public bool IsBelowCriticalLevel
        {
            get { return _quantity < _criticalLevel; }
        }

        /// <summary>Ürün tipinin arayüzde gösterilen adı. Her alt sınıf kendi adını vermek zorundadır.</summary>
        public abstract string TypeName { get; }

        /// <summary>Ürün tipine özgü ek bilgi metni. Her alt sınıf kendi metnini üretmek zorundadır.</summary>
        public abstract string GetDetailText();

        /// <summary>
        /// Ürünün stok durumunu hesaplar. Alt sınıflar kendi kurallarını eklemek için
        /// bu metodu ezebilir (ÇOK BİÇİMLİLİK).
        /// </summary>
        public virtual StockStatus GetStatus()
        {
            if (_quantity == 0)
            {
                return StockStatus.OutOfStock;
            }

            if (IsBelowCriticalLevel)
            {
                return StockStatus.Critical;
            }

            return StockStatus.Normal;
        }

        /// <summary>
        /// Eldeki stokun toplam parasal değerini hesaplar. Alt sınıflar ezebilir (ÇOK BİÇİMLİLİK).
        /// </summary>
        public virtual decimal CalculateStockValue()
        {
            return _quantity * _unitPrice;
        }

        /// <summary>Stok girişi: miktarı artırır. Miktar sıfırdan büyük olmalıdır.</summary>
        public void AddStock(int amount)
        {
            EnsurePositive(amount);

            if (amount > int.MaxValue - _quantity)
            {
                throw new ValidationException("Stok miktarı izin verilen üst sınırı aşıyor.");
            }

            _quantity += amount;
        }

        /// <summary>
        /// Stok çıkışı: miktarı azaltır. Mevcut stoktan fazla çıkışa izin verilmez,
        /// böylece stok hiçbir zaman negatife düşmez.
        /// </summary>
        public void RemoveStock(int amount)
        {
            EnsurePositive(amount);

            if (amount > _quantity)
            {
                throw new InsufficientStockException(_code, _quantity, amount);
            }

            _quantity -= amount;
        }

        /// <summary>ISearchable: ürün kodu veya adı aranan metni içeriyorsa true döner.</summary>
        public bool Matches(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return true;
            }

            return TextHelper.CodeContains(_code, keyword)
                || TextHelper.ContainsIgnoreCase(_name, keyword);
        }

        /// <summary>Listelerde ve hata ayıklamada okunabilir bir gösterim sağlar.</summary>
        public override string ToString()
        {
            return _code + " - " + _name;
        }

        /// <summary>Stok işlemlerinde miktarın sıfırdan büyük olduğunu denetler.</summary>
        protected static void EnsurePositive(int amount)
        {
            if (amount <= 0)
            {
                throw new ValidationException("Miktar sıfırdan büyük olmalıdır.");
            }
        }

        /// <summary>Ürün kodunu denetler ve standart biçime (boşluksuz, büyük harf) çevirir.</summary>
        private static string ValidateCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ValidationException("Ürün kodu boş bırakılamaz.");
            }

            string normalized = TextHelper.NormalizeCode(code);

            if (normalized.Length > MaxCodeLength)
            {
                throw new ValidationException("Ürün kodu en fazla " + MaxCodeLength + " karakter olabilir.");
            }

            foreach (char c in normalized)
            {
                if (!char.IsLetterOrDigit(c) && c != '-')
                {
                    throw new ValidationException("Ürün kodu yalnızca harf, rakam ve tire (-) içerebilir.");
                }
            }

            return normalized;
        }
    }
}
