using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Koyu temaya göre biçimlendirilmiş tablo. Standart DataGridView'dan türer;
    /// tüm özellikleri ve olayları aynen kullanılır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ThemedDataGridView : DataGridView
    {
        public ThemedDataGridView()
        {
            DoubleBuffered = true;

            BackgroundColor = AppTheme.Surface;
            GridColor = AppTheme.Surface2;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            EnableHeadersVisualStyles = false;
            RowHeadersVisible = false;

            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            ReadOnly = true;
            MultiSelect = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = AppTheme.S(38);
            RowTemplate.Height = AppTheme.S(42);

            DataGridViewCellStyle header = ColumnHeadersDefaultCellStyle;
            header.BackColor = AppTheme.Surface;
            header.ForeColor = AppTheme.Muted;
            header.SelectionBackColor = AppTheme.Surface;
            header.SelectionForeColor = AppTheme.Muted;
            header.Font = AppTheme.BoldFont(8.5f);
            header.Alignment = DataGridViewContentAlignment.MiddleLeft;
            header.Padding = new Padding(AppTheme.S(8), 0, AppTheme.S(4), 0);

            DataGridViewCellStyle cell = DefaultCellStyle;
            cell.BackColor = AppTheme.Surface;
            cell.ForeColor = AppTheme.Text;
            cell.SelectionBackColor = AppTheme.SurfaceHover;
            cell.SelectionForeColor = AppTheme.Text;
            cell.Font = AppTheme.TextFont(10f);
            cell.Padding = new Padding(AppTheme.S(8), 0, AppTheme.S(4), 0);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // Tablonun kaydırma çubukları da koyu temaya uydurulur.
            foreach (Control child in Controls)
            {
                NativeMethods.UseDarkScrollBars(child);
            }
        }
    }
}
