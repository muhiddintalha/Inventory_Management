using System;

namespace InventoryManagement.Models
{
    /// <summary>
    /// Stok giriş hareketi (KALITIM: StockTransaction'dan türer). Ürünün stokunu artırır.
    /// </summary>
    public class StockInTransaction : StockTransaction
    {
        public StockInTransaction(string productCode, int quantity, string note)
            : base(productCode, quantity, note)
        {
        }

        public StockInTransaction(string productCode, int quantity, string note, DateTime date)
            : base(productCode, quantity, note, date)
        {
        }

        public override string TypeName
        {
            get { return "Stok Girişi"; }
        }

        public override int SignedQuantity
        {
            get { return Quantity; }
        }

        /// <summary>Giriş hareketi stoku artırır.</summary>
        protected override void ChangeStock(Product product)
        {
            product.AddStock(Quantity);
        }
    }
}
