using System;
using System.Collections.Generic;
using System.Drawing;

namespace InventoryManagement.UI
{
    /// <summary>
    /// Arayüzün tasarım dili: renkler, yazı tipleri ve ölçekleme tek bir yerde tutulur.
    /// Tüm formlar ve kontroller değerleri buradan aldığı için görünüm tutarlı kalır.
    /// </summary>
    public static class AppTheme
    {
        // Zemin ve yüzey renkleri (koyu grafit)
        public static readonly Color Ground = Hex(0x0F1114);
        public static readonly Color Sidebar = Hex(0x0B0D0F);
        public static readonly Color Surface = Hex(0x171A1F);
        public static readonly Color Surface2 = Hex(0x1E2228);
        public static readonly Color SurfaceHover = Hex(0x242A32);
        public static readonly Color Inset = Hex(0x12151A);
        public static readonly Color Line = Hex(0x2A2F37);
        public static readonly Color LineStrong = Hex(0x5A626E);

        // Metin renkleri
        public static readonly Color Text = Hex(0xECEEF1);
        public static readonly Color TextSoft = Hex(0xC7CDD6);
        public static readonly Color Muted = Hex(0x9AA3AF);

        // Vurgu ve durum renkleri
        public static readonly Color Accent = Hex(0xF5A524);
        public static readonly Color OnAccent = Hex(0x14110A);
        public static readonly Color Danger = Hex(0xFF6B4A);
        public static readonly Color DangerText = Hex(0xFF8A6E);
        public static readonly Color DangerSurface = Hex(0x2A1410);
        public static readonly Color OnDanger = Hex(0x1A0A05);
        public static readonly Color Success = Hex(0x5BE3A8);
        public static readonly Color SuccessStrong = Hex(0x1F9D6B);
        public static readonly Color Warning = Hex(0xF2C879);

        private static readonly Color[] CategoryPalette =
        {
            Hex(0xE8E3D5), Hex(0xB5C26A), Hex(0x4FB3BF), Hex(0x7D8A99), Hex(0xB45A30), Hex(0xB79BD6), Hex(0xD9A7A0)
        };

        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();
        private static float _scale = 1f;
        private static string _textFamily = "Segoe UI";
        private static string _numberFamily = "Segoe UI";

        /// <summary>Ekran ölçeği: %100 için 1, %125 için 1,25, %150 için 1,5.</summary>
        public static float Scale
        {
            get { return _scale; }
        }

        /// <summary>
        /// Uygulama açılırken bir kez çağrılır: ekran ölçeğini okur ve
        /// bilgisayarda bulunan yazı tiplerini seçer.
        /// </summary>
        public static void Initialize()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    _scale = g.DpiX / 96f;
                }
            }
            catch (Exception)
            {
                _scale = 1f;
            }

            _textFamily = FamilyExists("Segoe UI") ? "Segoe UI" : FontFamily.GenericSansSerif.Name;
            _numberFamily = FamilyExists("Bahnschrift") ? "Bahnschrift" : _textFamily;
        }

        /// <summary>Tasarımdaki piksel değerini ekran ölçeğine göre büyütür.</summary>
        public static int S(int pixels)
        {
            return (int)Math.Round(pixels * _scale);
        }

        /// <summary>Normal metin yazı tipi.</summary>
        public static Font TextFont(float size)
        {
            return GetFont(_textFamily, size, FontStyle.Regular);
        }

        /// <summary>Kalın metin yazı tipi.</summary>
        public static Font BoldFont(float size)
        {
            return GetFont(_textFamily, size, FontStyle.Bold);
        }

        /// <summary>Rakamlar ve ürün kodları için kullanılan yazı tipi.</summary>
        public static Font NumberFont(float size, bool bold)
        {
            return GetFont(_numberFamily, size, bold ? FontStyle.Bold : FontStyle.Regular);
        }

        /// <summary>Kategoriye sırasına göre sabit bir renk verir.</summary>
        public static Color CategoryColor(int index)
        {
            if (index < 0)
            {
                index = 0;
            }

            return CategoryPalette[index % CategoryPalette.Length];
        }

        // Aynı yazı tipi tekrar tekrar oluşturulmasın diye önbellekte tutulur.
        private static Font GetFont(string family, float size, FontStyle style)
        {
            string key = family + "|" + size + "|" + style;
            Font font;

            if (!FontCache.TryGetValue(key, out font))
            {
                font = new Font(family, size, style, GraphicsUnit.Point);
                FontCache.Add(key, font);
            }

            return font;
        }

        private static bool FamilyExists(string name)
        {
            foreach (FontFamily family in FontFamily.Families)
            {
                if (string.Equals(family.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static Color Hex(int rgb)
        {
            return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
        }
    }
}
