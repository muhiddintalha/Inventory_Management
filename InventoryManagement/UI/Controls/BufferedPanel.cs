using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Titremeden çizilen panel. Ana pencerenin başlık çubuğu, menüsü ve içerik alanı için kullanılır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}
