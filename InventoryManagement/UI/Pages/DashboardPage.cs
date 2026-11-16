using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.Helpers;
using InventoryManagement.Interfaces;
using InventoryManagement.Models;
using InventoryManagement.UI.Controls;

namespace InventoryManagement.UI.Pages
{
    /// <summary>
    /// Ana ekran: özet kartları, kategori dağılımı, raf haritası, seçili ürünün stok paneli
    /// ve son hareketler. Tüm değerler güncel ürün kayıtlarından hesaplanır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class DashboardPage : UserControl
    {
        private readonly IInventoryService _service;
        private readonly KpiCard _kpiProducts = new KpiCard();
        private readonly KpiCard _kpiStock = new KpiCard();
        private readonly KpiCard _kpiCritical = new KpiCard();
        private readonly DonutChart _donut = new DonutChart();
        private readonly CardPanel _shelfCard = new CardPanel();
        private readonly CardPanel _stockCard = new CardPanel();
        private readonly CardPanel _movesCard = new CardPanel();
        private readonly ShelfMap _shelfMap = new ShelfMap();
        private readonly MovementList _movementList = new MovementList();
        private readonly StockPanel _stockPanel;
        private readonly ThemedButton _btnNewProduct = new ThemedButton();
        private readonly Label _lblShelfTitle;
        private readonly Label _lblShelfHint;
        private readonly Label _lblMovesTitle;

        public DashboardPage(IInventoryService service, Toaster toaster)
        {
            _service = service;

            DoubleBuffered = true;
            BackColor = AppTheme.Ground;

            _kpiProducts.Title = "Toplam Ürün";
            _kpiStock.Title = "Toplam Stok";
            _kpiStock.Caption = "adet, tüm ürünler";
            _kpiCritical.Title = "Kritik Stok";
            _kpiCritical.Caption = "ürün kritik seviyenin altında";
            _kpiCritical.Danger = true;
            _donut.Title = "Kategori Dağılımı";

            _btnNewProduct.Text = "Yeni Ürün";
            _btnNewProduct.Glyph = ButtonGlyph.Plus;
            _btnNewProduct.Click += OnNewProductClick;

            _lblShelfTitle = UiFactory.CreateLabel("Raf Haritası", AppTheme.BoldFont(12f), AppTheme.Text, AppTheme.Surface);
            _lblShelfHint = UiFactory.CreateLabel(
                "Her kasa bir ürün, doluluk stok miktarını gösterir. İşlem yapmak için bir kasaya tıklayın.",
                AppTheme.TextFont(9.5f), AppTheme.Muted, AppTheme.Surface);
            _lblMovesTitle = UiFactory.CreateLabel("Son Hareketler", AppTheme.BoldFont(11f), AppTheme.Text, AppTheme.Surface);

            _shelfMap.ProductSelected += OnShelfProductSelected;
            _shelfCard.Controls.Add(_lblShelfTitle);
            _shelfCard.Controls.Add(_lblShelfHint);
            _shelfCard.Controls.Add(_shelfMap);

            _stockPanel = new StockPanel(service, toaster);
            _stockCard.Controls.Add(_stockPanel);

            _movesCard.Controls.Add(_lblMovesTitle);
            _movesCard.Controls.Add(_movementList);

            Controls.AddRange(new Control[]
            {
                _btnNewProduct, _kpiProducts, _kpiStock, _kpiCritical, _donut, _shelfCard, _stockCard, _movesCard
            });

            _service.InventoryChanged += OnInventoryChanged;
            RefreshData();
        }

        /// <summary>"Yeni Ürün" butonuna basıldığında tetiklenir; ana form Ürünler ekranını açar.</summary>
        public event EventHandler NewProductRequested;

        private void OnInventoryChanged(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void OnShelfProductSelected(object sender, ProductSelectedEventArgs e)
        {
            _stockPanel.ShowProduct(e.Code);
        }

        private void OnNewProductClick(object sender, EventArgs e)
        {
            EventHandler handler = NewProductRequested;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Tüm özet bilgileri ve görselleri güncel kayıtlardan yeniden hesaplar.</summary>
        private void RefreshData()
        {
            InventorySummary summary = _service.GetSummary();
            List<string> categories = _service.GetCategories();
            IReadOnlyList<Product> products = _service.GetAllProducts();

            _kpiProducts.SetValue(summary.TotalProducts);
            _kpiProducts.Caption = summary.StockByCategory.Count + " kategoride kayıtlı";
            _kpiStock.SetValue(summary.TotalStock);
            _kpiCritical.SetValue(summary.CriticalCount);

            List<ChartSlice> slices = new List<ChartSlice>();

            for (int i = 0; i < categories.Count; i++)
            {
                int stock;

                if (summary.StockByCategory.TryGetValue(categories[i], out stock))
                {
                    slices.Add(new ChartSlice(categories[i], stock, AppTheme.CategoryColor(i)));
                }
            }

            _donut.SetSlices(slices);

            // Seçili ürün silindiyse veya henüz seçim yoksa uygun bir ürün seçilir.
            if (!_service.CodeExists(_stockPanel.ProductCode))
            {
                _stockPanel.ShowProduct(PickDefaultProduct(products));
            }

            _shelfMap.SetProducts(new List<Product>(products), categories);
            _shelfMap.SelectedCode = _stockPanel.ProductCode;
            _movementList.SetItems(_service.GetRecentTransactions(8));
        }

        // Varsayılan seçim: önce kritik seviyenin altındaki ilk ürün, yoksa listedeki ilk ürün.
        private static string PickDefaultProduct(IReadOnlyList<Product> products)
        {
            foreach (Product product in products)
            {
                if (product.IsBelowCriticalLevel)
                {
                    return product.Code;
                }
            }

            return products.Count > 0 ? products[0].Code : string.Empty;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutControls();
        }

        private void LayoutControls()
        {
            int padX = AppTheme.S(24);
            int top = AppTheme.S(18);
            int gap = AppTheme.S(14);
            int width = Width - padX * 2;

            if (width <= 0)
            {
                return;
            }

            _btnNewProduct.SetBounds(Width - padX - AppTheme.S(132), top + AppTheme.S(2), AppTheme.S(132), AppTheme.S(40));

            // Özet kartları ve kategori grafiği
            int y = top + AppTheme.S(44) + gap;
            int kpiHeight = AppTheme.S(104);
            int donutWidth = Math.Max(AppTheme.S(352), (int)(width * 0.34f));
            int cardWidth = (width - donutWidth - gap * 3) / 3;

            _kpiProducts.SetBounds(padX, y, cardWidth, kpiHeight);
            _kpiStock.SetBounds(_kpiProducts.Right + gap, y, cardWidth, kpiHeight);
            _kpiCritical.SetBounds(_kpiStock.Right + gap, y, cardWidth, kpiHeight);
            _donut.SetBounds(_kpiCritical.Right + gap, y, padX + width - _kpiCritical.Right - gap, kpiHeight);

            // Raf haritası ve sağ sütun
            y += kpiHeight + gap;
            int mainHeight = Math.Max(AppTheme.S(120), Height - y - AppTheme.S(18));
            int rightWidth = AppTheme.S(322);
            int cardPad = AppTheme.S(18);

            _shelfCard.SetBounds(padX, y, width - rightWidth - gap, mainHeight);
            _lblShelfTitle.SetBounds(cardPad, AppTheme.S(14), _shelfCard.Width - cardPad * 2, AppTheme.S(22));
            _lblShelfHint.SetBounds(cardPad, AppTheme.S(36), _shelfCard.Width - cardPad * 2, AppTheme.S(18));
            _shelfMap.SetBounds(cardPad, AppTheme.S(66), _shelfCard.Width - cardPad * 2, _shelfCard.Height - AppTheme.S(66) - AppTheme.S(12));

            int stockHeight = Math.Min(StockPanel.ContentHeight + cardPad * 2, mainHeight);
            _stockCard.SetBounds(_shelfCard.Right + gap, y, rightWidth, stockHeight);
            _stockPanel.SetBounds(cardPad, cardPad, rightWidth - cardPad * 2, stockHeight - cardPad * 2);

            int movesHeight = mainHeight - stockHeight - gap;
            _movesCard.Visible = movesHeight >= AppTheme.S(84);
            _movesCard.SetBounds(_stockCard.Left, _stockCard.Bottom + gap, rightWidth, Math.Max(0, movesHeight));
            _lblMovesTitle.SetBounds(cardPad, AppTheme.S(12), rightWidth - cardPad * 2, AppTheme.S(22));
            _movementList.SetBounds(cardPad, AppTheme.S(40), rightWidth - cardPad * 2, Math.Max(0, movesHeight - AppTheme.S(40) - AppTheme.S(10)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackColor);

            int padX = AppTheme.S(24);
            int top = AppTheme.S(18);
            Gfx.Text(g, "Ana Ekran", AppTheme.BoldFont(17f), AppTheme.Text, new Rectangle(padX, top - AppTheme.S(4), Width / 2, AppTheme.S(32)), Gfx.Left);
            Gfx.Text(g, DateTime.Now.ToString("d MMMM yyyy, dddd", TextHelper.Turkish), AppTheme.TextFont(9.5f), AppTheme.Muted,
                new Rectangle(padX, top + AppTheme.S(26), Width / 2, AppTheme.S(18)), Gfx.Left);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service.InventoryChanged -= OnInventoryChanged;
            }

            base.Dispose(disposing);
        }
    }
}
