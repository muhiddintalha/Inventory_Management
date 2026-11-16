using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Kendi çizimini yapan kontrollerin ortak temel sınıfı. Çift arabellekli çizimi açar;
    /// böylece animasyonlar titremeden görünür. Özel kontroller bu sınıftan türer.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class BufferedControl : Control
    {
        public BufferedControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);
        }

        /// <summary>Kontrolün üzerinde durduğu zeminin rengi; yuvarlak köşelerin dışı bu renkle boyanır.</summary>
        protected Color BackdropColor
        {
            get { return Parent != null ? Parent.BackColor : AppTheme.Ground; }
        }
    }
}
