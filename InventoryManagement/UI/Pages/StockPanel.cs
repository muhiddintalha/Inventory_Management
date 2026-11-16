using System;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.Exceptions;
using InventoryManagement.Forms;
using InventoryManagement.Helpers;
using InventoryManagement.Interfaces;
using InventoryManagement.Models;
using InventoryManagement.UI.Controls;

namespace InventoryManagement.UI.Pages
{
    /// <summary>
    /// Seçili ürünün stok bilgisini gösteren ve stok girişi / stok çıkışı yapılan panel.
    /// Ana ekranda ve Ürünler ekranında aynı panel kullanılır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class StockPanel : UserControl
    {
        private readonly IInventoryService _service;
        private readonly Toaster _toaster;
        private readonly ThemedButton _btnMinus = new ThemedButton();
        private readonly ThemedButton _btnPlus = new ThemedButton();
        private readonly ThemedButton _btnStockIn = new ThemedButton();
        private readonly ThemedButton _btnStockOut = new ThemedButton();
        private readonly NumericUpDown _nudQuantity;
        private readonly InputFrame _quantityFrame;
        private readonly LevelBar _levelBar = new LevelBar();
        private readonly Animator _shakeAnimator;
        private string _code = string.Empty;
        private Product _product;
        private int _restLeft;

        public StockPanel(IInventoryService service, Toaster toaster)
        {
            _service = service;
            _toaster = toaster;

            DoubleBuffered = true;
            BackColor = AppTheme.Surface;

            _nudQuantity = UiFactory.CreateNumeric(0, 100000, 1);
            _nudQuantity.ValueChanged += OnQuantityChanged;
            _quantityFrame = new InputFrame(_nudQuantity);

            _btnMinus.Kind = ButtonKind.Outline;
            _btnMinus.Glyph = ButtonGlyph.Minus;
            _btnMinus.Click += OnMinusClick;

            _btnPlus.Kind = ButtonKind.Outline;
            _btnPlus.Glyph = ButtonGlyph.Plus;
            _btnPlus.Click += OnPlusClick;

            _btnStockIn.Text = "Stok Girişi";
            _btnStockIn.Kind = ButtonKind.Primary;
            _btnStockIn.Click += OnStockInClick;

            _btnStockOut.Text = "Stok Çıkışı";
            _btnStockOut.Kind = ButtonKind.Outline;
            _btnStockOut.Click += OnStockOutClick;

            Controls.Add(_levelBar);
            Controls.Add(_btnMinus);
            Controls.Add(_quantityFrame);
            Controls.Add(_btnPlus);
            Controls.Add(_btnStockIn);
            Controls.Add(_btnStockOut);

            _shakeAnimator = new Animator(380, OnShakeStep);
            _service.InventoryChanged += OnInventoryChanged;
            RefreshView();
        }

        /// <summary>Panelin içeriği için gereken yükseklik.</summary>
        public static int ContentHeight
        {
            get { return AppTheme.S(306); }
        }

        /// <summary>Panelde gösterilen ürünün kodu.</summary>
        public string ProductCode
        {
            get { return _code; }
        }

        /// <summary>Paneli verilen ürüne bağlar.</summary>
        public void ShowProduct(string code)
        {
            _code = code ?? string.Empty;
            RefreshView();
        }

        private void OnInventoryChanged(object sender, EventArgs e)
        {
            RefreshView();
        }

        // Ürünü servisten yeniden okur ve ekrandaki tüm bilgileri günceller.
        private void RefreshView()
        {
            _product = _service.CodeExists(_code) ? _service.GetProduct(_code) : null;
            bool hasProduct = _product != null;

            _btnStockIn.Enabled = hasProduct;
            _btnStockOut.Enabled = hasProduct;
            _btnMinus.Enabled = hasProduct;
            _btnPlus.Enabled = hasProduct;
            _levelBar.Visible = hasProduct;

            if (hasProduct)
            {
                float ratio = _product.CriticalLevel > 0
                    ? _product.Quantity / (_product.CriticalLevel * 5f)
                    : (_product.Quantity > 0 ? 1f : 0f);
                _levelBar.SetLevel(ratio, _product.IsBelowCriticalLevel);
            }

            UpdatePreview();
            Invalidate();
        }

        // Butonların altında işlem sonrası stokun ne olacağını gösterir (ör. "6 → 21").
        private void UpdatePreview()
        {
            if (_product == null)
            {
                _btnStockIn.SubText = string.Empty;
                _btnStockOut.SubText = string.Empty;
                return;
            }

            int amount = (int)_nudQuantity.Value;
            int current = _product.Quantity;
            _btnStockIn.SubText = TextHelper.FormatNumber(current) + " → " + TextHelper.FormatNumber(current + amount);

            if (amount <= current)
            {
                _btnStockOut.SubText = TextHelper.FormatNumber(current) + " → " + TextHelper.FormatNumber(current - amount);
                _btnStockOut.SubTextColor = AppTheme.TextSoft;
            }
            else
            {
                _btnStockOut.SubText = "Yetersiz stok";
                _btnStockOut.SubTextColor = AppTheme.DangerText;
            }
        }

        // ---------------------------------------------------------------- Olaylar

        private void OnQuantityChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void OnMinusClick(object sender, EventArgs e)
        {
            if (_nudQuantity.Value > _nudQuantity.Minimum)
            {
                _nudQuantity.Value -= 1;
            }
        }

        private void OnPlusClick(object sender, EventArgs e)
        {
            if (_nudQuantity.Value < _nudQuantity.Maximum)
            {
                _nudQuantity.Value += 1;
            }
        }

        private void OnStockInClick(object sender, EventArgs e)
        {
            PerformStockOperation(true);
        }

        private void OnStockOutClick(object sender, EventArgs e)
        {
            PerformStockOperation(false);
        }

        /// <summary>
        /// Stok girişi veya çıkışını yapar. İş kuralı hataları (sıfır miktar, yetersiz stok)
        /// yakalanıp kullanıcıya bildirilir; uygulama kapanmaz.
        /// </summary>
        private void PerformStockOperation(bool incoming)
        {
            if (_product == null)
            {
                return;
            }

            try
            {
                int quantity = (int)_nudQuantity.Value;
                StockTransaction transaction = incoming
                    ? _service.StockIn(_code, quantity, string.Empty)
                    : _service.StockOut(_code, quantity, string.Empty);

                _toaster.ShowSuccess(
                    transaction.ProductName + ": " + (incoming ? "+" : "-") + TextHelper.FormatNumber(quantity)
                    + " adet " + transaction.TypeName.ToLower(TextHelper.Turkish) + " kaydedildi. Yeni stok: "
                    + TextHelper.FormatNumber(transaction.QuantityAfter));
            }
            catch (InventoryException ex)
            {
                _toaster.ShowError(ex.Message);
                Shake();
            }
            catch (Exception ex)
            {
                ThemedDialog.ShowError(this, "Beklenmeyen hata", ex.Message);
            }
        }

        // Hatalı işlemde panel sağa sola sallanarak dikkat çeker.
        private void Shake()
        {
            if (!_shakeAnimator.IsRunning)
            {
                _restLeft = Left;
            }

            _shakeAnimator.Start();
        }

        private void OnShakeStep(float progress)
        {
            double wave = Math.Sin(progress * Math.PI * 5) * (1 - progress);
            Left = _restLeft + (int)(wave * AppTheme.S(9));
        }

        // ---------------------------------------------------------------- Yerleşim ve çizim

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            int button = AppTheme.S(40);
            int gap = AppTheme.S(8);
            int frameWidth = AppTheme.S(76);
            int stepperTop = AppTheme.S(202);

            _levelBar.SetBounds(0, AppTheme.S(148), Width, AppTheme.S(10));
            _btnPlus.SetBounds(Width - button, stepperTop, button, button);
            _quantityFrame.SetBounds(_btnPlus.Left - gap - frameWidth, stepperTop, frameWidth, button);
            _btnMinus.SetBounds(_quantityFrame.Left - gap - button, stepperTop, button, button);

            int half = (Width - AppTheme.S(10)) / 2;
            _btnStockIn.SetBounds(0, AppTheme.S(252), half, AppTheme.S(54));
            _btnStockOut.SetBounds(Width - half, AppTheme.S(252), half, AppTheme.S(54));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackColor);

