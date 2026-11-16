using System;
using System.Globalization;
using InventoryManagement.Exceptions;
using InventoryManagement.Helpers;

namespace InventoryManagement.Services
{
    /// <summary>
    /// Formlardan gelen metin girdilerini denetler ve doğru türe çevirir.
    /// Geçersiz girdide açıklayıcı mesajla ValidationException fırlatır;
    /// böylece doğrulama kuralları formlara dağılmaz.
    /// </summary>
    public static class InputValidator
    {
        /// <summary>Boş bırakılamayan metin alanını denetler ve kırpılmış değeri döner.</summary>
        public static string RequireText(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ValidationException(fieldName + " boş bırakılamaz.");
            }

            return value.Trim();
        }

        /// <summary>
        /// Fiyat metnini decimal değere çevirir. "129,50", "129.50" ve "1.299,00" yazımlarını kabul eder.
        /// </summary>
        public static decimal ParsePrice(string text)
        {
            string value = RequireText(text, "Birim fiyat");
            decimal price;
            bool parsed;

            if (value.Contains(".") && !value.Contains(","))
            {
                // Yalnızca nokta varsa ondalık ayırıcı olarak yorumlanır (129.50).
                parsed = decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price);
            }
            else
            {
                // Türkçe yazım: virgül ondalık, nokta binlik ayırıcıdır (1.299,00).
                parsed = decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands, TextHelper.Turkish, out price);
            }

            if (!parsed)
            {
                throw new ValidationException("Birim fiyat geçerli bir sayı olmalıdır.");
            }

            if (price < 0)
            {
                throw new ValidationException("Birim fiyat negatif olamaz.");
            }

            return price;
        }

        /// <summary>Stok işlemi miktarını tam sayıya çevirir. Miktar sıfırdan büyük olmalıdır.</summary>
        public static int ParseQuantity(string text)
        {
            int quantity = ParseWholeNumber(text, "Miktar");

            if (quantity <= 0)
            {
                throw new ValidationException("Miktar sıfırdan büyük olmalıdır.");
            }

            return quantity;
        }

        /// <summary>Kritik seviye gibi sıfır olabilen ama negatif olamayan tam sayıları çevirir.</summary>
        public static int ParseNonNegativeNumber(string text, string fieldName)
        {
            int number = ParseWholeNumber(text, fieldName);

            if (number < 0)
            {
                throw new ValidationException(fieldName + " negatif olamaz.");
            }

            return number;
        }

        /// <summary>"gg.aa.yyyy" biçimindeki tarih metnini DateTime değerine çevirir.</summary>
        public static DateTime ParseDate(string text, string fieldName)
        {
            string value = RequireText(text, fieldName);
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy" };
            DateTime date;

            if (!DateTime.TryParseExact(value, formats, TextHelper.Turkish, DateTimeStyles.None, out date))
            {
                throw new ValidationException(fieldName + " gg.aa.yyyy biçiminde geçerli bir tarih olmalıdır (ör. 31.12.2027).");
            }

            return date;
        }

        /// <summary>Metni tam sayıya çevirir; çevrilemezse ValidationException fırlatır.</summary>
        private static int ParseWholeNumber(string text, string fieldName)
        {
            string value = RequireText(text, fieldName);
            int number;

            if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out number))
            {
                throw new ValidationException(fieldName + " geçerli bir tam sayı olmalıdır.");
            }

            return number;
        }
    }
}
