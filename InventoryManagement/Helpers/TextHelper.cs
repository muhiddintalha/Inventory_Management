using System.Globalization;

namespace InventoryManagement.Helpers
{
    /// <summary>
    /// Metin karşılaştırma ve biçimlendirme için ortak yardımcı metotlar.
    /// Tekrarlanan işlemler burada toplanır.
    /// </summary>
    public static class TextHelper
    {
        /// <summary>Türkçe harf kuralları (İ/i, I/ı) ve sayı biçimi için kullanılan kültür.</summary>
        public static readonly CultureInfo Turkish = new CultureInfo("tr-TR");

        /// <summary>
        /// Büyük/küçük harf ayrımı yapmadan "içeriyor mu" denetimi. İki metin de Türkçe kurallarıyla
        /// büyük harfe çevrilir; böylece "iş" araması "İş Eldiveni" ile eşleşir.
        /// </summary>
        public static bool ContainsIgnoreCase(string source, string keyword)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrWhiteSpace(keyword))
            {
                return false;
            }

            string upperSource = source.ToUpper(Turkish);
            string upperKeyword = keyword.Trim().ToUpper(Turkish);
            return upperSource.Contains(upperKeyword);
        }

        /// <summary>
        /// Ürün kodu içinde arama. Kodlar NormalizeCode ile saklandığı için aranan metin de
        /// aynı biçime çevrilir; böylece "elk" araması "ELK-001" ile eşleşir.
        /// </summary>
        public static bool CodeContains(string code, string keyword)
        {
            if (string.IsNullOrEmpty(code) || string.IsNullOrWhiteSpace(keyword))
            {
                return false;
            }

            return code.Contains(NormalizeCode(keyword));
        }

        /// <summary>Ürün kodunu standart biçime çevirir: baştaki/sondaki boşluklar atılır, harfler büyütülür.</summary>
        public static string NormalizeCode(string code)
        {
            if (code == null)
            {
                return string.Empty;
            }

            return code.Trim().ToUpperInvariant();
        }

        /// <summary>Para tutarını "₺1.299,00" biçiminde yazar.</summary>
        public static string FormatMoney(decimal amount)
        {
            return "₺" + amount.ToString("N2", Turkish);
        }

        /// <summary>Tam sayıyı binlik ayırıcıyla ("3.482") yazar.</summary>
        public static string FormatNumber(int value)
        {
            return value.ToString("N0", Turkish);
        }
    }
}