            if (_product == null)
            {
                Gfx.Text(g, "Ürün seçilmedi", AppTheme.BoldFont(12.5f), AppTheme.Text, new Rectangle(0, AppTheme.S(34), Width, AppTheme.S(24)), Gfx.Left);
                Gfx.Text(g, "Stok işlemi için listeden veya raf haritasından bir ürün seçin.", AppTheme.TextFont(9.75f), AppTheme.Muted,
                    new Rectangle(0, AppTheme.S(62), Width, AppTheme.S(40)), Gfx.Wrap);
                return;
            }

            bool critical = _product.IsBelowCriticalLevel;
            Color stateColor = critical ? AppTheme.DangerText : AppTheme.Text;

            // Ürün kodu etiketi ve ürün tipi
            Font codeFont = AppTheme.NumberFont(9.75f, false);
            int chipWidth = Gfx.MeasureWidth(g, _product.Code, codeFont) + AppTheme.S(18);
            Rectangle chip = new Rectangle(0, 0, chipWidth, AppTheme.S(24));
            Gfx.FillRounded(g, AppTheme.Ground, chip, AppTheme.S(4));
            Gfx.DrawRounded(g, AppTheme.Line, chip, AppTheme.S(4), 1f);
            Gfx.Text(g, _product.Code, codeFont, AppTheme.TextSoft, chip, Gfx.Center);
            Gfx.Text(g, _product.TypeName, AppTheme.TextFont(9f), AppTheme.Muted,
                new Rectangle(chipWidth + AppTheme.S(8), 0, Width - chipWidth - AppTheme.S(8), AppTheme.S(24)), Gfx.Right);

