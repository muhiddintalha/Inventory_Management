using System;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagement.UI;
using InventoryManagement.UI.Controls;

namespace InventoryManagement.Forms
{
    /// <summary>İletişim kutusunun türü.</summary>
    public enum DialogKind
    {
        Info,
        Warning,
        Error,
        Confirm
    }

    /// <summary>
    /// Uygulamanın tasarım diline uygun mesaj kutusu. Bilgi, uyarı, hata ve onay
    /// mesajlarını gösterir; açıldığında arkadaki pencere karartılır.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class ThemedDialog : Form
    {
        private readonly string _title;
        private readonly string _message;
        private readonly DialogKind _kind;
        private readonly int _messageHeight;
        private Animator _fadeAnimator;

        private ThemedDialog(string title, string message, DialogKind kind, string primaryText)
        {
            _title = title;
            _message = message;
            _kind = kind;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            BackColor = AppTheme.Surface2;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            Opacity = 0;

            int width = AppTheme.S(430);
            int pad = AppTheme.S(24);
            _messageHeight = Gfx.MeasureHeight(message, AppTheme.TextFont(10.5f), width - pad * 2);
            int height = StripeHeight + AppTheme.S(22) + AppTheme.S(30) + AppTheme.S(8) + _messageHeight + AppTheme.S(24) + AppTheme.S(42) + AppTheme.S(22);
            ClientSize = new Size(width, height);

            ThemedButton primary = new ThemedButton();
            primary.Text = primaryText;
            primary.Kind = kind == DialogKind.Confirm ? ButtonKind.Danger : ButtonKind.Primary;
            primary.DialogResult = DialogResult.OK;
            primary.Size = new Size(AppTheme.S(118), AppTheme.S(42));
            primary.Location = new Point(width - pad - primary.Width, height - AppTheme.S(22) - primary.Height);
            Controls.Add(primary);
            AcceptButton = primary;
            CancelButton = primary;

            if (kind == DialogKind.Confirm)
            {
                ThemedButton cancel = new ThemedButton();
                cancel.Text = "Vazgeç";
                cancel.Kind = ButtonKind.Outline;
                cancel.DialogResult = DialogResult.Cancel;
                cancel.Size = primary.Size;
                cancel.Location = new Point(primary.Left - AppTheme.S(10) - cancel.Width, primary.Top);
                Controls.Add(cancel);
                CancelButton = cancel;

                // Yanlışlıkla Enter'a basılırsa silme yapılmasın diye odak "Vazgeç" butonunda başlar.
                ActiveControl = cancel;
            }
        }

        private int StripeHeight
        {
            get { return _kind == DialogKind.Info ? 0 : AppTheme.S(6); }
        }

        /// <summary>Bilgi mesajı gösterir.</summary>
        public static void ShowInfo(IWin32Window owner, string title, string message)
        {
            ShowWithOverlay(owner, new ThemedDialog(title, message, DialogKind.Info, "Tamam"));
        }

        /// <summary>Uyarı mesajı gösterir.</summary>
        public static void ShowWarning(IWin32Window owner, string title, string message)
        {
            ShowWithOverlay(owner, new ThemedDialog(title, message, DialogKind.Warning, "Tamam"));
        }

        /// <summary>Hata mesajı gösterir.</summary>
        public static void ShowError(IWin32Window owner, string title, string message)
        {
            ShowWithOverlay(owner, new ThemedDialog(title, message, DialogKind.Error, "Tamam"));
        }

        /// <summary>Onay ister; kullanıcı onaylarsa true döner.</summary>
        public static bool Confirm(IWin32Window owner, string title, string message, string confirmText)
        {
            return ShowWithOverlay(owner, new ThemedDialog(title, message, DialogKind.Confirm, confirmText)) == DialogResult.OK;
        }

        // Arkadaki pencereyi karartan yarı saydam bir katman açar, kutuyu onun ortasında gösterir.
        private static DialogResult ShowWithOverlay(IWin32Window owner, ThemedDialog dialog)
        {
            Control ownerControl = owner as Control;
            Form ownerForm = ownerControl != null ? ownerControl.FindForm() : null;

            using (dialog)
            {
                if (ownerForm == null)
                {
                    dialog.StartPosition = FormStartPosition.CenterScreen;
                    return dialog.ShowDialog();
                }

                using (Form overlay = new Form())
                {
                    overlay.FormBorderStyle = FormBorderStyle.None;
                    overlay.ShowInTaskbar = false;
                    overlay.StartPosition = FormStartPosition.Manual;
                    overlay.BackColor = Color.Black;
                    overlay.Opacity = 0.6;
                    overlay.Bounds = ownerForm.Bounds;
                    overlay.Show(ownerForm);

                    dialog.Location = new Point(
                        ownerForm.Left + (ownerForm.Width - dialog.Width) / 2,
                        ownerForm.Top + (ownerForm.Height - dialog.Height) / 2);

                    DialogResult result = dialog.ShowDialog(overlay);
                    overlay.Close();
                    ownerForm.Activate();
                    return result;
                }
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // Kutu kısa bir belirme animasyonuyla açılır.
            _fadeAnimator = new Animator(150, delegate(float progress) { Opacity = progress; });
            _fadeAnimator.Completed = delegate { Opacity = 1; };
            _fadeAnimator.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Gfx.Prepare(g);
            g.Clear(AppTheme.Surface2);

            if (StripeHeight > 0)
            {
                Gfx.FillHazard(g, new Rectangle(0, 0, Width, StripeHeight), AppTheme.Danger, Color.FromArgb(58, 24, 16), AppTheme.S(8));
            }

            using (Pen border = new Pen(AppTheme.LineStrong))
            {
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            }

            int pad = AppTheme.S(24);
            int y = StripeHeight + AppTheme.S(22);
            Gfx.Text(g, _title, AppTheme.BoldFont(13.5f), AppTheme.Text, new Rectangle(pad, y, Width - pad * 2, AppTheme.S(30)), Gfx.Left);
            Gfx.Text(g, _message, AppTheme.TextFont(10.5f), AppTheme.TextSoft,
                new Rectangle(pad, y + AppTheme.S(38), Width - pad * 2, _messageHeight + AppTheme.S(4)), Gfx.Wrap);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _fadeAnimator != null)
            {
                _fadeAnimator.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
