using System;

namespace InventoryManagement.Models
{
    /// <summary>
    /// Stok çıkış hareketi (KALITIM: StockTransaction'dan türer). Ürünün stokunu azaltır.
    /// </summary>
    public class StockOutTransaction : StockTransaction
    {
        public StockOutTransaction(string productCode, int quantity, string note)
            : base(productCode, quantity, note)
        {
        }

        public StockOutTransaction(string productCode, int quantity, string note, DateTime date)
            : base(productCode, quantity, note, date)
        {
        }

        public override string TypeName
        {
            get { return "Stok Çıkışı"; }
        }

        public override int SignedQuantity
        {
            get { return -Quantity; }
        }

        /// <summary>
        /// Çıkış hareketi stoku azaltır. Yetersiz stokta Product.RemoveStock
        /// InsufficientStockException fırlatır ve stok değişmez.
        /// </summary>
        protected override void ChangeStock(Product product)
        {
            product.RemoveStock(Quantity);
        }
    }
}
