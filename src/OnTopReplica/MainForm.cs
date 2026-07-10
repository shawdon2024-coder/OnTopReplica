using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using OnTopReplica.Native;
using OnTopReplica.Properties;
using OnTopReplica.StartupOptions;
using OnTopReplica.Update;
using OnTopReplica.WindowSeekers;
using WindowsFormsAero.Dwm;
using WindowsFormsAero.TaskDialog;

namespace OnTopReplica {

    partial class MainForm : AspectRatioForm {

        //GUI elements
        ThumbnailPanel _thumbnailPanel;

        //Managers
        readonly MessagePumpManager _msgPumpManager = new MessagePumpManager();
        WindowListMenuManager _windowListManager;
        public FullscreenFormManager FullscreenManager { get; private set; }

        Options _startupOptions;
        bool _isExiting;
        readonly List<MonitorForm> _monitorForms = new List<MonitorForm>();
        Button _addMonitorButton;
        Button _settingsButton;
        Button _exitButton;

        public MainForm(Options startupOptions) {
            _startupOptions = startupOptions;

            FullscreenManager = new FullscreenFormManager(this);
            _quickRegionDrawingHandler = new ThumbnailPanel.RegionDrawnHandler(HandleQuickRegionDrawn);
            
            //WinForms init pass
            InitializeComponent();

            //Store default values
            DefaultNonClickTransparencyKey = this.TransparencyKey;
            DefaultBorderStyle = this.FormBorderStyle;

            //Thumbnail panel
            _thumbnailPanel = new ThumbnailPanel {
                Location = Point.Empty,
                Dock = DockStyle.Fill,
                Visible = false
            };
            _thumbnailPanel.CloneClick += new EventHandler<CloneClickEventArgs>(Thumbnail_CloneClick);

            InitializeControlPanel();

            //Set native renderer on context menus
            Asztal.Szótár.NativeToolStripRenderer.SetToolStripRenderer(
                menuContext, menuWindows, menuOpacity, menuResize, menuFullscreenContext
            );

            //Set to Key event preview
            this.KeyPreview = true;

            Log.Write("Main form constructed");
        }

        #region Event override

        protected override void OnHandleCreated(EventArgs e){
 	        base.OnHandleCreated(e);

            //Window init
            KeepAspectRatio = false;
            GlassMargins = new Padding(-1);

            //Managers
            _msgPumpManager.Initialize(this);
            _windowListManager = new WindowListMenuManager(this, menuWindows, () => null);
            _windowListManager.ParentMenus = new System.Windows.Forms.ContextMenuStrip[] {
                menuContext, menuFullscreenContext
            };
            _windowListManager.WindowSelected += WindowListManager_WindowSelected;

            //Platform specific form initialization
            Program.Platform.PostHandleFormInit(this);
        }

        protected override void OnShown(EventArgs e) {
            Log.Write("Main form shown");
            base.OnShown(e);

            //Apply startup options
            _startupOptions.Apply(this);
        }

        protected override void OnClosing(CancelEventArgs e) {
            Log.Write("Main form closing");
            base.OnClosing(e);

            if (!_isExiting) {
                Log.Write("Main form close requested by user; hiding to notification area");
                e.Cancel = true;
                Program.Platform.HideForm(this);
                return;
            }

            _msgPumpManager.Dispose();
            CloseMonitorForms();
            Program.Platform.CloseForm(this);
        }

        protected override void OnClosed(EventArgs e) {
            Log.Write("Main form closed");
            base.OnClosed(e);
        }

        protected override void OnMove(EventArgs e) {
            base.OnMove(e);

            AdjustSidePanelLocation();
        }

        protected override void OnResizeEnd(EventArgs e) {
            base.OnResizeEnd(e);

            RefreshScreenLock();
        }

        protected override void OnResizing(EventArgs e) {
            //Update aspect ratio from thumbnail while resizing (but do not refresh, resizing does that anyway)
            if (_thumbnailPanel.IsShowingThumbnail) {
                SetAspectRatio(_thumbnailPanel.ThumbnailPixelSize, false);
            }
        }

        protected override void OnActivated(EventArgs e) {
            base.OnActivated(e);

            //Deactivate click-through if form is reactivated
            if (ClickThroughEnabled) {
                ClickThroughEnabled = false;
            }

            Program.Platform.RestoreForm(this);
        }

