using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>Butonun görsel türü.</summary>
    public enum ButtonKind
    {
        Primary,
        Outline,
        Danger,
        DangerOutline,
        Ghost
    }

    /// <summary>Buton üzerine çizilebilen basit simgeler.</summary>
    public enum ButtonGlyph
    {
        None,
        Plus,
        Minus,
        Close,
        Minimize,
        Maximize
    }

    /// <summary>
    /// Temaya uygun çizilen buton. Standart Button sınıfından türediği için Click olayı,
    /// klavye kullanımı ve DialogResult gibi tüm buton davranışları aynen korunur.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ThemedButton : Button
    {
        private ButtonKind _kind = ButtonKind.Primary;
        private ButtonGlyph _glyph = ButtonGlyph.None;
        private string _subText = string.Empty;
        private Color _subTextColor = Color.Empty;
        private Color _ghostHoverColor = AppTheme.SurfaceHover;
        private int _cornerRadius = AppTheme.S(8);
        private bool _pressed;
        private float _hoverAmount;
        private float _hoverFrom;
        private float _hoverTo;
        private readonly Animator _hoverAnimator;

        public ThemedButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = AppTheme.BoldFont(10f);
            _hoverAnimator = new Animator(120, OnHoverStep);
        }

        public ButtonKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        public ButtonGlyph Glyph
        {
            get { return _glyph; }
            set { _glyph = value; Invalidate(); }
        }

        /// <summary>Buton metninin altında gösterilen ikinci satır (ör. "6 → 21").</summary>
        public string SubText
        {
            get { return _subText; }
            set { _subText = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>İkinci satırın rengi; boş bırakılırsa buton metniyle aynı renkte çizilir.</summary>
        public Color SubTextColor
        {
            get { return _subTextColor; }
            set { _subTextColor = value; Invalidate(); }
        }

        /// <summary>Ghost türündeki butonun fare üzerindeyken aldığı zemin rengi.</summary>
        public Color GhostHoverColor
        {
            get { return _ghostHoverColor; }
            set { _ghostHoverColor = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; Invalidate(); }
        }

        /// <summary>Fare üzerindeyken 1'e, değilken 0'a doğru yumuşakça değişen değer.</summary>
        protected float HoverAmount
        {
            get { return _hoverAmount; }
        }

        protected bool IsPressed
        {
            get { return _pressed; }
        }

        protected Color BackdropColor
        {
            get { return Parent != null ? Parent.BackColor : AppTheme.Ground; }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            AnimateHover(1f);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _pressed = false;
            AnimateHover(0f);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            _pressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _pressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackdropColor);
            PaintButton(g, ClientRectangle);
        }

        /// <summary>
        /// Butonun görünümünü çizer. Alt sınıflar (ör. NavButton) farklı bir görünüm için
        /// bu metodu ezer.
        /// </summary>
        protected virtual void PaintButton(Graphics g, Rectangle bounds)
        {
            Color fill;
            Color border;
            Color fore;
            ResolveColors(out fill, out border, out fore);

            Rectangle r = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);

            if (fill.A > 0)
            {
                Gfx.FillRounded(g, fill, r, _cornerRadius);
            }

            if (border.A > 0)
            {
                Gfx.DrawRounded(g, border, r, _cornerRadius, 1f);
            }

            if (Focused && ShowFocusCues)
            {
                Gfx.DrawRounded(g, AppTheme.Text, r, _cornerRadius, 1f);
            }

            bool hasText = !string.IsNullOrEmpty(Text);
            int glyphSize = AppTheme.S(12);

            if (_glyph != ButtonGlyph.None && !hasText)
            {
                Rectangle glyphRect = new Rectangle((bounds.Width - glyphSize) / 2, (bounds.Height - glyphSize) / 2, glyphSize, glyphSize);
                DrawGlyph(g, _glyph, glyphRect, fore);
            }
            else if (_subText.Length > 0)
            {
                int half = bounds.Height / 2;
                Color subColor = _subTextColor.IsEmpty ? fore : _subTextColor;
                Gfx.Text(g, Text, Font, fore, new Rectangle(0, half - AppTheme.S(19), bounds.Width, AppTheme.S(20)), Gfx.Center);
                Gfx.Text(g, _subText, AppTheme.NumberFont(9.5f, true), subColor, new Rectangle(0, half + AppTheme.S(1), bounds.Width, AppTheme.S(18)), Gfx.Center);
            }
            else if (_glyph != ButtonGlyph.None)
            {
                int gap = AppTheme.S(8);
                int textWidth = Gfx.MeasureWidth(g, Text, Font);
                int x = (bounds.Width - glyphSize - gap - textWidth) / 2;
                DrawGlyph(g, _glyph, new Rectangle(x, (bounds.Height - glyphSize) / 2, glyphSize, glyphSize), fore);
                Gfx.Text(g, Text, Font, fore, new Rectangle(x + glyphSize + gap, 0, textWidth + AppTheme.S(4), bounds.Height), Gfx.Left);
            }
            else
            {
                Gfx.Text(g, Text, Font, fore, bounds, Gfx.Center);
            }
        }

        // Türe ve fare durumuna göre zemin, kenarlık ve yazı rengini belirler.
        private void ResolveColors(out Color fill, out Color border, out Color fore)
        {
            Color backdrop = BackdropColor;
            border = Color.Empty;

            switch (_kind)
            {
                case ButtonKind.Primary:
                    fill = Gfx.Blend(AppTheme.Accent, Color.White, 0.16f * _hoverAmount);
                    fore = AppTheme.OnAccent;
                    break;
                case ButtonKind.Danger:
                    fill = Gfx.Blend(AppTheme.Danger, Color.White, 0.16f * _hoverAmount);
                    fore = AppTheme.OnDanger;
                    break;
                case ButtonKind.DangerOutline:
                    fill = Gfx.Blend(backdrop, AppTheme.DangerSurface, _hoverAmount);
                    border = AppTheme.Danger;
                    fore = AppTheme.DangerText;
                    break;
                case ButtonKind.Outline:
                    fill = Gfx.Blend(backdrop, AppTheme.SurfaceHover, _hoverAmount);
                    border = AppTheme.LineStrong;
                    fore = AppTheme.Text;
                    break;
                default:
                    fill = Gfx.Blend(backdrop, _ghostHoverColor, _hoverAmount);
                    fore = AppTheme.TextSoft;
                    break;
            }

            if (_pressed)
            {
                fill = Gfx.Blend(fill, Color.Black, 0.14f);
            }

            if (!Enabled)
            {
                fill = Gfx.Blend(fill, backdrop, 0.6f);
                fore = Gfx.Blend(fore, fill, 0.5f);

                if (!border.IsEmpty)
                {
                    border = Gfx.Blend(border, backdrop, 0.6f);
                }
            }
        }

        private static void DrawGlyph(Graphics g, ButtonGlyph glyph, Rectangle r, Color color)
        {
            using (Pen pen = new Pen(color, Math.Max(1.4f, 1.6f * AppTheme.Scale)))
            {
                int midX = r.X + r.Width / 2;
                int midY = r.Y + r.Height / 2;

                switch (glyph)
                {
                    case ButtonGlyph.Plus:
                        g.DrawLine(pen, r.Left, midY, r.Right, midY);
                        g.DrawLine(pen, midX, r.Top, midX, r.Bottom);
                        break;
                    case ButtonGlyph.Minus:
                    case ButtonGlyph.Minimize:
                        g.DrawLine(pen, r.Left, midY, r.Right, midY);
                        break;
                    case ButtonGlyph.Close:
                        g.DrawLine(pen, r.Left, r.Top, r.Right, r.Bottom);
                        g.DrawLine(pen, r.Right, r.Top, r.Left, r.Bottom);
                        break;
                    case ButtonGlyph.Maximize:
                        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
                        break;
                }
            }
        }

        private void AnimateHover(float target)
        {
            _hoverFrom = _hoverAmount;
            _hoverTo = target;
            _hoverAnimator.Start();
        }

        private void OnHoverStep(float progress)
        {
            _hoverAmount = _hoverFrom + (_hoverTo - _hoverFrom) * progress;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _hoverAnimator.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
