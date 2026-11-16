using InventoryManagement.Models;

namespace InventoryManagement.Helpers
{
    /// <summary>
    /// StockStatus değerlerini arayüzde gösterilecek Türkçe metne çevirir.
    /// </summary>
    public static class StockStatusText
    {
        public static string ToText(StockStatus status)
        {
            switch (status)
            {
                case StockStatus.Normal:
                    return "Yeterli";
                case StockStatus.Critical:
                    return "Kritik";
                case StockStatus.OutOfStock:
                    return "Tükendi";
                case StockStatus.ExpiringSoon:
                    return "SKT yaklaşıyor";
                case StockStatus.Expired:
                    return "SKT geçti";
                default:
                    return "Bilinmiyor";
            }
        }
    }
}
