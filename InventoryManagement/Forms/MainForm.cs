using System;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.Interfaces;
using InventoryManagement.UI;
using InventoryManagement.UI.Controls;
using InventoryManagement.UI.Pages;

namespace InventoryManagement.Forms
{
    /// <summary>
    /// Ana pencere. Kendi başlık çubuğunu ve sol menüsünü çizer, sayfalar arasında geçişi yönetir.
    /// İş mantığına yalnızca IInventoryService arayüzü üzerinden erişir.
    /// </summary>
    public partial class MainForm : Form
    {
        private const int ClassStyleDropShadow = 0x00020000;
        private const int WindowStyleMinimizeBox = 0x00020000;

        private readonly IInventoryService _inventoryService;
        private readonly Toaster _toaster;

        private readonly ThemedButton _btnMinimize = new ThemedButton();
        private readonly ThemedButton _btnMaximize = new ThemedButton();
        private readonly ThemedButton _btnClose = new ThemedButton();
        private readonly NavButton _navDashboard = new NavButton();
        private readonly NavButton _navProducts = new NavButton();
        private readonly NavButton _navMovements = new NavButton();
        private readonly NavButton _navCritical = new NavButton();

        private readonly DashboardPage _dashboardPage;
        private readonly ProductsPage _productsPage;
        private readonly MovementsPage _movementsPage;
        private Control _currentPage;
        private Animator _pageAnimator;

        private bool _dragging;
        private Point _dragOffset;

        private readonly BufferedControl _resizeGrip = new BufferedControl();
        private bool _resizing;
        private Point _resizeStart;
        private Size _resizeStartSize;

        public MainForm(IInventoryService inventoryService)
        {
            if (inventoryService == null)
            {
                throw new ArgumentNullException("inventoryService");
            }

            _inventoryService = inventoryService;

            InitializeComponent();
            ApplyWindowSize();

            _toaster = new Toaster(this);
            BuildTitleBar();
            BuildSidebar();
            BuildResizeGrip();

            // Sayfalar bir kez oluşturulur; menüden seçilen sayfa görünür yapılır.
            _dashboardPage = new DashboardPage(_inventoryService, _toaster);
            _productsPage = new ProductsPage(_inventoryService, _toaster);
            _movementsPage = new MovementsPage(_inventoryService);
            _dashboardPage.NewProductRequested += OnNewProductRequested;

            foreach (Control page in new Control[] { _dashboardPage, _productsPage, _movementsPage })
            {
                page.Visible = false;
                pnlContent.Controls.Add(page);
            }

            _inventoryService.InventoryChanged += OnInventoryChanged;
            UpdateCriticalBadge();
            ShowPage(_dashboardPage, _navDashboard);
        }

        // ---------------------------------------------------------------- Pencere ayarları

