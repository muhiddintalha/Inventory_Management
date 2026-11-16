using System;
using System.Drawing;

namespace InventoryManagement.UI.Controls
{
    /// <summary>Sol menü öğelerinin simgeleri.</summary>
    public enum NavIcon
    {
        Dashboard,
        Products,
        Movements,
        Critical
    }

    /// <summary>
    /// Sol menüdeki sayfa butonu. ThemedButton'dan türer ve çizimi ezerek
    /// simge, seçili durumu ve sayı rozeti gösterir.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class NavButton : ThemedButton
    {
        private NavIcon _icon = NavIcon.Dashboard;
        private bool _selected;
        private string _badgeText = string.Empty;

        public NavButton()
        {
            Kind = ButtonKind.Ghost;
            Font = AppTheme.TextFont(10.5f);
        }

        public NavIcon Icon
        {
            get { return _icon; }
            set { _icon = value; Invalidate(); }
        }

        /// <summary>Bu butonun sayfası açıksa true.</summary>
        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        /// <summary>Sağda gösterilen sayı rozeti; boşsa rozet çizilmez.</summary>
        public string BadgeText
        {
            get { return _badgeText; }
            set { _badgeText = value ?? string.Empty; Invalidate(); }
        }

        protected override void PaintButton(Graphics g, Rectangle bounds)
        {
            Rectangle r = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            Color fill = _selected ? AppTheme.Surface2 : Gfx.Blend(BackdropColor, AppTheme.Surface, HoverAmount);
            Gfx.FillRounded(g, fill, r, CornerRadius);

            if (Focused && ShowFocusCues)
            {
                Gfx.DrawRounded(g, AppTheme.Text, r, CornerRadius, 1f);
            }

            int iconSize = AppTheme.S(18);
            Rectangle iconRect = new Rectangle(AppTheme.S(12), (bounds.Height - iconSize) / 2, iconSize, iconSize);
            DrawIcon(g, iconRect, _selected ? AppTheme.Accent : AppTheme.Muted);

            int textLeft = iconRect.Right + AppTheme.S(12);
            int badgeWidth = 0;

            if (_badgeText.Length > 0)
            {
                Font badgeFont = AppTheme.NumberFont(9.5f, true);
                badgeWidth = Math.Max(AppTheme.S(22), Gfx.MeasureWidth(g, _badgeText, badgeFont) + AppTheme.S(12));
                Rectangle badge = new Rectangle(bounds.Width - badgeWidth - AppTheme.S(12), (bounds.Height - AppTheme.S(22)) / 2, badgeWidth, AppTheme.S(22));
                Gfx.FillRounded(g, AppTheme.Danger, badge, AppTheme.S(6));
                Gfx.Text(g, _badgeText, badgeFont, AppTheme.OnDanger, badge, Gfx.Center);
                badgeWidth += AppTheme.S(12);
            }

            Font font = _selected ? AppTheme.BoldFont(10.5f) : Font;
            Color fore = _selected ? AppTheme.Text : AppTheme.TextSoft;
            Rectangle textRect = new Rectangle(textLeft, 0, bounds.Width - textLeft - badgeWidth - AppTheme.S(8), bounds.Height);
            Gfx.Text(g, Text, font, fore, textRect, Gfx.Left);
        }

        // Simgeler 18x18 birimlik bir alanda çizgilerle çizilir ve ölçeklenir.
        private void DrawIcon(Graphics g, Rectangle r, Color color)
        {
            float k = r.Width / 18f;

            using (Pen pen = new Pen(color, Math.Max(1.4f, 1.6f * AppTheme.Scale)))
            {
                switch (_icon)
                {
                    case NavIcon.Dashboard:
                        g.DrawRectangle(pen, r.X + 2 * k, r.Y + 2 * k, 5.5f * k, 5.5f * k);
                        g.DrawRectangle(pen, r.X + 10.5f * k, r.Y + 2 * k, 5.5f * k, 5.5f * k);
                        g.DrawRectangle(pen, r.X + 2 * k, r.Y + 10.5f * k, 5.5f * k, 5.5f * k);
                        g.DrawRectangle(pen, r.X + 10.5f * k, r.Y + 10.5f * k, 5.5f * k, 5.5f * k);
                        break;
                    case NavIcon.Products:
                        PointF[] box =
                        {
                            P(r, k, 9, 2), P(r, k, 16, 5.5f), P(r, k, 16, 12.5f),
                            P(r, k, 9, 16), P(r, k, 2, 12.5f), P(r, k, 2, 5.5f)
                        };
                        g.DrawPolygon(pen, box);
                        g.DrawLines(pen, new[] { P(r, k, 2, 5.5f), P(r, k, 9, 9), P(r, k, 16, 5.5f) });
                        g.DrawLine(pen, P(r, k, 9, 9), P(r, k, 9, 16));
                        break;
                    case NavIcon.Movements:
                        g.DrawLine(pen, P(r, k, 5, 15), P(r, k, 5, 3.5f));
                        g.DrawLines(pen, new[] { P(r, k, 2, 6.5f), P(r, k, 5, 3.5f), P(r, k, 8, 6.5f) });
                        g.DrawLine(pen, P(r, k, 13, 3), P(r, k, 13, 14.5f));
                        g.DrawLines(pen, new[] { P(r, k, 10, 11.5f), P(r, k, 13, 14.5f), P(r, k, 16, 11.5f) });
                        break;
                    case NavIcon.Critical:
                        g.DrawPolygon(pen, new[] { P(r, k, 9, 2.5f), P(r, k, 16, 15), P(r, k, 2, 15) });
                        g.DrawLine(pen, P(r, k, 9, 7.5f), P(r, k, 9, 11));
                        g.DrawLine(pen, P(r, k, 9, 12.8f), P(r, k, 9, 13.4f));
                        break;
                }
            }
        }

        private static PointF P(Rectangle r, float k, float x, float y)
        {
            return new PointF(r.X + x * k, r.Y + y * k);
        }
    }
}
