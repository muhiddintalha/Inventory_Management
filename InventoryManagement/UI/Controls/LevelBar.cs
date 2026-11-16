using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Stok seviyesini gösteren yatay çubuk. Kritik eşik kesik çizgiyle işaretlenir;
    /// değer değiştiğinde çubuk yeni seviyeye doğru kayar.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class LevelBar : BufferedControl
    {
        private float _from;
        private float _target;
        private float _shown;
        private bool _danger;
        private readonly Animator _animator;

        public LevelBar()
        {
            _animator = new Animator(380, OnAnimationStep);
            Height = AppTheme.S(10);
        }

        /// <summary>Doluluk oranını (0-1) ve uyarı durumunu verir.</summary>
        public void SetLevel(float ratio, bool danger)
        {
            _danger = danger;
            _from = _shown;
            _target = Math.Max(0f, Math.Min(1f, ratio));
            _animator.Start();
        }

        private void OnAnimationStep(float progress)
        {
            _shown = _from + (_target - _from) * progress;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(BackdropColor);

            Rectangle track = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Height / 2;

            using (GraphicsPath path = Gfx.RoundedRect(track, radius))
            {
                using (SolidBrush back = new SolidBrush(AppTheme.Ground))
                {
                    g.FillPath(back, path);
                }

                GraphicsState state = g.Save();
                g.SetClip(path, CombineMode.Intersect);

                using (SolidBrush fill = new SolidBrush(_danger ? AppTheme.Danger : AppTheme.Accent))
                {
                    g.FillRectangle(fill, 0, 0, (int)Math.Round(Width * _shown), Height);
                }

                g.Restore(state);
            }

            using (Pen dashed = new Pen(AppTheme.Text))
            {
                dashed.DashStyle = DashStyle.Dash;
                int x = (int)(Width * 0.2f);
                g.DrawLine(dashed, x, 0, x, Height);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animator.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
