namespace InventoryManagement.Interfaces
{
    /// <summary>
    /// Metinle aranabilen nesnelerin sözleşmesi (SOYUTLAMA).
    /// Product ve StockTransaction bu arayüzü uygular; arama kodu nesnenin türünü bilmek zorunda kalmaz.
    /// </summary>
    public interface ISearchable
    {
        /// <summary>Nesne aranan metinle eşleşiyorsa true döner. Boş metin her nesneyle eşleşir.</summary>
        bool Matches(string keyword);
    }
}
