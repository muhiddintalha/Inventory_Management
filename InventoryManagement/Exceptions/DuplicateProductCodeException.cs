namespace InventoryManagement.Exceptions
{
    /// <summary>
    /// Kayıtlı bir ürün koduyla ikinci bir ürün eklenmek istendiğinde fırlatılır.
    /// </summary>
    public class DuplicateProductCodeException : InventoryException
    {
        private readonly string _code;

        public DuplicateProductCodeException(string code)
            : base("Bu ürün kodu zaten kayıtlı: " + code)
        {
            _code = code;
        }

        /// <summary>Tekrar eden ürün kodu.</summary>
        public string Code
        {
            get { return _code; }
        }
    }
}
