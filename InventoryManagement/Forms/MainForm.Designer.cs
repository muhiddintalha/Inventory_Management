namespace InventoryManagement.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Tasarımcı için gerekli değişken.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan kaynakları temizler.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_inventoryService != null)
                {
                    _inventoryService.InventoryChanged -= OnInventoryChanged;
                }

                if (_pageAnimator != null)
                {
                    _pageAnimator.Dispose();
                }

                if (components != null)
                {
                    components.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Tasarımcı desteği için gerekli metot; içeriği kod düzenleyicisiyle değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTitleBar = new InventoryManagement.UI.Controls.BufferedPanel();
            this.pnlSidebar = new InventoryManagement.UI.Controls.BufferedPanel();
            this.pnlContent = new InventoryManagement.UI.Controls.BufferedPanel();
            this.SuspendLayout();
            //
            // pnlTitleBar
            //
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(13)))), ((int)(((byte)(15)))));
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(1, 1);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(1358, 36);
            this.pnlTitleBar.TabIndex = 0;
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(13)))), ((int)(((byte)(15)))));
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(1, 37);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(212, 822);
            this.pnlSidebar.TabIndex = 1;
            //
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(20)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(213, 37);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1146, 822);
            this.pnlContent.TabIndex = 2;
            this.pnlContent.Resize += new System.EventHandler(this.pnlContent_Resize);
            //
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(47)))), ((int)(((byte)(55)))));
            this.ClientSize = new System.Drawing.Size(1360, 860);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTitleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Stok Yönetim Sistemi";
            this.ResumeLayout(false);

        }

        #endregion

        private InventoryManagement.UI.Controls.BufferedPanel pnlTitleBar;
        private InventoryManagement.UI.Controls.BufferedPanel pnlSidebar;
        private InventoryManagement.UI.Controls.BufferedPanel pnlContent;
    }
}
