namespace InventoryManagement.Models
{
    /// <summary>
    /// Son kullanma tarihi takibi gerektirmeyen sıradan ürün (KALITIM: Product'tan türer).
    /// </summary>
    public class StandardProduct : Product
    {
        /// <summary>Stoksuz yeni bir standart ürün oluşturur.</summary>
        public StandardProduct(string code, string name, string category, decimal unitPrice, int criticalLevel)
            : base(code, name, category, unitPrice, criticalLevel)
        {
        }

        /// <summary>Başlangıç stokuyla yeni bir standart ürün oluşturur.</summary>
        public StandardProduct(string code, string name, string category, decimal unitPrice, int criticalLevel, int initialQuantity)
            : base(code, name, category, unitPrice, criticalLevel, initialQuantity)
        {
        }

        /// <summary>Abstract üyenin bu sınıfa özgü karşılığı.</summary>
        public override string TypeName
        {
            get { return "Standart"; }
        }

        /// <summary>Abstract metodun bu sınıfa özgü karşılığı.</summary>
        public override string GetDetailText()
        {
            return "Son kullanma tarihi takibi yok";
        }
    }
}
