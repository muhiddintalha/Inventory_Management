using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.Helpers;
using InventoryManagement.Models;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Son stok hareketlerini kısa bir liste olarak çizer. Hareketin giriş mi çıkış mı
    /// olduğunu sormaz; işareti ve rengi SignedQuantity değerinden belirler.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class MovementList : BufferedControl
    {
        private List<StockTransaction> _items = new List<StockTransaction>();

        public void SetItems(List<StockTransaction> items)
        {
            _items = items ?? new List<StockTransaction>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackdropColor);

            if (_items.Count == 0)
            {
                Gfx.Text(g, "Henüz stok hareketi yok.", AppTheme.TextFont(9.75f), AppTheme.Muted, ClientRectangle, Gfx.Left);
                return;
            }

            int rowHeight = AppTheme.S(34);
            int box = AppTheme.S(24);
            int timeWidth = AppTheme.S(40);
            int amountWidth = AppTheme.S(52);

            for (int i = 0; i < _items.Count; i++)
            {
                int y = i * rowHeight;

                if (y + rowHeight > Height)
                {
                    break;
                }

                StockTransaction item = _items[i];
                bool incoming = item.SignedQuantity > 0;
                Color fore = incoming ? AppTheme.Success : AppTheme.DangerText;
                Rectangle arrowBox = new Rectangle(0, y + (rowHeight - box) / 2, box, box);

                Gfx.FillRounded(g, Gfx.Blend(BackdropColor, fore, 0.16f), arrowBox, AppTheme.S(6));
                DrawArrow(g, arrowBox, incoming, fore);

                string amount = (incoming ? "+" : "-") + TextHelper.FormatNumber(item.Quantity);
                int textLeft = box + AppTheme.S(10);

                Gfx.Text(g, item.ProductName, AppTheme.TextFont(9.75f), AppTheme.TextSoft,
                    new Rectangle(textLeft, y, Width - textLeft - amountWidth - timeWidth - AppTheme.S(8), rowHeight), Gfx.Left);
                Gfx.Text(g, amount, AppTheme.NumberFont(10.5f, true), fore,
                    new Rectangle(Width - timeWidth - amountWidth - AppTheme.S(4), y, amountWidth, rowHeight), Gfx.Right);
                Gfx.Text(g, item.Date.ToString("HH:mm"), AppTheme.TextFont(9f), AppTheme.Muted,
                    new Rectangle(Width - timeWidth, y, timeWidth, rowHeight), Gfx.Right);
            }
        }

        private static void DrawArrow(Graphics g, Rectangle box, bool up, Color color)
        {
            int cx = box.X + box.Width / 2;
            int half = box.Height / 4;
            int top = box.Y + box.Height / 2 - half;
            int bottom = box.Y + box.Height / 2 + half;

            using (Pen pen = new Pen(color, System.Math.Max(1.5f, 1.7f * AppTheme.Scale)))
            {
                g.DrawLine(pen, cx, top, cx, bottom);

                if (up)
                {
                    g.DrawLines(pen, new[] { new Point(cx - half, top + half), new Point(cx, top), new Point(cx + half, top + half) });
                }
                else
                {
                    g.DrawLines(pen, new[] { new Point(cx - half, bottom - half), new Point(cx, bottom), new Point(cx + half, bottom - half) });
                }
            }
        }
    }
}
