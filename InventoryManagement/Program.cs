using System;
using System.Threading;
using System.Windows.Forms;
using InventoryManagement.Forms;
using InventoryManagement.Interfaces;
using InventoryManagement.Services;
using InventoryManagement.UI;

namespace InventoryManagement
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası. İş mantığı nesnesini oluşturur, örnek veriyi yükler
        /// ve ana formu açar.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Beklenmeyen hatalarda uygulama kontrolsüz kapanmasın diye genel hata yakalayıcılar.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            // Ekran ölçeği ve yazı tipleri, kontroller oluşturulmadan önce belirlenir.
            AppTheme.Initialize();

            // Form, somut sınıfı değil IInventoryService arayüzünü tanır (SOYUTLAMA).
            IInventoryService inventoryService = new InventoryManager();
            SampleDataLoader.Load(inventoryService);

            Application.Run(new MainForm(inventoryService));
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowUnexpectedError(e.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowUnexpectedError(e.ExceptionObject as Exception);
        }

        private static void ShowUnexpectedError(Exception exception)
        {
            string detail = exception == null ? "Bilinmeyen hata." : exception.Message;

            MessageBox.Show(
                "Beklenmeyen bir hata oluştu:\n\n" + detail,
                "Stok Yönetim Sistemi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
