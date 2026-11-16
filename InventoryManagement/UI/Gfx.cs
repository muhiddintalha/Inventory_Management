using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace InventoryManagement.UI
{
    /// <summary>
    /// Özel çizim yapan kontrollerin ortak kullandığı GDI+ yardımcı metotları.
    /// </summary>
    public static class Gfx
    {
        private const TextFormatFlags Common =
            TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsClipping;

        /// <summary>Tek satır, sola yaslı, dikeyde ortalı metin.</summary>
        public const TextFormatFlags Left =
            Common | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

        /// <summary>Tek satır, sağa yaslı, dikeyde ortalı metin.</summary>
        public const TextFormatFlags Right =
            Common | TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

        /// <summary>Tek satır, tam ortalı metin.</summary>
        public const TextFormatFlags Center =
            Common | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

        /// <summary>Birden çok satıra bölünebilen, sola ve üste yaslı metin.</summary>
        public const TextFormatFlags Wrap =
            Common | TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak;

        /// <summary>Kenar yumuşatmayı ve net yazı çizimini açar.</summary>
        public static void Prepare(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        /// <summary>Dört köşesi yuvarlatılmış dikdörtgen yolu üretir.</summary>
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            return RoundedRect(r, radius, true);
        }

        /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu üretir; istenirse alt köşeler düz bırakılır.</summary>
        public static GraphicsPath RoundedRect(Rectangle r, int radius, bool roundBottom)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            if (d <= 0 || d > r.Width || d > r.Height)
            {
                path.AddRectangle(r);
                return path;
            }

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);

            if (roundBottom)
            {
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            }
            else
            {
                path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            }

            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics g, Color color, Rectangle r, int radius)
        {
            using (GraphicsPath path = RoundedRect(r, radius))
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPath(brush, path);
            }
        }

        public static void DrawRounded(Graphics g, Color color, Rectangle r, int radius, float width)
        {
            using (GraphicsPath path = RoundedRect(r, radius))
            using (Pen pen = new Pen(color, width))
            {
                g.DrawPath(pen, path);
            }
        }

        /// <summary>Depo uyarı şeridi: verilen alanı çapraz çizgilerle doldurur.</summary>
        public static void FillHazard(Graphics g, Rectangle r, Color stripe, Color background, int stripeWidth)
        {
            if (r.Width <= 0 || r.Height <= 0)
            {
                return;
            }

            GraphicsState state = g.Save();
            g.SetClip(r, CombineMode.Intersect);

            if (background.A > 0)
            {
                using (SolidBrush back = new SolidBrush(background))
                {
                    g.FillRectangle(back, r);
                }
            }

            using (SolidBrush brush = new SolidBrush(stripe))
            {
                for (int x = r.Left - r.Height - stripeWidth * 2; x < r.Right + stripeWidth; x += stripeWidth * 2)
                {
                    Point[] band =
                    {
                        new Point(x, r.Bottom),
                        new Point(x + stripeWidth, r.Bottom),
                        new Point(x + stripeWidth + r.Height, r.Top),
                        new Point(x + r.Height, r.Top)
                    };
                    g.FillPolygon(brush, band);
                }
            }

            g.Restore(state);
        }

        /// <summary>İki rengi verilen oranda (0-1) karıştırır.</summary>
        public static Color Blend(Color from, Color to, float amount)
        {
            if (amount <= 0f)
            {
                return from;
            }

            if (amount >= 1f)
            {
                return to;
            }

            return Color.FromArgb(
                255,
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        public static Color WithAlpha(Color color, int alpha)
        {
            if (alpha < 0)
            {
                alpha = 0;
            }

            if (alpha > 255)
            {
                alpha = 255;
            }

            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }

        public static void Text(Graphics g, string text, Font font, Color color, Rectangle bounds, TextFormatFlags flags)
        {
            if (string.IsNullOrEmpty(text) || bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            TextRenderer.DrawText(g, text, font, bounds, color, flags);
        }

        public static int MeasureWidth(Graphics g, string text, Font font)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            return TextRenderer.MeasureText(g, text, font, new Size(int.MaxValue, int.MaxValue), Common | TextFormatFlags.SingleLine).Width;
        }

        public static int MeasureHeight(string text, Font font, int width)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            return TextRenderer.MeasureText(text, font, new Size(width, int.MaxValue), Wrap).Height;
        }
    }
}
