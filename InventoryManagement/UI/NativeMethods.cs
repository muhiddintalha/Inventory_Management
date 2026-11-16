using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace InventoryManagement.UI
{
    /// <summary>
    /// Görünümü iyileştiren birkaç Windows özelliğine erişim. Bu özellikler eski Windows
    /// sürümlerinde bulunmayabilir; o durumda çağrı sessizce atlanır ve uygulama çalışmaya devam eder.
    /// </summary>
    internal static class NativeMethods
    {
        private const int EmSetCueBanner = 0x1501;
        private const int DwmWindowCornerPreference = 33;
        private const int DwmCornerRound = 2;

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string subAppName, string subIdList);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hWnd, int attribute, ref int value, int size);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, string lParam);

        /// <summary>Kaydırma çubuklarını koyu temaya uygun çizdirir (Windows 10 ve sonrası).</summary>
        public static void UseDarkScrollBars(Control control)
        {
            try
            {
                SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
            }
            catch (Exception)
            {
                // Desteklenmiyorsa varsayılan kaydırma çubuğu kullanılır.
            }
        }

        /// <summary>Kenarlıksız pencerenin köşelerini yuvarlatır (Windows 11).</summary>
        public static void UseRoundedCorners(Form form)
        {
            try
            {
                int preference = DwmCornerRound;
                DwmSetWindowAttribute(form.Handle, DwmWindowCornerPreference, ref preference, sizeof(int));
            }
            catch (Exception)
            {
                // Desteklenmiyorsa pencere köşeleri düz kalır.
            }
        }

        /// <summary>Boş metin kutusunda soluk bir ipucu yazısı gösterir.</summary>
        public static void SetCueBanner(TextBox textBox, string text)
        {
            try
            {
                SendMessage(textBox.Handle, EmSetCueBanner, (IntPtr)1, text);
            }
            catch (Exception)
            {
                // Desteklenmiyorsa ipucu yazısı gösterilmez.
            }
        }
    }
}
