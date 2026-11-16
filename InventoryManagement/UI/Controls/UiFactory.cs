using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.Models;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Formlarda tekrar tekrar kullanılan standart kontrolleri temaya uygun ayarlarla üretir.
    /// Böylece aynı ayar kodları her formda yeniden yazılmaz.
    /// </summary>
    public static class UiFactory
    {
        /// <summary>Kenarlıksız, koyu zeminli metin kutusu (InputFrame içine yerleştirilir).</summary>
        public static TextBox CreateTextBox(bool useNumberFont)
        {
            TextBox textBox = new TextBox();
            textBox.BorderStyle = BorderStyle.None;
            textBox.BackColor = AppTheme.Ground;
            textBox.ForeColor = AppTheme.Text;
            textBox.Font = useNumberFont ? AppTheme.NumberFont(11f, false) : AppTheme.TextFont(10.5f);
            return textBox;
        }

        /// <summary>Temaya uygun sayı kutusu (InputFrame içine yerleştirilir).</summary>
        public static NumericUpDown CreateNumeric(int minimum, int maximum, int value)
        {
            ThemedNumeric numeric = new ThemedNumeric();
            numeric.Minimum = minimum;
            numeric.Maximum = maximum;
            numeric.Value = value;
            numeric.TextAlign = HorizontalAlignment.Center;
            return numeric;
        }

        /// <summary>Sabit boyutlu, zemin rengi verilen etiket.</summary>
        public static Label CreateLabel(string text, Font font, Color foreColor, Color backColor)
        {
            Label label = new Label();
            label.AutoSize = false;
            label.Text = text;
            label.Font = font;
            label.ForeColor = foreColor;
            label.BackColor = backColor;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.UseMnemonic = false;
            return label;
        }

        /// <summary>Stok durumuna göre rozet renklerini belirler.</summary>
        public static void ResolveStatusColors(StockStatus status, out Color fore, out Color border, out Color back)
        {
            switch (status)
            {
                case StockStatus.Critical:
                case StockStatus.OutOfStock:
                case StockStatus.Expired:
                    fore = AppTheme.DangerText;
                    border = AppTheme.Danger;
                    back = AppTheme.DangerSurface;
                    break;
                case StockStatus.ExpiringSoon:
                    fore = AppTheme.Warning;
                    border = AppTheme.Warning;
                    back = Color.Empty;
                    break;
                default:
                    fore = AppTheme.TextSoft;
                    border = AppTheme.Line;
                    back = Color.Empty;
                    break;
            }
        }
    }
}
