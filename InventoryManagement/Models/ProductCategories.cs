namespace InventoryManagement.Models
{
    /// <summary>
    /// Uygulamada kullanılan hazır ürün kategorilerini tek bir yerde tutar.
    /// </summary>
    public static class ProductCategories
    {
        /// <summary>Filtrelemede "kategori ayrımı yapma" anlamına gelen seçenek.</summary>
        public const string All = "Tümü";

        /// <summary>Varsayılan kategori listesi.</summary>
        public static readonly string[] Defaults =
        {
            "Elektronik",
            "Kırtasiye",
            "Gıda",
            "Temizlik",
            "Hırdavat"
        };
    }
}
