using System;
using InventoryManagement.Exceptions;
using InventoryManagement.Helpers;
using InventoryManagement.Interfaces;

namespace InventoryManagement.Models
{
    /// <summary>
    /// Stok giriş ve çıkış hareketlerinin ortak temel sınıfı (SOYUTLAMA).
    /// Ortak akış Apply metodundadır; stokun nasıl değişeceğini alt sınıflar belirler.
    /// </summary>
    public abstract class StockTransaction : ISearchable
    {
        // Her harekete sırayla benzersiz numara vermek için sınıf düzeyinde sayaç.
        private static int _nextId = 1;

        private readonly int _id;
        private readonly string _productCode;
        private readonly int _quantity;
        private readonly DateTime _date;
        private readonly string _note;
        private string _productName = string.Empty;
        private int _quantityBefore;
        private int _quantityAfter;
        private bool _isApplied;

        /// <summary>Tarihi "şu an" olan yeni bir hareket oluşturur.</summary>
        protected StockTransaction(string productCode, int quantity, string note)
            : this(productCode, quantity, note, DateTime.Now)
        {
        }

        /// <summary>Tarihi belirtilen yeni bir hareket oluşturur.</summary>
        protected StockTransaction(string productCode, int quantity, string note, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(productCode))
            {
                throw new ValidationException("Stok işlemi için bir ürün seçilmelidir.");
            }

            if (quantity <= 0)
            {
                throw new ValidationException("Miktar sıfırdan büyük olmalıdır.");
            }

            _id = _nextId++;
            _productCode = TextHelper.NormalizeCode(productCode);
            _quantity = quantity;
            _note = note == null ? string.Empty : note.Trim();
            _date = date;
        }

        /// <summary>Hareket numarası.</summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>Hareketin ait olduğu ürünün kodu.</summary>
        public string ProductCode
        {
            get { return _productCode; }
        }

        /// <summary>Ürünün işlem anındaki adı. Ürün sonradan silinse bile geçmişte görünür.</summary>
        public string ProductName
        {
            get { return _productName; }
        }

        /// <summary>İşlem miktarı (her zaman pozitif).</summary>
        public int Quantity
        {
            get { return _quantity; }
        }

        /// <summary>İşlem tarihi ve saati.</summary>
        public DateTime Date
        {
            get { return _date; }
        }

        /// <summary>İsteğe bağlı açıklama.</summary>
        public string Note
        {
            get { return _note; }
        }

        /// <summary>İşlemden önceki stok miktarı.</summary>
        public int QuantityBefore
        {
            get { return _quantityBefore; }
        }

        /// <summary>İşlemden sonraki stok miktarı.</summary>
        public int QuantityAfter
        {
            get { return _quantityAfter; }
        }

        /// <summary>Hareket stoka uygulandıysa true döner.</summary>
        public bool IsApplied
        {
            get { return _isApplied; }
        }

        /// <summary>Hareket türünün arayüzde gösterilen adı.</summary>
        public abstract string TypeName { get; }

        /// <summary>Stoka etkisi: girişte pozitif, çıkışta negatif.</summary>
        public abstract int SignedQuantity { get; }

        /// <summary>Ürünün stokunu değiştirir. Her alt sınıf kendi yönünü uygular.</summary>
        protected abstract void ChangeStock(Product product);

        /// <summary>
        /// Hareketi ürüne uygular. Akış tüm hareket türleri için aynıdır;
        /// yalnızca ChangeStock adımı alt sınıfa göre farklı çalışır (ÇOK BİÇİMLİLİK).
        /// </summary>
        public void Apply(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException("product");
            }

            if (_isApplied)
            {
                throw new InvalidOperationException("Bu stok hareketi daha önce uygulanmış.");
            }

            if (product.Code != _productCode)
            {
                throw new ValidationException("Stok hareketi farklı bir ürüne uygulanamaz.");
            }

            _quantityBefore = product.Quantity;
            ChangeStock(product);
            _quantityAfter = product.Quantity;
            _productName = product.Name;
            _isApplied = true;
        }

        /// <summary>Kullanıcıya gösterilecek kısa işlem özeti.</summary>
        public virtual string GetSummary()
        {
            string sign = SignedQuantity >= 0 ? "+" : "-";
            return _productName + ": " + sign + _quantity + " adet · " + TypeName
                + " (" + _quantityBefore + " → " + _quantityAfter + ")";
        }

        /// <summary>ISearchable: ürün kodu, ürün adı veya hareket türü aranan metni içeriyorsa true döner.</summary>
        public bool Matches(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return true;
            }

            return TextHelper.CodeContains(_productCode, keyword)
                || TextHelper.ContainsIgnoreCase(_productName, keyword)
                || TextHelper.ContainsIgnoreCase(TypeName, keyword);
        }

        public override string ToString()
        {
            return "#" + _id + " " + GetSummary();
        }
    }
}
