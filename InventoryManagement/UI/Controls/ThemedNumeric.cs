using System;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Temaya uygun sayı kutusu. Standart NumericUpDown'dan türer; Value, Minimum, Maximum
    /// özellikleri ve ValueChanged olayı aynen kullanılır. Sistemin açık renkli ok düğmeleri
    /// gizlenir ve zemin tema rengiyle boyanır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ThemedNumeric : NumericUpDown
    {
        public ThemedNumeric()
        {
            BorderStyle = BorderStyle.None;
            BackColor = AppTheme.Ground;
            ForeColor = AppTheme.Text;
            Font = AppTheme.NumberFont(11.5f, true);

            // Ok düğmeleri gizlenir; yalnızca yazı alanı kalır.
            foreach (Control child in Controls)
            {
                if (!(child is TextBox))
                {
                    child.Visible = false;
                }
            }
        }

        /// <summary>
        /// Standart çizim, gizlenen düğmelerin yerinde açık renkli bir şerit bırakır.
        /// Bunun yerine tüm zemin tema rengiyle boyanır.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            StretchEditArea();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            StretchEditArea();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            StretchEditArea();
        }

        // Yazı alanı, düğmelerden boşalan yeri de kaplayacak şekilde genişletilir.
        private void StretchEditArea()
        {
            foreach (Control child in Controls)
            {
                if (child is TextBox && (child.Left != 0 || child.Width != Width))
                {
                    child.SetBounds(0, child.Top, Width, child.Height);
                }
            }
        }
    }
}