            // Ad, kategori, fiyat ve ürün tipine özgü bilgi (GetDetailText çok biçimli çalışır)
            Gfx.Text(g, _product.Name, AppTheme.BoldFont(12.5f), AppTheme.Text, new Rectangle(0, AppTheme.S(33), Width, AppTheme.S(24)), Gfx.Left);
            Gfx.Text(g, _product.Category + " · " + TextHelper.FormatMoney(_product.UnitPrice), AppTheme.TextFont(9.75f), AppTheme.Muted,
                new Rectangle(0, AppTheme.S(58), Width, AppTheme.S(18)), Gfx.Left);
            Gfx.Text(g, _product.GetDetailText(), AppTheme.TextFont(9.75f), AppTheme.Muted,
                new Rectangle(0, AppTheme.S(76), Width, AppTheme.S(18)), Gfx.Left);

            // Mevcut stok ve durum
            Font quantityFont = AppTheme.NumberFont(25f, true);
            string quantity = TextHelper.FormatNumber(_product.Quantity);
            int quantityWidth = Gfx.MeasureWidth(g, quantity, quantityFont);
            Gfx.Text(g, quantity, quantityFont, stateColor, new Rectangle(-AppTheme.S(2), AppTheme.S(100), quantityWidth + AppTheme.S(8), AppTheme.S(42)), Gfx.Left);
            Gfx.Text(g, "adet", AppTheme.TextFont(10f), AppTheme.Muted,
                new Rectangle(quantityWidth + AppTheme.S(8), AppTheme.S(116), AppTheme.S(40), AppTheme.S(20)), Gfx.Left);
            Gfx.Text(g, StatusSentence(_product.GetStatus()), AppTheme.BoldFont(9.75f), stateColor,
                new Rectangle(Width / 3, AppTheme.S(116), Width - Width / 3, AppTheme.S(20)), Gfx.Right);

            Gfx.Text(g, "Kritik seviye: " + TextHelper.FormatNumber(_product.CriticalLevel) + " adet", AppTheme.TextFont(9f), AppTheme.Muted,
                new Rectangle(0, AppTheme.S(163), Width, AppTheme.S(18)), Gfx.Left);

            using (Pen line = new Pen(AppTheme.Line))
            {
                g.DrawLine(line, 0, AppTheme.S(190), Width, AppTheme.S(190));
            }

            Gfx.Text(g, "İşlem miktarı", AppTheme.TextFont(9.75f), AppTheme.TextSoft,
                new Rectangle(0, AppTheme.S(202), AppTheme.S(110), AppTheme.S(40)), Gfx.Left);
        }

        private static string StatusSentence(StockStatus status)
        {
            switch (status)
            {
                case StockStatus.Normal:
                    return "Stok yeterli";
                case StockStatus.Critical:
                    return "Kritik seviyenin altında";
                case StockStatus.OutOfStock:
                    return "Stok tükendi";
                case StockStatus.ExpiringSoon:
                    return "Son kullanma tarihi yaklaşıyor";
                case StockStatus.Expired:
                    return "Son kullanma tarihi geçti";
                default:
                    return string.Empty;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service.InventoryChanged -= OnInventoryChanged;
                _shakeAnimator.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