        protected override void OnDeactivate(EventArgs e) {
            base.OnDeactivate(e);

            //HACK: sometimes, even if TopMost is true, the window loses its "always on top" status.
            //  This is a fix attempt that probably won't work...
            if (!FullscreenManager.IsFullscreen) { //fullscreen mode doesn't use TopMost
                TopMost = false;
                TopMost = true;
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e) {
            base.OnMouseWheel(e);

            if (!FullscreenManager.IsFullscreen) {
                if (_thumbnailPanel.IsShowingThumbnail) {
                    SetAspectRatio(_thumbnailPanel.ThumbnailPixelSize, false);
                }

                int change = (int)(e.Delta / 6.0); //assumes a mouse wheel "tick" is in the 80-120 range
                AdjustSize(change);

                RefreshScreenLock();
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e) {
            base.OnMouseDoubleClick(e);

            //This is handled by the WM_NCLBUTTONDBLCLK msg handler usually (because the GlassForm translates
            //clicks on client to clicks on caption). But if fullscreen mode disables GlassForm dragging, we need
            //this auxiliary handler to switch mode.
            FullscreenManager.Toggle();
        }

        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);

            //Same story as above (OnMouseDoubleClick)
            if (e.Button == System.Windows.Forms.MouseButtons.Right) {
                OpenContextMenu(null);
            }
        }

        private ThumbnailPanel.RegionDrawnHandler _quickRegionDrawingHandler;

        protected override void WndProc(ref Message m) {
            if (Program.ShowMainFormMessage != 0 && m.Msg == Program.ShowMainFormMessage) {
                EnsureMainFormVisible();

                m.Result = IntPtr.Zero;
                return;
            }

            if (_msgPumpManager != null) {
                if (_msgPumpManager.PumpMessage(ref m)) {
                    return;
                }
            }

            switch (m.Msg) {
                case WM.NCRBUTTONUP:
                    //Open context menu if right button clicked on caption (i.e. all of the window area because of glass)
                    if (m.WParam.ToInt32() == HT.CAPTION) {
                        OpenContextMenu(null);

                        m.Result = IntPtr.Zero;
                        return;
                    }
                    break;

                case WM.NCLBUTTONDOWN:
                    if ((ModifierKeys & Keys.Control) == Keys.Control &&
                        ThumbnailPanel.IsShowingThumbnail &&
                        !ThumbnailPanel.DrawMouseRegions) {

                        ThumbnailPanel.EnableMouseRegionsDrawingWithMouseDown();
                        ThumbnailPanel.RegionDrawn += _quickRegionDrawingHandler;

                        m.Result = IntPtr.Zero;
                        return;
                    }
                    break;

                case WM.NCLBUTTONDBLCLK:
                    //Toggle fullscreen mode if double click on caption (whole glass area)
                    if (m.WParam.ToInt32() == HT.CAPTION) {
                        FullscreenManager.Toggle();

                        m.Result = IntPtr.Zero;
                        return;
                    }
                    break;

                case WM.NCHITTEST:
                    //Make transparent to hit-testing if in click through mode
                    if (ClickThroughEnabled) {
                        m.Result = (IntPtr)HT.TRANSPARENT;

                        RefreshClickThroughComeBack();
                        return;
                    }
                    break;
            }

            base.WndProc(ref m);
        }

        private void HandleQuickRegionDrawn(object sender, ThumbnailRegion region) {
            //Reset region drawing state
            ThumbnailPanel.DrawMouseRegions = false;
            ThumbnailPanel.RegionDrawn -= _quickRegionDrawingHandler;

            SelectedThumbnailRegion = region;
        }

        #endregion

        #region Keyboard event handling

        protected override void OnKeyUp(KeyEventArgs e) {
            base.OnKeyUp(e);

            //ALT
            if (e.Modifiers == Keys.Alt) {
                if (e.KeyCode == Keys.Enter) {
                    e.Handled = true;
                    FullscreenManager.Toggle();
                }

                else if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1) {
                    FitToThumbnail(0.25);
                }

                else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2) {
                    FitToThumbnail(0.5);
                }

                else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3 ||
                         e.KeyCode == Keys.D0 || e.KeyCode == Keys.NumPad0) {
                    FitToThumbnail(1.0);
                }

