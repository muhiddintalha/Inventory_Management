using System;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Bir ürün seçildiğinde veya kaydedildiğinde olayla birlikte gönderilen bilgi.
    /// </summary>
    public class ProductSelectedEventArgs : EventArgs
    {
        private readonly string _code;

        public ProductSelectedEventArgs(string code)
        {
            _code = code;
        }

        /// <summary>İlgili ürünün kodu.</summary>
        public string Code
        {
            get { return _code; }
        }
    }
}
