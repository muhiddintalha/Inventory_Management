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
    /// Stok hareketleri ekranı: yapılan tüm giriş ve çıkışları en yeniden eskiye listeler.
    /// Ürün adı/koduna göre arama ve hareket türüne göre filtreleme yapılabilir.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class MovementsPage : UserControl
    {
        private const string AllTypes = "Tüm hareketler";
        private const string OnlyIn = "Stok girişleri";
        private const string OnlyOut = "Stok çıkışları";

        private readonly IInventoryService _service;
        private readonly TextBox _txtSearch;
        private readonly InputFrame _searchFrame;
        private readonly ThemedComboBox _cmbType = new ThemedComboBox();
        private readonly InputFrame _typeFrame;
        private readonly CardPanel _gridCard = new CardPanel();
        private readonly ThemedDataGridView _grid = new ThemedDataGridView();
        private readonly Label _lblEmpty;
        private string _countText = string.Empty;

        public MovementsPage(IInventoryService service)
        {
            _service = service;

            DoubleBuffered = true;
            BackColor = AppTheme.Ground;

            _txtSearch = UiFactory.CreateTextBox(false);
            _txtSearch.TextChanged += OnFilterChanged;
            _txtSearch.HandleCreated += OnSearchHandleCreated;
            _searchFrame = new InputFrame(_txtSearch);
            _searchFrame.ShowSearchIcon = true;

            _cmbType.Items.AddRange(new object[] { AllTypes, OnlyIn, OnlyOut });
            _cmbType.SelectedIndex = 0;
            _cmbType.SelectedIndexChanged += OnFilterChanged;
            _typeFrame = new InputFrame(_cmbType);

            AddColumn("colDate", "TARİH", 92);
            AddColumn("colType", "TÜR", 78);
            AddColumn("colCode", "KOD", 62);
            AddColumn("colName", "ÜRÜN", 150);
            AddColumn("colQuantity", "MİKTAR", 60);
            AddColumn("colChange", "STOK DEĞİŞİMİ", 92);
            AddColumn("colNote", "AÇIKLAMA", 130);
            _grid.Columns["colCode"].DefaultCellStyle.Font = AppTheme.NumberFont(10f, false);
            _grid.Columns["colQuantity"].DefaultCellStyle.Font = AppTheme.NumberFont(10.5f, true);
            _grid.Columns["colChange"].DefaultCellStyle.Font = AppTheme.NumberFont(10f, false);
            _grid.Columns["colDate"].DefaultCellStyle.ForeColor = AppTheme.TextSoft;
            _grid.Columns["colNote"].DefaultCellStyle.ForeColor = AppTheme.Muted;

            _lblEmpty = UiFactory.CreateLabel("Bu arama ve filtreyle eşleşen hareket yok.", AppTheme.TextFont(10.5f), AppTheme.Muted, AppTheme.Surface);
            _lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            _lblEmpty.Visible = false;

            _gridCard.Controls.Add(_lblEmpty);
            _gridCard.Controls.Add(_grid);
            Controls.AddRange(new Control[] { _searchFrame, _typeFrame, _gridCard });

            _service.InventoryChanged += OnInventoryChanged;
            RefreshGrid();
        }

        private void AddColumn(string name, string header, int weight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            _grid.Columns.Add(column);
        }

        private void OnSearchHandleCreated(object sender, EventArgs e)
        {
            NativeMethods.SetCueBanner(_txtSearch, "Ürün adı veya kodu ile ara");
        }

        private void OnInventoryChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        /// <summary>Hareketleri filtreleyip tabloya yazar.</summary>
        private void RefreshGrid()
        {
            List<StockTransaction> all = _service.GetRecentTransactions(int.MaxValue);
            string typeFilter = _cmbType.SelectedItem as string;
            int shown = 0;

            _grid.Rows.Clear();

            foreach (StockTransaction transaction in all)
            {
                // Product ile aynı ISearchable.Matches sözleşmesi kullanılır.
                if (!transaction.Matches(_txtSearch.Text))
                {
                    continue;
                }

                bool incoming = transaction.SignedQuantity > 0;

                if ((typeFilter == OnlyIn && !incoming) || (typeFilter == OnlyOut && incoming))
                {
                    continue;
                }

                int index = _grid.Rows.Add(
                    transaction.Date.ToString("dd.MM.yyyy HH:mm"),
                    transaction.TypeName,
                    transaction.ProductCode,
                    transaction.ProductName,
                    (incoming ? "+" : "-") + TextHelper.FormatNumber(transaction.Quantity),
                    TextHelper.FormatNumber(transaction.QuantityBefore) + " → " + TextHelper.FormatNumber(transaction.QuantityAfter),
                    transaction.Note);

                Color color = incoming ? AppTheme.Success : AppTheme.DangerText;
                _grid.Rows[index].Cells["colType"].Style.ForeColor = color;
                _grid.Rows[index].Cells["colType"].Style.SelectionForeColor = color;
                _grid.Rows[index].Cells["colQuantity"].Style.ForeColor = color;
                _grid.Rows[index].Cells["colQuantity"].Style.SelectionForeColor = color;
                shown++;
            }

            _grid.ClearSelection();
            _lblEmpty.Visible = shown == 0;
            _countText = shown == all.Count
                ? TextHelper.FormatNumber(all.Count) + " kayıtlı hareket"
                : TextHelper.FormatNumber(all.Count) + " hareketten " + TextHelper.FormatNumber(shown) + " tanesi gösteriliyor";
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            int padX = AppTheme.S(24);
            int top = AppTheme.S(18);
            int gap = AppTheme.S(14);
            int width = Width - padX * 2;

            if (width <= 0)
            {
                return;
            }

            int y = top + AppTheme.S(44) + gap;
            int toolHeight = AppTheme.S(36);
            int typeWidth = AppTheme.S(190);
            _typeFrame.SetBounds(padX + width - typeWidth, y, typeWidth, toolHeight);
            _searchFrame.SetBounds(padX, y, width - typeWidth - AppTheme.S(10), toolHeight);

            y += toolHeight + gap;
            _gridCard.SetBounds(padX, y, width, Math.Max(AppTheme.S(100), Height - y - AppTheme.S(18)));
            _grid.SetBounds(AppTheme.S(6), AppTheme.S(4), _gridCard.Width - AppTheme.S(12), _gridCard.Height - AppTheme.S(10));
            _lblEmpty.SetBounds(AppTheme.S(6), AppTheme.S(60), _gridCard.Width - AppTheme.S(12), AppTheme.S(60));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackColor);

            int padX = AppTheme.S(24);
            int top = AppTheme.S(18);
            Gfx.Text(g, "Stok Hareketleri", AppTheme.BoldFont(17f), AppTheme.Text, new Rectangle(padX, top - AppTheme.S(4), Width / 2, AppTheme.S(32)), Gfx.Left);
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
