namespace InventoryManagement.Exceptions
{
    /// <summary>
    /// Verilen koda sahip bir ürün bulunamadığında fırlatılır.
    /// </summary>
    public class ProductNotFoundException : InventoryException
    {
        public ProductNotFoundException(string code)
            : base("Ürün bulunamadı: " + code)
        {
        }
    }
}
