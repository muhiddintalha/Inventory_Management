using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.Exceptions;
using InventoryManagement.Forms;
using InventoryManagement.Helpers;
using InventoryManagement.Interfaces;
using InventoryManagement.Models;
using InventoryManagement.Services;
using InventoryManagement.UI.Controls;

namespace InventoryManagement.UI.Pages
{
    /// <summary>
    /// Ürün ekleme ve güncelleme formu. Girdileri doğrular, hataları form üzerinde gösterir
    /// ve kaydı IInventoryService üzerinden yapar. Silme işlemi de buradan başlatılır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ProductEditor : UserControl
    {
        private const int StandardTypeIndex = 0;
        private const int PerishableTypeIndex = 1;

        private readonly IInventoryService _service;
        private readonly Toaster _toaster;

        private readonly Label _lblTitle;
        private readonly Label _lblHint;
        private readonly Label _lblCode;
        private readonly Label _lblName;
        private readonly Label _lblCategory;
        private readonly Label _lblType;
        private readonly Label _lblPrice;
        private readonly Label _lblCritical;
        private readonly Label _lblExpiry;
        private readonly Label _lblNote;
        private readonly Label _lblError;

        private readonly TextBox _txtCode;
        private readonly TextBox _txtName;
        private readonly TextBox _txtPrice;
        private readonly TextBox _txtExpiry;
        private readonly TextBox _txtTypeInfo;
        private readonly ThemedComboBox _cmbCategory = new ThemedComboBox();
        private readonly ThemedComboBox _cmbType = new ThemedComboBox();
        private readonly NumericUpDown _nudCritical;

        private readonly InputFrame _frameCode;
        private readonly InputFrame _frameName;
        private readonly InputFrame _frameCategory;
        private readonly InputFrame _frameType;
        private readonly InputFrame _frameTypeInfo;
        private readonly InputFrame _framePrice;
        private readonly InputFrame _frameCritical;
        private readonly InputFrame _frameExpiry;

        private readonly ThemedButton _btnSave = new ThemedButton();
        private readonly ThemedButton _btnDelete = new ThemedButton();

        private bool _isNew = true;
        private string _editingCode = string.Empty;

        public ProductEditor(IInventoryService service, Toaster toaster)
        {
            _service = service;
            _toaster = toaster;

            DoubleBuffered = true;
            BackColor = AppTheme.Surface;

            _lblTitle = UiFactory.CreateLabel("Yeni Ürün", AppTheme.BoldFont(12.5f), AppTheme.Text, BackColor);
            _lblHint = UiFactory.CreateLabel(string.Empty, AppTheme.TextFont(9.5f), AppTheme.Muted, BackColor);
            _lblCode = CreateFieldLabel("Ürün Kodu");
            _lblName = CreateFieldLabel("Ürün Adı");
            _lblCategory = CreateFieldLabel("Kategori");
            _lblType = CreateFieldLabel("Ürün Tipi");
            _lblPrice = CreateFieldLabel("Birim Fiyat (₺)");
            _lblCritical = CreateFieldLabel("Kritik Seviye");
            _lblExpiry = CreateFieldLabel("Son Kullanma Tarihi (gg.aa.yyyy)");

            _lblNote = UiFactory.CreateLabel(string.Empty, AppTheme.TextFont(9.25f), AppTheme.Muted, AppTheme.Ground);
            _lblNote.Padding = new Padding(AppTheme.S(10), 0, AppTheme.S(8), 0);

            _lblError = UiFactory.CreateLabel(string.Empty, AppTheme.TextFont(9.5f), AppTheme.DangerText, BackColor);
            _lblError.TextAlign = ContentAlignment.TopLeft;
            _lblError.Visible = false;

            _txtCode = UiFactory.CreateTextBox(true);
            _txtCode.MaxLength = Product.MaxCodeLength;
            _txtName = UiFactory.CreateTextBox(false);
            _txtName.MaxLength = 60;
            _txtPrice = UiFactory.CreateTextBox(true);
            _txtPrice.MaxLength = 14;
            _txtExpiry = UiFactory.CreateTextBox(true);
            _txtExpiry.MaxLength = 10;
            _txtTypeInfo = UiFactory.CreateTextBox(false);
            _txtTypeInfo.ReadOnly = true;
            _txtTypeInfo.ForeColor = AppTheme.Muted;
            _txtTypeInfo.TabStop = false;
            _nudCritical = UiFactory.CreateNumeric(0, 100000, 10);
            _nudCritical.TextAlign = HorizontalAlignment.Left;

            _cmbType.Items.Add("Standart");
            _cmbType.Items.Add("Son kullanma tarihli");
            _cmbType.SelectedIndexChanged += OnTypeChanged;

            _frameCode = new InputFrame(_txtCode);
            _frameName = new InputFrame(_txtName);
            _frameCategory = new InputFrame(_cmbCategory);
            _frameType = new InputFrame(_cmbType);
            _frameTypeInfo = new InputFrame(_txtTypeInfo);
            _txtTypeInfo.ForeColor = AppTheme.Muted;
            _framePrice = new InputFrame(_txtPrice);
            _frameCritical = new InputFrame(_nudCritical);
            _frameExpiry = new InputFrame(_txtExpiry);

            _btnSave.Text = "Kaydet";
            _btnSave.Kind = ButtonKind.Primary;
            _btnSave.Click += OnSaveClick;

            _btnDelete.Text = "Sil";
            _btnDelete.Kind = ButtonKind.DangerOutline;
            _btnDelete.Click += OnDeleteClick;

            Controls.AddRange(new Control[]
            {
                _lblTitle, _lblHint,
                _lblCode, _frameCode,
                _lblName, _frameName,
                _lblCategory, _frameCategory, _lblType, _frameType, _frameTypeInfo,
                _lblPrice, _framePrice, _lblCritical, _frameCritical,
                _lblExpiry, _frameExpiry,
                _lblNote, _lblError, _btnSave, _btnDelete
            });

            _service.InventoryChanged += OnInventoryChanged;
            BeginNew();
        }

        /// <summary>Ürün eklendiğinde veya güncellendiğinde tetiklenir.</summary>
        public event EventHandler<ProductSelectedEventArgs> ProductSaved;

        /// <summary>Formda yeni ürün girişi yapılıyorsa true.</summary>
        public bool IsNewMode
        {
            get { return _isNew; }
        }

        private Label CreateFieldLabel(string text)
        {
            return UiFactory.CreateLabel(text, AppTheme.TextFont(9.5f), AppTheme.TextSoft, BackColor);
        }

        // ---------------------------------------------------------------- Formu doldurma

        /// <summary>Formu boşaltır ve yeni ürün girişi moduna geçirir.</summary>
        public void BeginNew()
        {
            _isNew = true;
            _editingCode = string.Empty;
            FillCategories(null);

            _lblTitle.Text = "Yeni Ürün";
            _lblHint.Text = "Ürün kodu benzersiz olmalıdır.";
            _txtCode.Text = string.Empty;
            _txtCode.ReadOnly = false;
            _txtCode.ForeColor = AppTheme.Text;
            _txtName.Text = string.Empty;
            _txtPrice.Text = string.Empty;
            _txtExpiry.Text = string.Empty;
            _nudCritical.Value = 10;
            _cmbType.SelectedIndex = StandardTypeIndex;
            _frameType.Visible = true;
            _frameTypeInfo.Visible = false;
            _lblNote.Text = "Yeni ürün 0 stokla açılır. Miktar, stok girişiyle artırılır.";
            _btnDelete.Visible = false;

            ClearError();
            LayoutFields();
        }

        /// <summary>Formu seçilen ürünün bilgileriyle doldurur ve güncelleme moduna geçirir.</summary>
        public void LoadProduct(Product product)
        {
            if (product == null)
            {
                BeginNew();
                return;
            }

            _isNew = false;
            _editingCode = product.Code;
            FillCategories(product.Category);

            _lblTitle.Text = "Ürünü Düzenle";
            _lblHint.Text = "Ürün kodu ve tipi kayıttan sonra değiştirilemez.";
            _txtCode.Text = product.Code;
            _txtCode.ReadOnly = true;
            _txtCode.ForeColor = AppTheme.Muted;
            _txtName.Text = product.Name;
            _txtPrice.Text = product.UnitPrice.ToString("0.00", TextHelper.Turkish);
            _nudCritical.Value = Math.Min(_nudCritical.Maximum, product.CriticalLevel);

            // Ürünün gerçek türüne göre form alanları ayarlanır.
            PerishableProduct perishable = product as PerishableProduct;
            _cmbType.SelectedIndex = perishable != null ? PerishableTypeIndex : StandardTypeIndex;

            // Ürün tipi sonradan değişmediği için seçim kutusu yerine salt okunur alan gösterilir.
            _txtTypeInfo.Text = product.TypeName;
            _frameType.Visible = false;
            _frameTypeInfo.Visible = true;
            _txtExpiry.Text = perishable != null ? perishable.ExpiryDate.ToString("dd.MM.yyyy") : string.Empty;

            _btnDelete.Visible = true;
            UpdateStockNote();
            ClearError();
            LayoutFields();
        }

        private void FillCategories(string selected)
        {
            List<string> categories = _service.GetCategories();
            _cmbCategory.Items.Clear();

            foreach (string category in categories)
            {
                _cmbCategory.Items.Add(category);
            }

            int index = selected != null ? _cmbCategory.Items.IndexOf(selected) : 0;
            _cmbCategory.SelectedIndex = index >= 0 ? index : 0;
        }

        private void UpdateStockNote()
        {
            if (_isNew || !_service.CodeExists(_editingCode))
            {
                return;
            }

            Product product = _service.GetProduct(_editingCode);
            _lblNote.Text = "Mevcut stok: " + TextHelper.FormatNumber(product.Quantity)
                + " adet. Miktar yalnızca stok girişi ve çıkışıyla değişir.";
        }

        // ---------------------------------------------------------------- Olaylar

        private void OnInventoryChanged(object sender, EventArgs e)
        {
            UpdateStockNote();
        }

        private void OnTypeChanged(object sender, EventArgs e)
        {
            // Son kullanma tarihi alanı yalnızca ilgili ürün tipinde görünür.
            LayoutFields();
        }

        /// <summary>
        /// Formdaki bilgileri doğrular ve ürünü ekler ya da günceller.
        /// Geçersiz girdide hata mesajı form üzerinde gösterilir; kayıt yapılmaz.
        /// </summary>
        private void OnSaveClick(object sender, EventArgs e)
        {
            ClearError();

            try
            {
                string name = InputValidator.RequireText(_txtName.Text, "Ürün adı");
                string category = InputValidator.RequireText(_cmbCategory.Text, "Kategori");
                decimal price = InputValidator.ParsePrice(_txtPrice.Text);
                int criticalLevel = (int)_nudCritical.Value;
                bool isPerishable = _cmbType.SelectedIndex == PerishableTypeIndex;
                DateTime? expiryDate = null;

                if (isPerishable)
                {
                    expiryDate = InputValidator.ParseDate(_txtExpiry.Text, "Son kullanma tarihi");
                }

                string savedCode;

                if (_isNew)
                {
                    string code = InputValidator.RequireText(_txtCode.Text, "Ürün kodu");
                    Product product;

                    // Seçilen tipe göre uygun alt sınıftan nesne oluşturulur.
                    if (isPerishable)
                    {
                        product = new PerishableProduct(code, name, category, price, criticalLevel, expiryDate.Value);
                    }
                    else
                    {
                        product = new StandardProduct(code, name, category, price, criticalLevel);
                    }

                    _service.AddProduct(product);
                    savedCode = product.Code;
                    _toaster.ShowSuccess(savedCode + " eklendi: " + product.Name);
                }
                else
                {
                    _service.UpdateProduct(_editingCode, name, category, price, criticalLevel, expiryDate);
                    savedCode = _editingCode;
                    _toaster.ShowSuccess(savedCode + " güncellendi.");
                }

                EventHandler<ProductSelectedEventArgs> handler = ProductSaved;

                if (handler != null)
                {
                    handler(this, new ProductSelectedEventArgs(savedCode));
                }
            }
            catch (InventoryException ex)
            {
                // Boş alan, geçersiz sayı, tekrar eden kod gibi iş kuralı hataları.
                ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                ThemedDialog.ShowError(this, "Beklenmeyen hata", ex.Message);
            }
        }

        private void OnDeleteClick(object sender, EventArgs e)
        {
            if (_isNew || !_service.CodeExists(_editingCode))
            {
                return;
            }

            Product product = _service.GetProduct(_editingCode);
            bool confirmed = ThemedDialog.Confirm(
                this,
                "Ürün silinsin mi?",
                product.Code + " - " + product.Name + " kaydı listeden kaldırılacak. Bu işlem geri alınamaz.",
                "Sil");

            if (!confirmed)
            {
                return;
            }

            try
            {
                _service.DeleteProduct(product.Code);
                _toaster.ShowSuccess(product.Code + " silindi.");
            }
            catch (InventoryException ex)
            {
                ShowError(ex.Message);
            }
        }

        // ---------------------------------------------------------------- Hata gösterimi ve yerleşim

        private void ShowError(string message)
        {
            _lblError.Text = message;
            _lblError.Visible = true;
            LayoutFields();
        }

        private void ClearError()
        {
            _lblError.Text = string.Empty;
            _lblError.Visible = false;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutFields();
        }

        // Alanları yukarıdan aşağıya yerleştirir; iki sütunlu satırlar genişliği paylaşır.
        private void LayoutFields()
        {
            if (Width <= 0)
            {
                return;
            }

            int labelHeight = AppTheme.S(20);
            int frameHeight = AppTheme.S(36);
            int rowGap = AppTheme.S(9);
            int columnGap = AppTheme.S(12);
            int half = (Width - columnGap) / 2;
            int y = 0;

            _lblTitle.SetBounds(0, y, Width, AppTheme.S(24));
            y += AppTheme.S(24);
            _lblHint.SetBounds(0, y, Width, AppTheme.S(18));
            y += AppTheme.S(28);

            y = PlaceField(_lblCode, _frameCode, 0, y, Width, labelHeight, frameHeight) + rowGap;
            y = PlaceField(_lblName, _frameName, 0, y, Width, labelHeight, frameHeight) + rowGap;

            PlaceField(_lblCategory, _frameCategory, 0, y, half, labelHeight, frameHeight);
            _frameTypeInfo.SetBounds(Width - half, y + labelHeight + AppTheme.S(2), half, frameHeight);
            y = PlaceField(_lblType, _frameType, Width - half, y, half, labelHeight, frameHeight) + rowGap;

            PlaceField(_lblPrice, _framePrice, 0, y, half, labelHeight, frameHeight);
            y = PlaceField(_lblCritical, _frameCritical, Width - half, y, half, labelHeight, frameHeight) + rowGap;

            bool showExpiry = _cmbType.SelectedIndex == PerishableTypeIndex;
            _lblExpiry.Visible = showExpiry;
            _frameExpiry.Visible = showExpiry;

            if (showExpiry)
            {
                y = PlaceField(_lblExpiry, _frameExpiry, 0, y, Width, labelHeight, frameHeight) + rowGap;
            }

            y += AppTheme.S(3);
            _lblNote.SetBounds(0, y, Width, AppTheme.S(40));
            y += AppTheme.S(40) + AppTheme.S(10);

            if (_lblError.Visible)
            {
                int errorHeight = Gfx.MeasureHeight(_lblError.Text, _lblError.Font, Width) + AppTheme.S(6);
                _lblError.SetBounds(0, y, Width, errorHeight);
                y += errorHeight + AppTheme.S(6);
            }

            int deleteWidth = _btnDelete.Visible ? AppTheme.S(74) : 0;
            int saveWidth = _btnDelete.Visible ? Width - deleteWidth - AppTheme.S(10) : Width;
            _btnSave.SetBounds(0, y, saveWidth, AppTheme.S(42));
            _btnDelete.SetBounds(Width - deleteWidth, y, deleteWidth, AppTheme.S(42));
        }

        private static int PlaceField(Label label, Control frame, int x, int y, int width, int labelHeight, int frameHeight)
        {
            label.SetBounds(x, y, width, labelHeight);
            frame.SetBounds(x, y + labelHeight + AppTheme.S(2), width, frameHeight);
            return frame.Bottom;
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
