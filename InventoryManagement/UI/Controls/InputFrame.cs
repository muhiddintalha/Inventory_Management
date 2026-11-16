using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Standart bir giriş kontrolünü (TextBox, ComboBox, NumericUpDown) saran çerçeve.
    /// Yuvarlak köşeli zemini çizer ve kontrol odaklandığında kenarlığı vurgu rengine çevirir.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class InputFrame : BufferedControl
    {
        private readonly Control _inner;
        private bool _showSearchIcon;
        private bool _hasError;

        public InputFrame(Control inner)
        {
            if (inner == null)
            {
                throw new ArgumentNullException("inner");
            }

            _inner = inner;
            _inner.BackColor = AppTheme.Ground;
            _inner.ForeColor = AppTheme.Text;
            _inner.Enter += OnInnerFocusChanged;
            _inner.Leave += OnInnerFocusChanged;
            Controls.Add(_inner);

            Height = AppTheme.S(36);
            Cursor = inner is ComboBox ? Cursors.Default : Cursors.IBeam;
        }

        /// <summary>true ise solda büyüteç simgesi çizilir (arama kutuları için).</summary>
        public bool ShowSearchIcon
        {
            get { return _showSearchIcon; }
            set { _showSearchIcon = value; PerformLayout(); Invalidate(); }
        }

        /// <summary>true ise kenarlık hata rengine döner.</summary>
        public bool HasError
        {
            get { return _hasError; }
            set { _hasError = value; Invalidate(); }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            int left = _showSearchIcon ? AppTheme.S(34) : AppTheme.S(10);
            int right = AppTheme.S(10);
            int innerHeight = Math.Min(_inner.PreferredSize.Height, Height - AppTheme.S(4));

            if (_inner is ComboBox)
            {
                left = AppTheme.S(6);
                right = AppTheme.S(4);
                innerHeight = _inner.Height;
            }

            _inner.SetBounds(left, (Height - innerHeight) / 2, Math.Max(10, Width - left - right), innerHeight);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            _inner.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackdropColor);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Gfx.FillRounded(g, AppTheme.Ground, r, AppTheme.S(8));

            Color border = AppTheme.Line;

            if (_hasError)
            {
                border = AppTheme.Danger;
            }
            else if (_inner.ContainsFocus)
            {
                border = AppTheme.Accent;
            }

            Gfx.DrawRounded(g, border, r, AppTheme.S(8), 1f);

            if (_showSearchIcon)
            {
                int size = AppTheme.S(11);
                int x = AppTheme.S(12);
                int y = (Height - AppTheme.S(15)) / 2;

                using (Pen pen = new Pen(AppTheme.Muted, Math.Max(1.4f, 1.6f * AppTheme.Scale)))
                {
                    g.DrawEllipse(pen, x, y, size, size);
                    g.DrawLine(pen, x + size - AppTheme.S(1), y + size - AppTheme.S(1), x + size + AppTheme.S(4), y + size + AppTheme.S(4));
                }
            }
        }

        private void OnInnerFocusChanged(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}
