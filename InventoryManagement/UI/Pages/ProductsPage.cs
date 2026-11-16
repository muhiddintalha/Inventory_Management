using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using InventoryManagement.Helpers;
using InventoryManagement.Interfaces;
using InventoryManagement.Models;
using InventoryManagement.UI.Controls;

namespace InventoryManagement.UI.Pages
{
    /// <summary>
    /// Ürünler ekranı: arama, kategori filtresi ve kritik stok filtresiyle ürün tablosu;
    /// sağda seçili ürünün bilgi formu ve stok işlemi paneli.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ProductsPage : UserControl
    {
        private readonly IInventoryService _service;
        private readonly TextBox _txtSearch;
        private readonly InputFrame _searchFrame;
        private readonly ThemedComboBox _cmbCategory = new ThemedComboBox();
        private readonly InputFrame _categoryFrame;
        private readonly ThemedCheckBox _chkCritical = new ThemedCheckBox();
        private readonly ThemedButton _btnNew = new ThemedButton();
        private readonly CardPanel _gridCard = new CardPanel();
        private readonly ThemedDataGridView _grid = new ThemedDataGridView();
        private readonly Label _lblEmpty;
        private readonly CardPanel _drawer = new CardPanel();
        private readonly ThemedButton _tabInfo = new ThemedButton();
        private readonly ThemedButton _tabStock = new ThemedButton();
        private readonly ProductEditor _editor;
        private readonly StockPanel _stockPanel;
        private string _countText = string.Empty;
        private bool _refreshing;
        private bool _showStockTab;
        private bool _newMode;

        public ProductsPage(IInventoryService service, Toaster toaster)
        {
            _service = service;

            DoubleBuffered = true;
            BackColor = AppTheme.Ground;

            // Arama ve filtre araçları
            _txtSearch = UiFactory.CreateTextBox(false);
            _txtSearch.TextChanged += OnFilterChanged;
            _txtSearch.HandleCreated += OnSearchHandleCreated;
            _searchFrame = new InputFrame(_txtSearch);
            _searchFrame.ShowSearchIcon = true;

            _cmbCategory.SelectedIndexChanged += OnFilterChanged;
            _categoryFrame = new InputFrame(_cmbCategory);

            _chkCritical.Text = "Yalnızca kritik stok";
            _chkCritical.CheckedChanged += OnFilterChanged;

            _btnNew.Text = "Yeni Ürün";
            _btnNew.Glyph = ButtonGlyph.Plus;
            _btnNew.Click += OnNewClick;

            // Ürün tablosu
            AddColumn("colCode", "KOD", 62, false);
            AddColumn("colName", "ÜRÜN ADI", 144, false);
            AddColumn("colCategory", "KATEGORİ", 74, false);
            AddColumn("colPrice", "BİRİM FİYAT", 76, true);
            AddColumn("colStock", "STOK", 98, false);
            AddColumn("colStatus", "DURUM", 104, false);
            _grid.Columns["colCode"].DefaultCellStyle.Font = AppTheme.NumberFont(10f, false);
            _grid.Columns["colCode"].DefaultCellStyle.ForeColor = AppTheme.TextSoft;
            _grid.Columns["colCategory"].DefaultCellStyle.ForeColor = AppTheme.TextSoft;
            _grid.Columns["colPrice"].DefaultCellStyle.Font = AppTheme.NumberFont(10.5f, false);
            _grid.SelectionChanged += OnGridSelectionChanged;
            _grid.CellPainting += OnGridCellPainting;

            _lblEmpty = UiFactory.CreateLabel("Bu arama ve filtreyle eşleşen ürün yok.", AppTheme.TextFont(10.5f), AppTheme.Muted, AppTheme.Surface);
            _lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            _lblEmpty.Visible = false;

            _gridCard.Controls.Add(_lblEmpty);
            _gridCard.Controls.Add(_grid);

            // Sağ panel: iki sekme
            _tabInfo.Text = "Ürün Bilgileri";
            _tabInfo.Click += OnInfoTabClick;
            _tabStock.Text = "Stok İşlemi";
            _tabStock.Click += OnStockTabClick;

            _editor = new ProductEditor(service, toaster);
            _editor.ProductSaved += OnProductSaved;
            _stockPanel = new StockPanel(service, toaster);

            _drawer.Controls.Add(_tabInfo);
            _drawer.Controls.Add(_tabStock);
            _drawer.Controls.Add(_editor);
            _drawer.Controls.Add(_stockPanel);

            Controls.AddRange(new Control[] { _btnNew, _searchFrame, _categoryFrame, _chkCritical, _gridCard, _drawer });

            FillCategoryFilter();
            _service.InventoryChanged += OnInventoryChanged;
            RefreshGrid(null);
            UpdateTabs();
        }

        private void AddColumn(string name, string header, int weight, bool alignRight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

            if (alignRight)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.DefaultCellStyle.Padding = new Padding(0, 0, AppTheme.S(14), 0);
                column.HeaderCell.Style.Padding = new Padding(0, 0, AppTheme.S(14), 0);
            }

            _grid.Columns.Add(column);
        }