        protected override CreateParams CreateParams
        {
            get
            {
                // Kenarlıksız pencereye gölge ve görev çubuğundan küçültme desteği eklenir.
                CreateParams parameters = base.CreateParams;
                parameters.ClassStyle |= ClassStyleDropShadow;
                parameters.Style |= WindowStyleMinimizeBox;
                return parameters;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NativeMethods.UseRoundedCorners(this);
        }

        // Pencere boyutunu ekrana göre ayarlar; küçük ekranlarda çalışma alanına sığdırır.
        private void ApplyWindowSize()
        {
            Rectangle work = Screen.PrimaryScreen.WorkingArea;
            int width = Math.Min(AppTheme.S(1360), work.Width);
            int height = Math.Min(AppTheme.S(860), work.Height);

            MinimumSize = new Size(Math.Min(AppTheme.S(1240), work.Width), Math.Min(AppTheme.S(700), work.Height));
            Size = new Size(width, height);
            Location = new Point(work.X + (work.Width - width) / 2, work.Y + (work.Height - height) / 2);

            pnlTitleBar.Height = AppTheme.S(36);
            pnlSidebar.Width = AppTheme.S(212);
        }

        // ---------------------------------------------------------------- Başlık çubuğu

        private void BuildTitleBar()
        {
            ConfigureCaptionButton(_btnMinimize, ButtonGlyph.Minimize, AppTheme.Surface2);
            ConfigureCaptionButton(_btnMaximize, ButtonGlyph.Maximize, AppTheme.Surface2);
            ConfigureCaptionButton(_btnClose, ButtonGlyph.Close, Color.FromArgb(196, 43, 28));

            _btnMinimize.Click += OnMinimizeClick;
            _btnMaximize.Click += OnMaximizeClick;
            _btnClose.Click += OnCloseClick;

            pnlTitleBar.Paint += OnTitleBarPaint;
            pnlTitleBar.MouseDown += OnTitleBarMouseDown;
            pnlTitleBar.MouseMove += OnTitleBarMouseMove;
            pnlTitleBar.MouseUp += OnTitleBarMouseUp;
            pnlTitleBar.Resize += OnTitleBarResize;
            LayoutCaptionButtons();
        }

        private void ConfigureCaptionButton(ThemedButton button, ButtonGlyph glyph, Color hoverColor)
        {
            button.Kind = ButtonKind.Ghost;
            button.Glyph = glyph;
            button.GhostHoverColor = hoverColor;
            button.CornerRadius = 0;
            button.TabStop = false;
            pnlTitleBar.Controls.Add(button);
        }

        private void LayoutCaptionButtons()
        {
            int width = AppTheme.S(46);
            int height = pnlTitleBar.Height;
            _btnClose.SetBounds(pnlTitleBar.Width - width, 0, width, height);
            _btnMaximize.SetBounds(_btnClose.Left - width, 0, width, height);
            _btnMinimize.SetBounds(_btnMaximize.Left - width, 0, width, height);
        }

        private void OnTitleBarResize(object sender, EventArgs e)
        {
            LayoutCaptionButtons();
        }

        private void OnTitleBarPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);

            // Logo: vurgu renginde kare içinde kasa simgesi
            int size = AppTheme.S(16);
            Rectangle logo = new Rectangle(AppTheme.S(14), (pnlTitleBar.Height - size) / 2, size, size);
            Gfx.FillRounded(g, AppTheme.Accent, logo, AppTheme.S(3));

            using (Pen pen = new Pen(AppTheme.OnAccent, Math.Max(1.3f, 1.4f * AppTheme.Scale)))
            {
                float k = size / 16f;
                g.DrawLines(pen, new[]
                {
                    new PointF(logo.X + 4 * k, logo.Y + 11.5f * k),
                    new PointF(logo.X + 4 * k, logo.Y + 5.5f * k),
                    new PointF(logo.X + 12 * k, logo.Y + 5.5f * k),
                    new PointF(logo.X + 12 * k, logo.Y + 11.5f * k)
                });
                g.DrawLine(pen, logo.X + 4 * k, logo.Y + 8.5f * k, logo.X + 12 * k, logo.Y + 8.5f * k);
            }

            Gfx.Text(g, "DEPO KONTROL MERKEZİ", AppTheme.NumberFont(9.75f, true), AppTheme.TextSoft,
                new Rectangle(logo.Right + AppTheme.S(10), 0, AppTheme.S(300), pnlTitleBar.Height), Gfx.Left);

            using (Pen line = new Pen(AppTheme.Surface2))
            {
                g.DrawLine(line, 0, pnlTitleBar.Height - 1, pnlTitleBar.Width, pnlTitleBar.Height - 1);
            }
        }

        // Başlık çubuğundan sürükleyerek pencere taşınır; çift tıklama ekranı kaplar.
        private void OnTitleBarMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            if (e.Clicks == 2)
            {
                ToggleMaximize();
                return;
            }

