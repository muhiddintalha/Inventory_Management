using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryManagement.Helpers;
using InventoryManagement.Models;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Raf haritası: her kategori bir raf, her ürün bir kasa olarak çizilir.
    /// Kasanın doluluğu stok miktarını gösterir; kritik seviyenin altındaki kasalar
    /// uyarı şeridiyle yanıp söner. Kasaya tıklanınca ProductSelected olayı tetiklenir.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ShelfMap : BufferedControl
    {
        /// <summary>Haritadaki tek bir kasa.</summary>
        private class Crate
        {
            public Product Product;
            public Rectangle Bounds;
            public float FromFill;
            public float ToFill;
            public float Fill;
        }

        /// <summary>Bir kategoriye ait raf satırı.</summary>
        private class ShelfRow
        {
            public string Category;
            public Color Color;
            public int TotalStock;
            public int ShelfLineY;
            public readonly List<Crate> Crates = new List<Crate>();
        }

        private readonly List<ShelfRow> _rows = new List<ShelfRow>();
        private readonly Dictionary<string, float> _lastFill = new Dictionary<string, float>();
        private readonly Animator _fillAnimator;
        private readonly Timer _pulseTimer;
        private readonly ToolTip _toolTip = new ToolTip();
        private string _selectedCode = string.Empty;
        private Crate _hovered;
        private double _pulsePhase;
        private float _pulse;
        private int _scrollY;
        private int _contentHeight;

        public ShelfMap()
        {
            _fillAnimator = new Animator(800, OnFillStep);
            _pulseTimer = new Timer();
            _pulseTimer.Interval = 45;
            _pulseTimer.Tick += OnPulseTick;
        }

        /// <summary>Bir kasaya tıklandığında tetiklenir.</summary>
        public event EventHandler<ProductSelectedEventArgs> ProductSelected;

        /// <summary>Seçili ürünün kodu; ilgili kasa çerçeveyle vurgulanır.</summary>
        public string SelectedCode
        {
            get { return _selectedCode; }
            set
            {
                _selectedCode = value ?? string.Empty;
                Invalidate();
            }
        }

        /// <summary>
        /// Gösterilecek ürünleri verir. Kasalar kategori sırasına göre raflara dizilir
        /// ve doluluklar eski değerden yenisine doğru animasyonla değişir.
        /// </summary>
        public void SetProducts(IList<Product> products, IList<string> categories)
        {
            _rows.Clear();
            _hovered = null;

            for (int i = 0; i < categories.Count; i++)
            {
                ShelfRow row = new ShelfRow();
                row.Category = categories[i];
                row.Color = AppTheme.CategoryColor(i);

                foreach (Product product in products)
                {
                    if (product.Category != row.Category)
                    {
                        continue;
                    }

                    Crate crate = new Crate();
                    crate.Product = product;
                    crate.ToFill = FillRatio(product);

                    float previous;
                    crate.FromFill = _lastFill.TryGetValue(product.Code, out previous) ? previous : 0f;
                    crate.Fill = crate.FromFill;

                    row.Crates.Add(crate);
                    row.TotalStock += product.Quantity;
                }

                if (row.Crates.Count > 0)
                {
                    _rows.Add(row);
                }
            }

            LayoutCrates();
            _fillAnimator.Start();
            UpdatePulseTimer();
        }

        /// <summary>Kasanın doluluk oranı: kritik seviyenin beş katı "tam dolu" kabul edilir.</summary>
        private static float FillRatio(Product product)
        {
            if (product.CriticalLevel <= 0)
            {
                return product.Quantity > 0 ? 1f : 0f;
            }

            return Math.Min(1f, product.Quantity / (product.CriticalLevel * 5f));
        }

        private int LegendHeight
        {
            get { return AppTheme.S(30); }
        }

        private int ViewportHeight
        {
            get { return Math.Max(0, Height - LegendHeight); }
        }

        // Kasaların konumlarını kontrolün genişlik ve yüksekliğine göre hesaplar.
        private void LayoutCrates()
        {
            if (_rows.Count == 0 || Width <= 0)
            {
                _contentHeight = 0;
                return;
            }

            int labelWidth = AppTheme.S(104);
            int gap = AppTheme.S(8);
            int rowGap = AppTheme.S(10);
            int shelfLine = AppTheme.S(3);
            int left = labelWidth + AppTheme.S(10);
            int available = Math.Max(AppTheme.S(76), Width - left - AppTheme.S(10));
            int maxFit = Math.Max(1, (available + gap) / (AppTheme.S(76) + gap));
            int longestRow = 1;

            foreach (ShelfRow row in _rows)
            {
                longestRow = Math.Max(longestRow, row.Crates.Count);
            }

            // Sütun sayısı en kalabalık rafa göre seçilir; böylece kasalar genişliği doldurur.
            int columns = Math.Min(maxFit, longestRow);
            int crateWidth = Math.Min(AppTheme.S(132), (available - (columns - 1) * gap) / columns);

            int totalLines = 0;

            foreach (ShelfRow row in _rows)
            {
                totalLines += (row.Crates.Count + columns - 1) / columns;
            }

            // Kasa yüksekliği, boş alan varsa büyür; sığmıyorsa en küçük boyda kalır ve harita kaydırılır.
            int fixedHeight = _rows.Count * shelfLine + (_rows.Count - 1) * rowGap + (totalLines - _rows.Count) * gap;
            int crateHeight = (ViewportHeight - fixedHeight) / Math.Max(1, totalLines);
            crateHeight = Math.Max(AppTheme.S(54), Math.Min(AppTheme.S(100), crateHeight));

            int y = 0;

            foreach (ShelfRow row in _rows)
            {
                int lines = (row.Crates.Count + columns - 1) / columns;

                for (int i = 0; i < row.Crates.Count; i++)
                {
                    int column = i % columns;
                    int line = i / columns;
                    row.Crates[i].Bounds = new Rectangle(left + column * (crateWidth + gap), y + line * (crateHeight + gap), crateWidth, crateHeight);
                }

                row.ShelfLineY = y + lines * crateHeight + (lines - 1) * gap;
                y = row.ShelfLineY + shelfLine + rowGap;
            }

            _contentHeight = y - rowGap;
            _scrollY = Math.Max(0, Math.Min(_scrollY, _contentHeight - ViewportHeight));
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutCrates();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            UpdatePulseTimer();
        }

        // Yanıp sönme zamanlayıcısı yalnızca harita görünürken ve kritik ürün varken çalışır.
        private void UpdatePulseTimer()
        {
            bool anyCritical = false;

            foreach (ShelfRow row in _rows)
            {
                foreach (Crate crate in row.Crates)
                {
                    if (crate.Product.IsBelowCriticalLevel)
                    {
                        anyCritical = true;
                    }
                }
            }

            _pulseTimer.Enabled = anyCritical && Visible;
        }

        private void OnPulseTick(object sender, EventArgs e)
        {
            _pulsePhase += 0.2;
            _pulse = (float)(0.5 + 0.5 * Math.Sin(_pulsePhase));

            foreach (ShelfRow row in _rows)
            {
                foreach (Crate crate in row.Crates)
                {
                    if (crate.Product.IsBelowCriticalLevel)
                    {
                        Rectangle area = crate.Bounds;
                        area.Offset(0, -_scrollY);
                        area.Inflate(AppTheme.S(4), AppTheme.S(6));
                        Invalidate(area);
                    }
                }
            }
        }

        private void OnFillStep(float progress)
        {
            foreach (ShelfRow row in _rows)
            {
                foreach (Crate crate in row.Crates)
                {
                    crate.Fill = crate.FromFill + (crate.ToFill - crate.FromFill) * progress;

                    if (progress >= 1f)
                    {
                        _lastFill[crate.Product.Code] = crate.ToFill;
                    }
                }
            }

            Invalidate();
        }

        // ---------------------------------------------------------------- Çizim

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackdropColor);

            if (_rows.Count == 0)
            {
                Gfx.Text(g, "Henüz kayıtlı ürün yok.", AppTheme.TextFont(10.5f), AppTheme.Muted, ClientRectangle, Gfx.Center);
                return;
            }

            GraphicsState state = g.Save();
            g.SetClip(new Rectangle(0, 0, Width, ViewportHeight), CombineMode.Intersect);

            foreach (ShelfRow row in _rows)
            {
                PaintRow(g, row);
            }

            g.Restore(state);

            PaintScrollThumb(g);
            PaintLegend(g);
        }

        private void PaintRow(Graphics g, ShelfRow row)
        {
            int lineY = row.ShelfLineY - _scrollY;

            // Raf tahtası
            using (SolidBrush brush = new SolidBrush(AppTheme.Line))
            {
                g.FillRectangle(brush, 0, lineY, Width - AppTheme.S(8), AppTheme.S(3));
            }

            // Kategori etiketi
            int dot = AppTheme.S(8);
            int labelTop = lineY - AppTheme.S(44);

            using (SolidBrush brush = new SolidBrush(row.Color))
            {
                g.FillRectangle(brush, 0, labelTop + AppTheme.S(6), dot, dot);
            }

            Gfx.Text(g, row.Category, AppTheme.BoldFont(9.75f), AppTheme.Text,
                new Rectangle(dot + AppTheme.S(6), labelTop, AppTheme.S(90), AppTheme.S(20)), Gfx.Left);
            Gfx.Text(g, row.Crates.Count + " ürün · " + TextHelper.FormatNumber(row.TotalStock), AppTheme.TextFont(9f), AppTheme.Muted,
                new Rectangle(0, labelTop + AppTheme.S(20), AppTheme.S(100), AppTheme.S(18)), Gfx.Left);

            foreach (Crate crate in row.Crates)
            {
                PaintCrate(g, crate);
            }
        }

        private void PaintCrate(Graphics g, Crate crate)
        {
            Product product = crate.Product;
            bool critical = product.IsBelowCriticalLevel;
            bool selected = product.Code == _selectedCode;

            Rectangle r = crate.Bounds;
            r.Offset(0, -_scrollY);

            if (crate == _hovered)
            {
                // Fare üzerindeki kasa hafifçe yukarı kalkar.
                r.Offset(0, -AppTheme.S(3));
            }

            int radius = AppTheme.S(6);
            int stripHeight = AppTheme.S(22);
            Rectangle body = new Rectangle(r.X, r.Y, r.Width - 1, r.Height);
            Rectangle tank = new Rectangle(r.X + 1, r.Y + stripHeight, r.Width - 2, r.Height - stripHeight);

            using (GraphicsPath path = Gfx.RoundedRect(body, radius, false))
            {
                using (SolidBrush back = new SolidBrush(AppTheme.Inset))
                {
                    g.FillPath(back, path);
                }

                GraphicsState state = g.Save();
                g.SetClip(path, CombineMode.Intersect);

                if (critical)
                {
                    // Kritik kasada uyarı şeridi yanıp söner.
                    int alpha = (int)(45 + 85 * _pulse);
                    Gfx.FillHazard(g, tank, Gfx.WithAlpha(AppTheme.Danger, alpha), Color.Empty, AppTheme.S(6));
                }

                int fillHeight = (int)Math.Round(tank.Height * crate.Fill);

                if (fillHeight > 0)
                {
                    using (SolidBrush fill = new SolidBrush(critical ? AppTheme.Danger : AppTheme.Accent))
                    {
                        g.FillRectangle(fill, tank.X, tank.Bottom - fillHeight, tank.Width, fillHeight);
                    }
                }

                g.Restore(state);

                using (Pen separator = new Pen(AppTheme.Line))
                {
                    g.DrawLine(separator, tank.Left, tank.Top, tank.Right, tank.Top);
                }

                // Kritik eşik çizgisi (doluluğun %20'si)
                using (Pen dashed = new Pen(Gfx.WithAlpha(AppTheme.Text, 120)))
                {
                    dashed.DashStyle = DashStyle.Dash;
                    int thresholdY = tank.Bottom - (int)(tank.Height * 0.2f);
                    g.DrawLine(dashed, tank.Left, thresholdY, tank.Right, thresholdY);
                }

                using (Pen border = new Pen(critical ? AppTheme.Danger : AppTheme.Line))
                {
                    g.DrawPath(border, path);
                }
            }

            if (selected)
            {
                Rectangle ring = new Rectangle(body.X - 2, body.Y - 2, body.Width + 4, body.Height + 3);
                Gfx.DrawRounded(g, AppTheme.Text, ring, radius + 2, 2f);
            }

            Font quantityFont = AppTheme.NumberFont(9.75f, true);
            string quantity = TextHelper.FormatNumber(product.Quantity);
            int quantityWidth = Gfx.MeasureWidth(g, quantity, quantityFont) + AppTheme.S(2);
            int pad = AppTheme.S(6);

            Gfx.Text(g, quantity, quantityFont, critical ? AppTheme.DangerText : AppTheme.Text,
                new Rectangle(r.Right - pad - quantityWidth, r.Y, quantityWidth, stripHeight), Gfx.Right);
            Gfx.Text(g, product.Code, AppTheme.NumberFont(8.25f, false), AppTheme.Muted,
                new Rectangle(r.X + pad, r.Y, r.Width - pad * 2 - quantityWidth - AppTheme.S(2), stripHeight), Gfx.Left);
        }

        private void PaintScrollThumb(Graphics g)
        {
            int viewport = ViewportHeight;

            if (_contentHeight <= viewport || viewport <= 0)
            {
                return;
            }

            int thumbHeight = Math.Max(AppTheme.S(24), viewport * viewport / _contentHeight);
            int travel = viewport - thumbHeight;
            int thumbY = travel * _scrollY / Math.Max(1, _contentHeight - viewport);
            Gfx.FillRounded(g, AppTheme.LineStrong, new Rectangle(Width - AppTheme.S(5), thumbY, AppTheme.S(4), thumbHeight), AppTheme.S(2));
        }

        private void PaintLegend(Graphics g)
        {
            int y = Height - AppTheme.S(20);
            int x = 0;
            Font font = AppTheme.TextFont(9f);
            int swatchWidth = AppTheme.S(14);
            int swatchHeight = AppTheme.S(10);

            using (SolidBrush brush = new SolidBrush(AppTheme.Accent))
            {
                g.FillRectangle(brush, x, y + AppTheme.S(4), swatchWidth, swatchHeight);
            }

            x = PaintLegendText(g, "Stok seviyesi", font, x + swatchWidth + AppTheme.S(8), y);

            Gfx.FillHazard(g, new Rectangle(x, y + AppTheme.S(4), swatchWidth, swatchHeight), AppTheme.Danger, Color.FromArgb(58, 24, 16), AppTheme.S(3));
            x = PaintLegendText(g, "Kritik seviyenin altında", font, x + swatchWidth + AppTheme.S(8), y);

            using (Pen dashed = new Pen(AppTheme.TextSoft))
            {
                dashed.DashStyle = DashStyle.Dash;
                g.DrawLine(dashed, x, y + AppTheme.S(9), x + swatchWidth, y + AppTheme.S(9));
            }

            PaintLegendText(g, "Kritik eşik", font, x + swatchWidth + AppTheme.S(8), y);
        }

        private static int PaintLegendText(Graphics g, string text, Font font, int x, int y)
        {
            int width = Gfx.MeasureWidth(g, text, font) + AppTheme.S(4);
            Gfx.Text(g, text, font, AppTheme.Muted, new Rectangle(x, y, width, AppTheme.S(18)), Gfx.Left);
            return x + width + AppTheme.S(18);
        }

        // ---------------------------------------------------------------- Fare etkileşimi

        private Crate HitTest(Point location)
        {
            if (location.Y >= ViewportHeight)
            {
                return null;
            }

            foreach (ShelfRow row in _rows)
            {
                foreach (Crate crate in row.Crates)
                {
                    Rectangle r = crate.Bounds;
                    r.Offset(0, -_scrollY);

                    if (r.Contains(location))
                    {
                        return crate;
                    }
                }
            }

            return null;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Crate hit = HitTest(e.Location);

            if (hit == _hovered)
            {
                return;
            }

            _hovered = hit;
            Cursor = hit != null ? Cursors.Hand : Cursors.Default;

            string tip = string.Empty;

            if (hit != null)
            {
                tip = hit.Product.Name + " · " + TextHelper.FormatNumber(hit.Product.Quantity) + " adet · "
                    + StockStatusText.ToText(hit.Product.GetStatus());
            }

            _toolTip.SetToolTip(this, tip);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            if (_hovered != null)
            {
                _hovered = null;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            Crate hit = HitTest(e.Location);

            if (hit == null || e.Button != MouseButtons.Left)
            {
                return;
            }

            SelectedCode = hit.Product.Code;

            EventHandler<ProductSelectedEventArgs> handler = ProductSelected;

            if (handler != null)
            {
                handler(this, new ProductSelectedEventArgs(hit.Product.Code));
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int max = Math.Max(0, _contentHeight - ViewportHeight);

            if (max == 0)
            {
                return;
            }

            _scrollY = Math.Max(0, Math.Min(max, _scrollY - Math.Sign(e.Delta) * AppTheme.S(40)));
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fillAnimator.Dispose();
                _pulseTimer.Dispose();
                _toolTip.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
