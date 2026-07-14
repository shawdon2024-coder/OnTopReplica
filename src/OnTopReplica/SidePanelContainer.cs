using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using OnTopReplica.Native;

namespace OnTopReplica {
    /// <summary>
    /// Acts as a form that can contain a SidePanel instance.
    /// </summary>
    partial class SidePanelContainer : WindowsFormsAero.AeroForm {
        
        EventHandler RequestClosingHandler;

        MainForm _parent;
        bool _useEveStyle;
        EveTitleBar _eveTitleBar;

        const int EveTitleBarHeight = 32;
        const int EveFrameThickness = 3;

        public SidePanelContainer(MainForm mainForm) {
            InitializeComponent();

            _parent = mainForm;
            RequestClosingHandler = new EventHandler(Panel_RequestClosing);
        }

        void Panel_RequestClosing(object sender, EventArgs e) {
            FreeSidePanel();
            this.Close();
        }

        protected override void OnClosing(CancelEventArgs e) {
            base.OnClosing(e);

            //Ensure side panel closing code is run
            FreeSidePanel();
        }

        /// <summary>
        /// Sets a new side panel and refreshes the window. The panel is
        /// managed by the SidePanelContainer from now on.
        /// </summary>
        /// <param name="panel">SidePanel to embed and to manage.</param>
        public void SetSidePanel(SidePanel panel) {
            panel.OnFirstShown(_parent);

            this.SuspendLayout();

            //Title
            this.Text = panel.Title;
            this.TopMost = panel.KeepOnTop;

            //Set panel
            CurrentSidePanel = panel;
            panel.RequestClosing += RequestClosingHandler;
            _useEveStyle = panel.UseEveStyle;
            if (panel.UseEveStyle) {
                ConfigureEveStyle(panel);
            }
            else {
                this.Controls.Add(panel);
            }
            
            var minSize = panel.MinimumSize.Expand(this.Padding);
            if (_useEveStyle)
                minSize.Height += EveTitleBarHeight;
            this.ClientSize = minSize;
            this.EnsureMinimumClientSize(minSize);
            this.GlassMargins = _useEveStyle ? Padding.Empty : panel.GlassMargins;

            if (_useEveStyle)
                this.MaximumSize = this.MinimumSize;

            this.ResumeLayout();
        }

        private void ConfigureEveStyle(SidePanel panel) {
            FormBorderStyle = FormBorderStyle.None;
            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.Text;
            Padding = new Padding(EveFrameThickness);
            GlassMargins = Padding.Empty;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _eveTitleBar = new EveTitleBar {
                Dock = DockStyle.Top,
                Height = EveTitleBarHeight,
                Text = panel.Title
            };
            _eveTitleBar.MouseDown += EveTitleBar_MouseDown;
            _eveTitleBar.Controls.Add(CreateEveCloseButton());

            Controls.Add(panel);
            Controls.Add(_eveTitleBar);
            _eveTitleBar.SendToBack();
        }

        private EveNavigationButton CreateEveCloseButton() {
            var closeButton = new EveNavigationButton {
                Dock = DockStyle.Right,
                Width = 48,
                Glyph = EveGlyph.Close,
                GlyphSize = 19,
                Margin = Padding.Empty
            };
            closeButton.Click += (sender, args) => Close();
            return closeButton;
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            if (!_useEveStyle || ClientSize.Width <= 2 || ClientSize.Height <= 2)
                return;

            Rectangle frame = new Rectangle(1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
            using (var framePen = new Pen(EveUiPalette.Border, 1.0f)) {
                e.Graphics.DrawRectangle(framePen, frame);
            }
        }

        private void EveTitleBar_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();
            MessagingMethods.SendMessage(Handle, WM.NCLBUTTONDOWN, new IntPtr(HT.CAPTION), IntPtr.Zero);
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        /// <summary>
        /// Removes the current side panel and disposes it.
        /// </summary>
        public void FreeSidePanel() {
            if (CurrentSidePanel == null)
                return;

            this.SuspendLayout();

            FreeSidePanelCore();

            this.ResumeLayout();
        }

        /// <summary>
        /// Removes the current side panel and disposes it (doesn't suspend layout).
        /// </summary>
        private void FreeSidePanelCore() {
            CurrentSidePanel.OnClosing(_parent);

            //Free hook
            CurrentSidePanel.RequestClosing -= RequestClosingHandler;
            
            //Remove
            this.Controls.Remove(CurrentSidePanel);
            
            //Free
            CurrentSidePanel.Dispose();
            CurrentSidePanel = null;
        }

        public SidePanel CurrentSidePanel {
            get;
            private set;
        }
    }
}
