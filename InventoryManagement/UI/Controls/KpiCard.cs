using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryManagement.Helpers;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Ana ekrandaki özet kartı: başlık, büyük bir sayı ve açıklama gösterir.
    /// Sayı değiştiğinde eski değerden yenisine doğru sayarak ilerler.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class KpiCard : BufferedControl
    {
        private string _title = string.Empty;
        private string _caption = string.Empty;
        private bool _danger;
        private bool _hasValue;
        private int _target;
        private float _from;
        private float _shown;
        private readonly Animator _animator;

        public KpiCard()
        {
            _animator = new Animator(900, OnAnimationStep);
        }

        public string Title
        {
            get { return _title; }
            set { _title = value ?? string.Empty; Invalidate(); }
        }

        public string Caption
        {
            get { return _caption; }
            set { _caption = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>true ise kart uyarı şeridiyle ve uyarı renginde çizilir.</summary>
        public bool Danger
        {
            get { return _danger; }
            set { _danger = value; Invalidate(); }
        }

        /// <summary>Gösterilecek değeri verir; değer değiştiyse sayma animasyonu başlar.</summary>
        public void SetValue(int value)
        {
            if (_hasValue && value == _target)
            {
                return;
            }

            _hasValue = true;
            _from = _shown;
            _target = value;
            _animator.Start();
        }

        private void OnAnimationStep(float progress)
        {
            _shown = _from + (_target - _from) * progress;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackdropColor);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = AppTheme.S(12);
            Gfx.FillRounded(g, AppTheme.Surface, r, radius);

            if (_danger)
            {
                using (GraphicsPath path = Gfx.RoundedRect(r, radius))
                {
                    GraphicsState state = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    Gfx.FillHazard(g, new Rectangle(0, 0, Width, AppTheme.S(6)), AppTheme.Danger, Color.FromArgb(58, 24, 16), AppTheme.S(8));
                    g.Restore(state);
                }
            }

            Gfx.DrawRounded(g, AppTheme.Line, r, radius, 1f);

            int left = AppTheme.S(18);
            int width = Width - left * 2;
            string number = TextHelper.FormatNumber((int)Math.Round(_shown));

            Gfx.Text(g, _title.ToUpper(TextHelper.Turkish), AppTheme.BoldFont(8.5f), AppTheme.Muted,
                new Rectangle(left, AppTheme.S(14), width, AppTheme.S(18)), Gfx.Left);
            Gfx.Text(g, number, AppTheme.NumberFont(27f, true), _danger ? AppTheme.DangerText : AppTheme.Text,
                new Rectangle(left - AppTheme.S(2), AppTheme.S(32), width, AppTheme.S(44)), Gfx.Left);
            Gfx.Text(g, _caption, AppTheme.TextFont(9.5f), AppTheme.Muted,
                new Rectangle(left, Height - AppTheme.S(30), width, AppTheme.S(18)), Gfx.Left);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animator.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
