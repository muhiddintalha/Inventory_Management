namespace InventoryManagement.Exceptions
{
    /// <summary>
    /// Mevcut stoktan fazla çıkış yapılmak istendiğinde fırlatılır.
    /// </summary>
    public class InsufficientStockException : InventoryException
    {
        private readonly string _code;
        private readonly int _available;
        private readonly int _requested;

        public InsufficientStockException(string code, int available, int requested)
            : base("Yetersiz stok: " + code + " için mevcut " + available + " adet, "
                   + requested + " adet çıkış yapılamaz.")
        {
            _code = code;
            _available = available;
            _requested = requested;
        }

        /// <summary>Çıkış yapılmak istenen ürünün kodu.</summary>
        public string Code
        {
            get { return _code; }
        }

        /// <summary>İşlem anındaki mevcut stok.</summary>
        public int Available
        {
            get { return _available; }
        }

        /// <summary>Çıkışı istenen miktar.</summary>
        public int Requested
        {
            get { return _requested; }
        }
    }
}