        // ---------------------------------------------------------------- Dışarıdan kullanılan metotlar

        /// <summary>
        /// Soldaki menüden gelindiğinde filtreleri sıfırlar: arama metni ve kategori temizlenir,
        /// kritik stok filtresi istenen duruma getirilir. Böylece önceki aramadan kalan metin
        /// yeni görünümü boş bırakmaz.
        /// </summary>
        public void ResetFilters(bool onlyCritical)
        {
            _refreshing = true;
            _txtSearch.Text = string.Empty;
            _cmbCategory.SelectedIndex = 0;
            _chkCritical.Checked = onlyCritical;
            _refreshing = false;

            RefreshGrid(null);
        }

        /// <summary>Formu yeni ürün girişi için hazırlar.</summary>
        public void BeginNewProduct()
        {
            _newMode = true;
            _refreshing = true;
            _grid.ClearSelection();
            _refreshing = false;

            _editor.BeginNew();
            _stockPanel.ShowProduct(string.Empty);
            _showStockTab = false;
            UpdateTabs();
        }

        // ---------------------------------------------------------------- Tabloyu doldurma

        private void FillCategoryFilter()
        {
            string selected = _cmbCategory.SelectedItem as string;
            _refreshing = true;
            _cmbCategory.Items.Clear();
            _cmbCategory.Items.Add(ProductCategories.All);

            foreach (string category in _service.GetCategories())
            {
                _cmbCategory.Items.Add(category);
            }

            int index = selected != null ? _cmbCategory.Items.IndexOf(selected) : 0;
            _cmbCategory.SelectedIndex = index >= 0 ? index : 0;
            _refreshing = false;
        }

        /// <summary>
        /// Arama metni ve filtrelere uyan ürünleri tabloya yazar.
        /// preferredCode verilirse o ürün, verilmezse önceki seçim korunur.
        /// </summary>
        private void RefreshGrid(string preferredCode)
        {
            string selectedCode = preferredCode ?? GetSelectedCode();
            string category = _cmbCategory.SelectedItem as string;
            List<Product> products = _service.SearchProducts(_txtSearch.Text, category, _chkCritical.Checked);

            _refreshing = true;
            _grid.Rows.Clear();

            foreach (Product product in products)
            {
                int index = _grid.Rows.Add(
                    product.Code,
                    product.Name,
                    product.Category,
                    TextHelper.FormatMoney(product.UnitPrice),
                    product.Quantity,
                    StockStatusText.ToText(product.GetStatus()));
                _grid.Rows[index].Tag = product;
            }

            _grid.ClearSelection();
            // Kullanıcı yeni ürün girerken tablo yenilenirse form boşaltılmaz.
            bool keepNewMode = _newMode && preferredCode == null;
            DataGridViewRow target = null;

            foreach (DataGridViewRow row in _grid.Rows)
            {
                Product product = row.Tag as Product;

                if (product != null && product.Code == selectedCode)
                {
                    target = row;
                    break;
                }
            }

            if (target == null && _grid.Rows.Count > 0 && !keepNewMode)
            {
                target = _grid.Rows[0];
            }

            if (target != null)
            {
                target.Selected = true;
                _grid.CurrentCell = target.Cells[0];
            }

            _refreshing = false;

            int total = _service.GetAllProducts().Count;
            _countText = products.Count == total
                ? TextHelper.FormatNumber(total) + " kayıtlı ürün"
                : TextHelper.FormatNumber(total) + " üründen " + TextHelper.FormatNumber(products.Count) + " tanesi gösteriliyor";
            _lblEmpty.Visible = products.Count == 0;
            Invalidate();

            if (!keepNewMode)
            {
                LoadSelection();
            }
        }

