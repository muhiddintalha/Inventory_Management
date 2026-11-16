using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Köşeleri yuvarlatılmış kart görünümlü panel. İçine başka kontroller yerleştirilir.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class CardPanel : Panel
    {
        private int _cornerRadius = AppTheme.S(12);
        private bool _hazardTop;

        public CardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = AppTheme.Surface;
        }

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; Invalidate(); }
        }

        /// <summary>true ise kartın üst kenarında uyarı şeridi çizilir.</summary>
        public bool HazardTop
        {
            get { return _hazardTop; }
            set { _hazardTop = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.Ground);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Gfx.FillRounded(g, BackColor, r, _cornerRadius);

            if (_hazardTop)
            {
                using (GraphicsPath path = Gfx.RoundedRect(r, _cornerRadius))
                {
                    GraphicsState state = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    Gfx.FillHazard(g, new Rectangle(0, 0, Width, AppTheme.S(6)), AppTheme.Danger, Color.FromArgb(58, 24, 16), AppTheme.S(8));
                    g.Restore(state);
                }
            }

            Gfx.DrawRounded(g, AppTheme.Line, r, _cornerRadius, 1f);
        }
    }
}
