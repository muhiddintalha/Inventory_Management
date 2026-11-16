using System;

namespace InventoryManagement.Exceptions
{
    /// <summary>
    /// Uygulamaya özgü tüm hataların temel sınıfı. Formlar bu türü yakalayarak
    /// iş kuralı hatalarını beklenmeyen sistem hatalarından ayırır.
    /// </summary>
    public class InventoryException : Exception
    {
        public InventoryException(string message)
            : base(message)
        {
        }
    }
}