        private string GetSelectedCode()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                return null;
            }

            Product product = _grid.SelectedRows[0].Tag as Product;
            return product != null ? product.Code : null;
        }

        // Tabloda seçili ürünü sağdaki forma ve stok paneline yükler.
        private void LoadSelection()
        {
            Product product = _grid.SelectedRows.Count > 0 ? _grid.SelectedRows[0].Tag as Product : null;

            if (product == null)
            {
                _editor.BeginNew();
                _stockPanel.ShowProduct(string.Empty);
                _showStockTab = false;
            }
            else
            {
                _newMode = false;
                _editor.LoadProduct(product);
                _stockPanel.ShowProduct(product.Code);
            }

            UpdateTabs();
        }

        // ---------------------------------------------------------------- Olaylar

        private void OnSearchHandleCreated(object sender, EventArgs e)
        {
            NativeMethods.SetCueBanner(_txtSearch, "Ürün adı veya kodu ile ara");
        }

        private void OnInventoryChanged(object sender, EventArgs e)
        {
            if (_cmbCategory.Items.Count != _service.GetCategories().Count + 1)
            {
                FillCategoryFilter();
            }

            RefreshGrid(null);
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            if (!_refreshing)
            {
                RefreshGrid(null);
            }
        }

        private void OnGridSelectionChanged(object sender, EventArgs e)
        {
            if (!_refreshing)
            {
                LoadSelection();
            }
        }

        private void OnNewClick(object sender, EventArgs e)
        {
            BeginNewProduct();
        }

        private void OnProductSaved(object sender, ProductSelectedEventArgs e)
        {
            RefreshGrid(e.Code);
        }

        private void OnInfoTabClick(object sender, EventArgs e)
        {
            _showStockTab = false;
            UpdateTabs();
        }

        private void OnStockTabClick(object sender, EventArgs e)
        {
            _showStockTab = true;
            UpdateTabs();
        }

        private void UpdateTabs()
        {
            _tabStock.Enabled = !_editor.IsNewMode;
            _tabInfo.Kind = _showStockTab ? ButtonKind.Ghost : ButtonKind.Outline;
            _tabStock.Kind = _showStockTab ? ButtonKind.Outline : ButtonKind.Ghost;
            _editor.Visible = !_showStockTab;
            _stockPanel.Visible = _showStockTab;
        }

        /// <summary>
        /// "Stok" sütununda seviye çubuğunu, "Durum" sütununda renkli rozeti çizer.
        /// Diğer sütunlar tablonun kendi çizimiyle gösterilir.
        /// </summary>
        private void OnGridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            Product product = _grid.Rows[e.RowIndex].Tag as Product;
            string column = _grid.Columns[e.ColumnIndex].Name;

            if (product == null || (column != "colStock" && column != "colStatus"))
            {
                return;
            }

            bool selected = _grid.Rows[e.RowIndex].Selected;
            Graphics g = e.Graphics;
            Rectangle bounds = e.CellBounds;

            // Hücre zemini ve alt çizgisi, satırın seçili olup olmamasına göre boyanır.
            using (SolidBrush back = new SolidBrush(selected ? AppTheme.SurfaceHover : AppTheme.Surface))
            using (Pen gridLine = new Pen(_grid.GridColor))
            {
                g.FillRectangle(back, bounds);
                g.DrawLine(gridLine, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            }

            GraphicsState state = g.Save();
            Gfx.Prepare(g);

            if (column == "colStock")
            {
                bool critical = product.IsBelowCriticalLevel;
                float ratio = product.CriticalLevel > 0
                    ? Math.Min(1f, product.Quantity / (product.CriticalLevel * 5f))
                    : (product.Quantity > 0 ? 1f : 0f);

                int numberWidth = AppTheme.S(46);
                int barHeight = AppTheme.S(8);
                Rectangle bar = new Rectangle(bounds.X + AppTheme.S(8), bounds.Y + (bounds.Height - barHeight) / 2,
                    Math.Max(AppTheme.S(20), bounds.Width - numberWidth - AppTheme.S(20)), barHeight);

                Gfx.FillRounded(g, AppTheme.Ground, bar, barHeight / 2);
                int fillWidth = (int)(bar.Width * ratio);

                if (fillWidth > 0)
                {
                    Gfx.FillRounded(g, critical ? AppTheme.Danger : AppTheme.Accent,
                        new Rectangle(bar.X, bar.Y, Math.Max(barHeight, fillWidth), barHeight), barHeight / 2);
                }

                using (Pen marker = new Pen(AppTheme.Text))
                {
                    int x = bar.X + (int)(bar.Width * 0.2f);
                    g.DrawLine(marker, x, bar.Y - AppTheme.S(2), x, bar.Bottom + AppTheme.S(2));
                }

                Gfx.Text(g, TextHelper.FormatNumber(product.Quantity), AppTheme.NumberFont(10.5f, true),
                    critical ? AppTheme.DangerText : AppTheme.Text,
                    new Rectangle(bounds.Right - numberWidth - AppTheme.S(6), bounds.Y, numberWidth, bounds.Height), Gfx.Right);
            }
            else
            {
                // GetStatus çağrısı ürünün gerçek türüne göre çalışır (çok biçimlilik).
                StockStatus status = product.GetStatus();
                string text = StockStatusText.ToText(status);
                Color fore;
                Color border;
                Color back;
                UiFactory.ResolveStatusColors(status, out fore, out border, out back);

                Font font = AppTheme.BoldFont(8.75f);
                int badgeWidth = Gfx.MeasureWidth(g, text, font) + AppTheme.S(16);
                Rectangle badge = new Rectangle(bounds.X + AppTheme.S(8), bounds.Y + (bounds.Height - AppTheme.S(22)) / 2, badgeWidth, AppTheme.S(22));

                if (!back.IsEmpty)
                {
                    Gfx.FillRounded(g, back, badge, AppTheme.S(4));
                }

                Gfx.DrawRounded(g, border, badge, AppTheme.S(4), 1f);
                Gfx.Text(g, text, font, fore, badge, Gfx.Center);
            }

            g.Restore(state);
            e.Handled = true;
        }

        // ---------------------------------------------------------------- Yerleşim ve çizim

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
            int drawerWidth = AppTheme.S(336);
            int leftWidth = Width - padX * 2 - drawerWidth - gap;

            if (leftWidth <= 0)
            {
                return;
            }

            _btnNew.SetBounds(padX + leftWidth - AppTheme.S(132), top + AppTheme.S(2), AppTheme.S(132), AppTheme.S(40));

            // Araç çubuğu
            int y = top + AppTheme.S(44) + gap;
            int toolHeight = AppTheme.S(36);
            int checkWidth = AppTheme.S(178);
            int categoryWidth = AppTheme.S(170);
            _chkCritical.SetBounds(padX + leftWidth - checkWidth, y, checkWidth, toolHeight);
            _categoryFrame.SetBounds(_chkCritical.Left - AppTheme.S(10) - categoryWidth, y, categoryWidth, toolHeight);
            _searchFrame.SetBounds(padX, y, _categoryFrame.Left - AppTheme.S(10) - padX, toolHeight);

            // Tablo
            y += toolHeight + gap;
            _gridCard.SetBounds(padX, y, leftWidth, Math.Max(AppTheme.S(100), Height - y - AppTheme.S(18)));
            _grid.SetBounds(AppTheme.S(6), AppTheme.S(4), _gridCard.Width - AppTheme.S(12), _gridCard.Height - AppTheme.S(10));
            _lblEmpty.SetBounds(AppTheme.S(6), AppTheme.S(60), _gridCard.Width - AppTheme.S(12), AppTheme.S(60));

            // Sağ panel
            int cardPad = AppTheme.S(18);
            _drawer.SetBounds(padX + leftWidth + gap, top, drawerWidth, Math.Max(AppTheme.S(100), Height - top - AppTheme.S(18)));
            int inner = drawerWidth - cardPad * 2;
            int tabWidth = (inner - AppTheme.S(8)) / 2;
            _tabInfo.SetBounds(cardPad, cardPad, tabWidth, AppTheme.S(34));
            _tabStock.SetBounds(cardPad + inner - tabWidth, cardPad, tabWidth, AppTheme.S(34));

            int contentTop = cardPad + AppTheme.S(34) + AppTheme.S(16);
            int contentHeight = Math.Max(0, _drawer.Height - contentTop - cardPad);
            _editor.SetBounds(cardPad, contentTop, inner, contentHeight);
            _stockPanel.SetBounds(cardPad, contentTop, inner, Math.Min(contentHeight, StockPanel.ContentHeight));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackColor);

            int padX = AppTheme.S(24);
            int top = AppTheme.S(18);
            Gfx.Text(g, "Ürünler", AppTheme.BoldFont(17f), AppTheme.Text, new Rectangle(padX, top - AppTheme.S(4), Width / 3, AppTheme.S(32)), Gfx.Left);
            Gfx.Text(g, _countText, AppTheme.TextFont(9.5f), AppTheme.Muted, new Rectangle(padX, top + AppTheme.S(26), Width / 2, AppTheme.S(18)), Gfx.Left);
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