                else if (e.KeyCode == Keys.D4 || e.KeyCode == Keys.NumPad4) {
                    FitToThumbnail(2.0);
                }
            }

            //F11 Fullscreen switch
            else if (e.KeyCode == Keys.F11) {
                e.Handled = true;
                FullscreenManager.Toggle();
            }

            //ESCAPE
            else if (e.KeyCode == Keys.Escape) {
                //Disable click-through
                if (ClickThroughEnabled) {
                    ClickThroughEnabled = false;
                }
                //Toggle fullscreen
                else if (FullscreenManager.IsFullscreen) {
                    FullscreenManager.SwitchBack();
                }
                //Disable click forwarding
                else if (ClickForwardingEnabled) {
                    ClickForwardingEnabled = false;
                }
            }
        }

        #endregion

        #region Thumbnail operation

        /// <summary>
        /// Sets a new thumbnail.
        /// </summary>
        /// <param name="handle">Handle to the window to clone.</param>
        /// <param name="region">Region of the window to clone or null.</param>
        public void SetThumbnail(WindowHandle handle, ThumbnailRegion region) {
            CreateMonitorForm(handle, region);
        }

        public MonitorForm CreateMonitorForm(WindowHandle handle, ThumbnailRegion region) {
            try {
                Log.Write("Creating monitor form for HWND {0} of class {1}", handle.Handle, handle.Class);

                var monitorForm = new MonitorForm(handle, region);
                monitorForm.FormClosed += MonitorForm_FormClosed;
                _monitorForms.Add(monitorForm);
                monitorForm.Show(this);

                return monitorForm;
            }
            catch (Exception ex) {
                Log.WriteException("Unable to create monitor form", ex);

                ThumbnailError(ex, false, Strings.ErrorUnableToCreateThumbnail);
                return null;
            }
        }

        /// <summary>
        /// Enables group mode on a list of window handles.
        /// </summary>
        /// <param name="handles">List of window handles.</param>
        public void SetThumbnailGroup(IList<WindowHandle> handles) {
            if (handles.Count == 0)
                return;

            //At last one thumbnail
            SetThumbnail(handles[0], null);

            //Handle if no real group
            if (handles.Count == 1)
                return;

            CurrentThumbnailWindowHandle = null;
            _msgPumpManager.Get<MessagePumpProcessors.GroupSwitchManager>().EnableGroupMode(handles);
        }

        /// <summary>
        /// Disables the cloned thumbnail.
        /// </summary>
        public void UnsetThumbnail() {
            CurrentThumbnailWindowHandle = null;

            KeepAspectRatio = false;
        }

        /// <summary>
        /// Gets or sets the region displayed of the current thumbnail.
        /// </summary>
        public ThumbnailRegion SelectedThumbnailRegion {
            get {
                if (!_thumbnailPanel.IsShowingThumbnail || !_thumbnailPanel.ConstrainToRegion)
                    return null;

                return _thumbnailPanel.SelectedRegion;
            }
            set {
                if (!_thumbnailPanel.IsShowingThumbnail)
                    return;

                _thumbnailPanel.SelectedRegion = value;

                SetAspectRatio(_thumbnailPanel.ThumbnailPixelSize, true);

                FixPositionAndSize();
            }
        }

        const int FixMargin = 10;

        /// <summary>
        /// Fixes the form's position and size, ensuring it is fully displayed in the current screen.
        /// </summary>
        private void FixPositionAndSize() {
            var screen = Screen.FromControl(this);

            if (Width > screen.WorkingArea.Width) {
                Width = screen.WorkingArea.Width - FixMargin;
            }
            if (Height > screen.WorkingArea.Height) {
                Height = screen.WorkingArea.Height - FixMargin;
            }
            if (Location.X + Width > screen.WorkingArea.Right) {
                Location = new Point(screen.WorkingArea.Right - Width - FixMargin, Location.Y);
            }
            if (Location.Y + Height > screen.WorkingArea.Bottom) {
                Location = new Point(Location.X, screen.WorkingArea.Bottom - Height - FixMargin);
            }
        }

        private void ThumbnailError(Exception ex, bool suppress, string title) {
            if (!suppress) {
                ShowErrorDialog(title, Strings.ErrorGenericThumbnailHandleError, ex.Message);
            }

            UnsetThumbnail();
        }

        /// <summary>Automatically sizes the window in order to accomodate the thumbnail p times.</summary>
        /// <param name="p">Scale of the thumbnail to consider.</param>
        private void FitToThumbnail(double p) {
            try {
                Size originalSize = _thumbnailPanel.ThumbnailPixelSize;
                Size fittedSize = new Size((int)(originalSize.Width * p), (int)(originalSize.Height * p));
                ClientSize = fittedSize;
                RefreshScreenLock();
            }
            catch (Exception ex) {
                ThumbnailError(ex, false, Strings.ErrorUnableToFit);
            }
        }

        #endregion

        #region Monitor window management

        private void InitializeControlPanel() {
            Controls.Clear();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.Text;
            Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 9.0f, FontStyle.Regular);
            MinimumSize = new Size(300, 220);
            ClientSize = new Size(Math.Max(ClientSize.Width, 326), Math.Max(ClientSize.Height, 234));

            var panel = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(14, 12, 14, 14),
                BackColor = EveUiPalette.Background
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var header = new Panel {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 10),
                BackColor = EveUiPalette.Panel
            };
            header.Paint += ControlPanelHeader_Paint;

            var title = new Label {
                Dock = DockStyle.Top,
                Height = 26,
                Text = "OnTopReplica",
                Font = new Font(Font.FontFamily, 13.0f, FontStyle.Bold),
                ForeColor = EveUiPalette.TextBright,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 6, 10, 0)
            };

            var version = new Label {
                Dock = DockStyle.Top,
                Height = 21,
                Text = string.Format("CONTROL PANEL  {0}", Application.ProductVersion),
                Font = new Font(Font.FontFamily, 8.0f, FontStyle.Regular),
                ForeColor = EveUiPalette.TextMuted,
                BackColor = Color.Transparent,
                Padding = new Padding(11, 0, 10, 0)
            };
            header.Controls.Add(version);
            header.Controls.Add(title);

            _addMonitorButton = CreateControlButton("新增监视窗口", Resources.list);
            _addMonitorButton.Click += AddMonitorButton_Click;

            _settingsButton = CreateControlButton(Strings.MenuSettings, Resources.xiao_wrench);
            _settingsButton.Click += (sender, args) => ShowSettingsPanel();

            _exitButton = CreateControlButton(Strings.MenuClose, Resources.close_new);
            _exitButton.Click += (sender, args) => ExitApplication();

            panel.Controls.Add(header, 0, 0);
            panel.Controls.Add(_addMonitorButton, 0, 1);
            panel.Controls.Add(_settingsButton, 0, 2);
            panel.Controls.Add(_exitButton, 0, 3);

            Controls.Add(panel);
        }

        private Button CreateControlButton(string text, Image image) {
            var button = new Button {
                Text = text,
                Image = image,
                Dock = DockStyle.Fill,
                Height = 32,
                Margin = new Padding(0, 0, 0, 7),
                Padding = new Padding(10, 0, 10, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = EveUiPalette.Button,
                ForeColor = EveUiPalette.Text,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = EveUiPalette.Border;
            button.FlatAppearance.MouseOverBackColor = EveUiPalette.ButtonHover;
            button.FlatAppearance.MouseDownBackColor = EveUiPalette.ButtonPressed;
            return button;
        }

        private void ControlPanelHeader_Paint(object sender, PaintEventArgs e) {
            var rect = ((Control)sender).ClientRectangle;
            using (var border = new Pen(EveUiPalette.Border))
            using (var accent = new Pen(EveUiPalette.Accent)) {
                e.Graphics.DrawRectangle(border, 0, 0, rect.Width - 1, rect.Height - 1);
                e.Graphics.DrawLine(accent, 1, rect.Height - 2, rect.Width - 2, rect.Height - 2);
            }
        }

        private void AddMonitorButton_Click(object sender, EventArgs e) {
            ShowMonitorSelectionMenu(_addMonitorButton);
        }

        private void ShowMonitorSelectionMenu(Control anchor) {
            Point location = (anchor != null)
                ? new Point(0, anchor.Height)
                : PointToClient(MousePosition);

            if (anchor != null)
                menuWindows.Show(anchor, location);
            else
                menuWindows.Show(this, location);
        }

        private void WindowListManager_WindowSelected(object sender, WindowSelection e) {
            if (e.Handle == null)
                return;

            CreateMonitorForm(e.Handle, e.Region);
            EnsureMainFormVisible();
        }

        private void MonitorForm_FormClosed(object sender, FormClosedEventArgs e) {
            var monitorForm = sender as MonitorForm;
            if (monitorForm != null) {
                monitorForm.FormClosed -= MonitorForm_FormClosed;
                _monitorForms.Remove(monitorForm);
            }
        }

        private void CloseMonitorForms() {
            foreach (var monitorForm in _monitorForms.ToArray()) {
                if (!monitorForm.IsDisposed)
                    monitorForm.Close();
            }
            _monitorForms.Clear();
        }

        #endregion

        #region Accessors

        /// <summary>
        /// Gets the form's thumbnail panel.
        /// </summary>
        public ThumbnailPanel ThumbnailPanel {
            get {
                return _thumbnailPanel;
            }
        }

        /// <summary>
        /// Gets the form's message pump manager.
        /// </summary>
        public MessagePumpManager MessagePumpManager {
            get {
                return _msgPumpManager;
            }
        }

        /// <summary>
        /// Gets the form's window list drop down menu.
        /// </summary>
        public ContextMenuStrip MenuWindows {
            get {
                return menuWindows;
            }
        }

        /// <summary>
        /// Retrieves the window handle of the currently cloned thumbnail.
        /// </summary>
        public WindowHandle CurrentThumbnailWindowHandle {
            get;
            private set;
        }

        #endregion
        
    }
}
