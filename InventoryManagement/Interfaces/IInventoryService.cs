using System;
using System.Collections.Generic;
using InventoryManagement.Models;

namespace InventoryManagement.Interfaces
{
    /// <summary>
    /// Stok yönetimi iş mantığının sözleşmesi (SOYUTLAMA).
    /// Formlar yalnızca bu arayüzü tanır; verinin nasıl tutulduğunu bilmez.
    /// </summary>
    public interface IInventoryService
    {
        /// <summary>Ürün veya stok bilgisi her değiştiğinde tetiklenir; ekranlar bu olayla yenilenir.</summary>
        event EventHandler InventoryChanged;

        // Ürün yönetimi
        IReadOnlyList<Product> GetAllProducts();
        Product GetProduct(string code);
        bool CodeExists(string code);
        void AddProduct(Product product);
        void UpdateProduct(string code, string name, string category, decimal unitPrice, int criticalLevel, DateTime? expiryDate);
        void DeleteProduct(string code);

        // Stok işlemleri
        StockTransaction StockIn(string code, int quantity, string note);
        StockTransaction StockOut(string code, int quantity, string note);
        void ProcessTransaction(StockTransaction transaction);
        IReadOnlyList<StockTransaction> GetTransactions();
        List<StockTransaction> GetRecentTransactions(int count);

        // Arama, filtreleme ve özet
        List<Product> SearchProducts(string keyword, string category, bool onlyCritical);
        List<Product> GetCriticalProducts();
        List<string> GetCategories();
        InventorySummary GetSummary();
    }
}
