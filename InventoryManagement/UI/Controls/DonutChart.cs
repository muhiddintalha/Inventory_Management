using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.Helpers;

namespace InventoryManagement.UI.Controls
{
    /// <summary>Halka grafiğin bir dilimi.</summary>
    public class ChartSlice
    {
        private readonly string _label;
        private readonly int _value;
        private readonly Color _color;

        public ChartSlice(string label, int value, Color color)
        {
            _label = label;
            _value = value;
            _color = color;
        }

        public string Label
        {
            get { return _label; }
        }

        public int Value
        {
            get { return _value; }
        }

        public Color Color
        {
            get { return _color; }
        }
    }

    /// <summary>
    /// Kategorilere göre stok dağılımını gösteren halka grafik ve açıklama listesi.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class DonutChart : BufferedControl
    {
        private List<ChartSlice> _slices = new List<ChartSlice>();
        private string _title = string.Empty;
        private float _progress = 1f;
        private bool _animatedOnce;
        private readonly Animator _animator;

        public DonutChart()
        {
            _animator = new Animator(1000, OnAnimationStep);
        }

        public string Title
        {
            get { return _title; }
            set { _title = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>Dilimleri verir. İlk gösterimde halka dönerek açılır.</summary>
        public void SetSlices(List<ChartSlice> slices)
        {
            _slices = slices ?? new List<ChartSlice>();

            if (!_animatedOnce)
            {
                _animatedOnce = true;
                _animator.Start();
            }
            else
            {
                Invalidate();
            }
        }

        private void OnAnimationStep(float progress)
        {
            _progress = progress;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackdropColor);

            Rectangle card = new Rectangle(0, 0, Width - 1, Height - 1);
            Gfx.FillRounded(g, AppTheme.Surface, card, AppTheme.S(12));
            Gfx.DrawRounded(g, AppTheme.Line, card, AppTheme.S(12), 1f);

            int total = 0;

            foreach (ChartSlice slice in _slices)
            {
                total += slice.Value;
            }

            // Halka
            int thickness = AppTheme.S(14);
            int diameter = Math.Min(Height - AppTheme.S(28), AppTheme.S(84));
            Rectangle ring = new Rectangle(AppTheme.S(18) + thickness / 2, (Height - diameter) / 2 + thickness / 2, diameter - thickness, diameter - thickness);

            using (Pen track = new Pen(AppTheme.Ground, thickness))
            {
                g.DrawEllipse(track, ring);
            }

            if (total > 0)
            {
                float angle = -90f;

                foreach (ChartSlice slice in _slices)
                {
                    float sweep = 360f * slice.Value / total * _progress;

                    if (sweep > 2.5f)
                    {
                        using (Pen pen = new Pen(slice.Color, thickness))
                        {
                            g.DrawArc(pen, ring, angle + 1f, sweep - 2f);
                        }
                    }

                    angle += sweep;
                }
            }

            // Açıklama listesi (iki sütun)
            int left = AppTheme.S(18) + diameter + AppTheme.S(20);
            int rowHeight = AppTheme.S(21);
            int rows = (_slices.Count + 1) / 2;
            int blockHeight = AppTheme.S(24) + rows * rowHeight;
            int top = Math.Max(AppTheme.S(10), (Height - blockHeight) / 2);
            int columnWidth = (Width - left - AppTheme.S(16)) / 2;

            Gfx.Text(g, _title.ToUpper(TextHelper.Turkish), AppTheme.BoldFont(8.5f), AppTheme.Muted,
                new Rectangle(left, top, Width - left - AppTheme.S(16), AppTheme.S(18)), Gfx.Left);

            for (int i = 0; i < _slices.Count; i++)
            {
                ChartSlice slice = _slices[i];
                int x = left + (i % 2) * columnWidth;
                int y = top + AppTheme.S(24) + (i / 2) * rowHeight;
                int swatch = AppTheme.S(10);
                string share = total > 0 ? "%" + (int)Math.Round(100.0 * slice.Value / total) : "%0";

                using (SolidBrush brush = new SolidBrush(slice.Color))
                {
                    g.FillRectangle(brush, x, y + (rowHeight - swatch) / 2, swatch, swatch);
                }

                int shareWidth = AppTheme.S(38);
                Gfx.Text(g, slice.Label, AppTheme.TextFont(9.5f), AppTheme.TextSoft,
                    new Rectangle(x + swatch + AppTheme.S(8), y, columnWidth - swatch - AppTheme.S(14) - shareWidth, rowHeight), Gfx.Left);
                Gfx.Text(g, share, AppTheme.NumberFont(10f, false), AppTheme.Text,
                    new Rectangle(x + columnWidth - shareWidth - AppTheme.S(8), y, shareWidth, rowHeight), Gfx.Right);
            }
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
