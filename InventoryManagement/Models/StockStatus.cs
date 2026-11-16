namespace InventoryManagement.Models
{
    /// <summary>
    /// Bir ürünün stok durumunu ifade eder. Arayüzde renk ve metin seçimi bu değere göre yapılır.
    /// </summary>
    public enum StockStatus
    {
        /// <summary>Stok yeterli.</summary>
        Normal,

        /// <summary>Stok, kritik seviyenin altında.</summary>
        Critical,

        /// <summary>Stok tamamen tükenmiş.</summary>
        OutOfStock,

        /// <summary>Son kullanma tarihi yaklaşıyor (yalnızca son kullanma tarihli ürünler).</summary>
        ExpiringSoon,

        /// <summary>Son kullanma tarihi geçmiş (yalnızca son kullanma tarihli ürünler).</summary>
        Expired
    }
}
