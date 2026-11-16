using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Koyu temaya uygun açılır liste. Standart ComboBox'tan türer; öğeleri ve
    /// açma okunu tema renkleriyle kendisi çizer.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ThemedComboBox : ComboBox
    {
        private const int WmPaint = 0x000F;

        public ThemedComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            DrawMode = DrawMode.OwnerDrawFixed;
            BackColor = AppTheme.Ground;
            ForeColor = AppTheme.Text;
            Font = AppTheme.TextFont(10f);
            ItemHeight = AppTheme.S(22);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            bool isEditArea = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color back = isSelected && !isEditArea ? AppTheme.SurfaceHover : AppTheme.Ground;

            using (SolidBrush brush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            if (e.Index >= 0 && e.Index < Items.Count)
            {
                Color fore = Enabled ? AppTheme.Text : AppTheme.Muted;
                Rectangle textRect = new Rectangle(e.Bounds.X + AppTheme.S(4), e.Bounds.Y, e.Bounds.Width - AppTheme.S(6), e.Bounds.Height);
                Gfx.Text(e.Graphics, GetItemText(Items[e.Index]), Font, fore, textRect, Gfx.Left);
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // Standart çizimden sonra kenarlık ve ok bölümü tema renkleriyle yeniden boyanır.
            if (m.Msg == WmPaint)
            {
                PaintChrome();
            }
        }

        private void PaintChrome()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                {
                    int buttonWidth = SystemInformation.VerticalScrollBarWidth;
                    Rectangle button = new Rectangle(Width - buttonWidth - 1, 0, buttonWidth + 1, Height);

                    using (SolidBrush back = new SolidBrush(AppTheme.Ground))
                    using (Pen borderPen = new Pen(AppTheme.Ground))
                    {
                        g.FillRectangle(back, button);
                        g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
                    }

                    int cx = button.X + button.Width / 2;
                    int cy = Height / 2;
                    int w = AppTheme.S(4);

                    using (Pen arrowPen = new Pen(Enabled ? AppTheme.Muted : AppTheme.Line, Math.Max(1.4f, 1.6f * AppTheme.Scale)))
                    {
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.DrawLines(arrowPen, new[]
                        {
                            new Point(cx - w, cy - w / 2),
                            new Point(cx, cy + w / 2),
                            new Point(cx + w, cy - w / 2)
                        });
                    }
                }
            }
            catch (Exception)
            {
                // Çizim yapılamazsa standart görünüm kalır.
            }
        }
    }
}
