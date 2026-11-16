using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Temaya uygun çizilen onay kutusu. Standart CheckBox'tan türer;
    /// Checked özelliği ve CheckedChanged olayı aynen kullanılır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ThemedCheckBox : CheckBox
    {
        private bool _hovered;

        public ThemedCheckBox()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            Cursor = Cursors.Hand;
            Font = AppTheme.TextFont(10f);
            AutoSize = false;
        }

        protected override void OnMouseEnter(EventArgs eventargs)
        {
            base.OnMouseEnter(eventargs);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs eventargs)
        {
            base.OnMouseLeave(eventargs);
            _hovered = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            Gfx.Prepare(g);
            Color backdrop = Parent != null ? Parent.BackColor : AppTheme.Ground;
            g.Clear(backdrop);

            Rectangle frame = new Rectangle(0, 0, Width - 1, Height - 1);
            Gfx.FillRounded(g, _hovered ? AppTheme.Surface : backdrop, frame, AppTheme.S(8));
            Gfx.DrawRounded(g, Checked ? AppTheme.Danger : AppTheme.Line, frame, AppTheme.S(8), 1f);

            int size = AppTheme.S(16);
            Rectangle box = new Rectangle(AppTheme.S(10), (Height - size) / 2, size, size);

            if (Checked)
            {
                Gfx.FillRounded(g, AppTheme.Danger, box, AppTheme.S(4));

                using (Pen pen = new Pen(AppTheme.OnDanger, Math.Max(1.6f, 1.8f * AppTheme.Scale)))
                {
                    g.DrawLines(pen, new[]
                    {
                        new PointF(box.X + size * 0.22f, box.Y + size * 0.52f),
                        new PointF(box.X + size * 0.43f, box.Y + size * 0.72f),
                        new PointF(box.X + size * 0.78f, box.Y + size * 0.30f)
                    });
                }
            }
            else
            {
                Gfx.DrawRounded(g, AppTheme.LineStrong, box, AppTheme.S(4), 1f);
            }

            Rectangle textRect = new Rectangle(box.Right + AppTheme.S(8), 0, Width - box.Right - AppTheme.S(12), Height);
            Gfx.Text(g, Text, Font, AppTheme.TextSoft, textRect, Gfx.Left);
        }
    }
}
