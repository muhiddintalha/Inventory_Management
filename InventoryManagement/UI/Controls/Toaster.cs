using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace InventoryManagement.UI.Controls
{
    /// <summary>
    /// Pencerenin sağ alt köşesinde kısa süreli bildirim gösterir.
    /// İşlem sonuçlarını (başarı ve hata) kullanıcıya bildirmek için kullanılır.
    /// </summary>
    public class Toaster
    {
        private readonly Control _host;
        private ToastControl _current;

        public Toaster(Control host)
        {
            _host = host;
        }

        /// <summary>Başarı bildirimi gösterir.</summary>
        public void ShowSuccess(string message)
        {
            Show(message, false);
        }

        /// <summary>Hata bildirimi gösterir.</summary>
        public void ShowError(string message)
        {
            Show(message, true);
        }

        private void Show(string message, bool isError)
        {
            if (_current != null && !_current.IsDisposed)
            {
                _current.Dispose();
            }

            _current = new ToastControl(message, isError);
            _host.Controls.Add(_current);
            _current.BringToFront();
            _current.Play(_host.ClientSize);
        }

        /// <summary>Bildirim kutusunun kendisi: aşağıdan kayarak gelir, bir süre sonra kaybolur.</summary>
        [System.ComponentModel.DesignerCategory("Code")]
        private class ToastControl : BufferedControl
        {
            private readonly string _message;
            private readonly bool _isError;
            private readonly Timer _lifeTimer = new Timer();
            private Animator _animator;
            private int _restY;

            public ToastControl(string message, bool isError)
            {
                _message = message;
                _isError = isError;

                int maxText = AppTheme.S(340);
                Font font = AppTheme.BoldFont(10f);
                Size text = TextRenderer.MeasureText(message, font, new Size(maxText, int.MaxValue), Gfx.Wrap);
                Size = new Size(Math.Min(maxText, text.Width) + AppTheme.S(58), Math.Max(AppTheme.S(46), text.Height + AppTheme.S(26)));

                using (GraphicsPath path = Gfx.RoundedRect(new Rectangle(0, 0, Width, Height), AppTheme.S(10)))
                {
                    Region = new Region(path);
                }

                _lifeTimer.Interval = isError ? 4200 : 2800;
                _lifeTimer.Tick += OnLifeEnded;
            }

            public void Play(Size hostSize)
            {
                int x = hostSize.Width - Width - AppTheme.S(24);
                _restY = hostSize.Height - Height - AppTheme.S(24);
                int startY = _restY + AppTheme.S(24);
                Location = new Point(x, startY);

                _animator = new Animator(240, delegate(float progress)
                {
                    Top = startY + (int)((_restY - startY) * progress);
                });
                _animator.Completed = delegate { _lifeTimer.Start(); };
                _animator.Start();
            }

            private void OnLifeEnded(object sender, EventArgs e)
            {
                _lifeTimer.Stop();
                Dispose();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Gfx.Prepare(g);
                g.Clear(AppTheme.Text);

                int marker = AppTheme.S(10);

                using (SolidBrush brush = new SolidBrush(_isError ? AppTheme.Danger : AppTheme.SuccessStrong))
                {
                    g.FillRectangle(brush, AppTheme.S(18), (Height - marker) / 2, marker, marker);
                }

                Rectangle textRect = new Rectangle(AppTheme.S(40), AppTheme.S(13), Width - AppTheme.S(56), Height - AppTheme.S(22));
                Gfx.Text(g, _message, AppTheme.BoldFont(10f), AppTheme.OnAccent, textRect, Gfx.Wrap);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _lifeTimer.Dispose();

                    if (_animator != null)
                    {
                        _animator.Dispose();
                    }
                }

                base.Dispose(disposing);
            }
        }
    }
}