            _dragging = WindowState == FormWindowState.Normal;
            _dragOffset = e.Location;
        }

        private void OnTitleBarMouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                Point screen = pnlTitleBar.PointToScreen(e.Location);
                Location = new Point(screen.X - _dragOffset.X - pnlTitleBar.Left, screen.Y - _dragOffset.Y - pnlTitleBar.Top);
            }
        }

        private void OnTitleBarMouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void OnMinimizeClick(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void OnMaximizeClick(object sender, EventArgs e)
        {
            ToggleMaximize();
        }

        private void OnCloseClick(object sender, EventArgs e)
        {
            Close();
        }

        private void ToggleMaximize()
        {
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                // Kenarlıksız pencere görev çubuğunu kapatmasın diye çalışma alanıyla sınırlanır.
                MaximizedBounds = Screen.FromControl(this).WorkingArea;
                WindowState = FormWindowState.Maximized;
            }
        }

        // ---------------------------------------------------------------- Boyutlandırma tutamağı

        // Kenarlıksız pencere, sağ alt köşedeki tutamaktan sürüklenerek boyutlandırılır.
        private void BuildResizeGrip()
        {
            int size = AppTheme.S(16);
            _resizeGrip.Size = new Size(size, size);
            _resizeGrip.BackColor = AppTheme.Ground;
            _resizeGrip.Cursor = Cursors.SizeNWSE;
            _resizeGrip.Paint += OnResizeGripPaint;
            _resizeGrip.MouseDown += OnResizeGripMouseDown;
            _resizeGrip.MouseMove += OnResizeGripMouseMove;
            _resizeGrip.MouseUp += OnResizeGripMouseUp;
            pnlContent.Controls.Add(_resizeGrip);
            LayoutResizeGrip();
        }

        private void LayoutResizeGrip()
        {
            _resizeGrip.Location = new Point(pnlContent.Width - _resizeGrip.Width, pnlContent.Height - _resizeGrip.Height);
            _resizeGrip.Visible = WindowState == FormWindowState.Normal;
        }

        private void OnResizeGripPaint(object sender, PaintEventArgs e)
        {
            Gfx.Prepare(e.Graphics);
            int size = _resizeGrip.Width;

            using (Pen pen = new Pen(AppTheme.LineStrong, Math.Max(1.2f, 1.3f * AppTheme.Scale)))
            {
                for (int i = 1; i <= 3; i++)
                {
                    int offset = i * size / 4;
                    e.Graphics.DrawLine(pen, size - offset, size - 2, size - 2, size - offset);
                }
            }
        }

        private void OnResizeGripMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _resizing = true;
                _resizeStart = Cursor.Position;
                _resizeStartSize = Size;
            }
        }

        private void OnResizeGripMouseMove(object sender, MouseEventArgs e)
        {
            if (!_resizing)
            {
                return;
            }

            Point now = Cursor.Position;
            int width = Math.Max(MinimumSize.Width, _resizeStartSize.Width + now.X - _resizeStart.X);
            int height = Math.Max(MinimumSize.Height, _resizeStartSize.Height + now.Y - _resizeStart.Y);
            Size = new Size(width, height);
        }

        private void OnResizeGripMouseUp(object sender, MouseEventArgs e)
        {
            _resizing = false;
        }

        // ---------------------------------------------------------------- Sol menü

        private void BuildSidebar()
        {
            ConfigureNavButton(_navDashboard, "Ana Ekran", NavIcon.Dashboard, 0);
            ConfigureNavButton(_navProducts, "Ürünler", NavIcon.Products, 1);
            ConfigureNavButton(_navMovements, "Stok Hareketleri", NavIcon.Movements, 2);
            ConfigureNavButton(_navCritical, "Kritik Stok", NavIcon.Critical, 3);

            _navDashboard.Click += OnNavDashboardClick;
            _navProducts.Click += OnNavProductsClick;
            _navMovements.Click += OnNavMovementsClick;
            _navCritical.Click += OnNavCriticalClick;
            pnlSidebar.Paint += OnSidebarPaint;
        }

        private void ConfigureNavButton(NavButton button, string text, NavIcon icon, int index)
        {
            int margin = AppTheme.S(12);
            int height = AppTheme.S(42);
            button.Text = text;
            button.Icon = icon;
            button.SetBounds(margin, AppTheme.S(16) + index * (height + AppTheme.S(6)), pnlSidebar.Width - margin * 2, height);
            pnlSidebar.Controls.Add(button);
        }

        private void OnSidebarPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            int margin = AppTheme.S(12);
            int bottom = pnlSidebar.Height;

            using (Pen line = new Pen(AppTheme.Surface2))
            {
                g.DrawLine(line, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, bottom);
                g.DrawLine(line, margin, bottom - AppTheme.S(64), pnlSidebar.Width - margin, bottom - AppTheme.S(64));
            }

            Gfx.Text(g, "Muhiddin Talha Yılmaz", AppTheme.BoldFont(9.75f), AppTheme.Text,
                new Rectangle(margin * 2, bottom - AppTheme.S(52), pnlSidebar.Width - margin * 3, AppTheme.S(20)), Gfx.Left);
            Gfx.Text(g, "24083002 · BGT331", AppTheme.TextFont(9f), AppTheme.Muted,
                new Rectangle(margin * 2, bottom - AppTheme.S(32), pnlSidebar.Width - margin * 3, AppTheme.S(18)), Gfx.Left);
        }

        private void OnNavDashboardClick(object sender, EventArgs e)
        {
            ShowPage(_dashboardPage, _navDashboard);
        }

        private void OnNavProductsClick(object sender, EventArgs e)
        {
            _productsPage.SetCriticalFilter(false);
            ShowPage(_productsPage, _navProducts);
        }

        private void OnNavMovementsClick(object sender, EventArgs e)
        {
            ShowPage(_movementsPage, _navMovements);
        }

        private void OnNavCriticalClick(object sender, EventArgs e)
        {
            // Kritik stok görünümü, Ürünler ekranının filtrelenmiş halidir.
            _productsPage.SetCriticalFilter(true);
            ShowPage(_productsPage, _navCritical);
        }

        private void OnNewProductRequested(object sender, EventArgs e)
        {
            _productsPage.SetCriticalFilter(false);
            ShowPage(_productsPage, _navProducts);
            _productsPage.BeginNewProduct();
        }

        // ---------------------------------------------------------------- Sayfa geçişi

        /// <summary>İstenen sayfayı gösterir ve menüde ilgili butonu seçili yapar.</summary>
        private void ShowPage(Control page, NavButton navButton)
        {
            foreach (NavButton button in new[] { _navDashboard, _navProducts, _navMovements, _navCritical })
            {
                button.Selected = button == navButton;
            }

            if (_currentPage == page)
            {
                return;
            }

            if (_currentPage != null)
            {
                _currentPage.Visible = false;
            }

            _currentPage = page;
            page.Bounds = pnlContent.ClientRectangle;
            page.Visible = true;
            page.BringToFront();
            _resizeGrip.BringToFront();

            // Yeni sayfa sağdan kısa bir kayma hareketiyle yerine oturur.
            if (_pageAnimator != null)
            {
                _pageAnimator.Dispose();
            }

            int offset = AppTheme.S(28);
            _pageAnimator = new Animator(190, delegate(float progress)
            {
                page.Left = (int)(offset * (1f - progress));
            });
            _pageAnimator.Start();
        }

        private void pnlContent_Resize(object sender, EventArgs e)
        {
            if (_currentPage != null)
            {
                _currentPage.Bounds = pnlContent.ClientRectangle;
            }

            LayoutResizeGrip();
        }

        private void OnInventoryChanged(object sender, EventArgs e)
        {
            UpdateCriticalBadge();
        }

        // Menüdeki "Kritik Stok" rozetinde güncel kritik ürün sayısını gösterir.
        private void UpdateCriticalBadge()
        {
            int count = _inventoryService.GetSummary().CriticalCount;
            _navCritical.BadgeText = count > 0 ? count.ToString() : string.Empty;
        }
    }
}
