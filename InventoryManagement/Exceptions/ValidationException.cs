namespace InventoryManagement.Exceptions
{
    /// <summary>
    /// Geçersiz kullanıcı girdisinde (boş alan, negatif fiyat, sıfır miktar vb.) fırlatılır.
    /// </summary>
    public class ValidationException : InventoryException
    {
        public ValidationException(string message)
            : base(message)
        {
        }
    }
}
