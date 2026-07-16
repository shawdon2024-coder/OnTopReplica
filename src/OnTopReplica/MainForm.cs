using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OnTopReplica.Native;
using OnTopReplica.Properties;
using OnTopReplica.StartupOptions;
using OnTopReplica.Update;
using OnTopReplica.WindowSeekers;
using WindowsFormsAero.Dwm;
using WindowsFormsAero.TaskDialog;

namespace OnTopReplica {

    partial class MainForm : AspectRatioForm, IThumbnailRegionHost {

        static readonly Size ControlPanelSize = new Size(420, 265);

        //GUI elements
        ThumbnailPanel _thumbnailPanel;
        ContextMenuStrip _monitorSelectionMenu;

        //Managers
        readonly MessagePumpManager _msgPumpManager = new MessagePumpManager();
        WindowListMenuManager _windowListManager;
        WindowListMenuManager _monitorSelectionWindowListManager;
        public FullscreenFormManager FullscreenManager { get; private set; }

        Options _startupOptions;
        bool _isExiting;
        readonly List<MonitorForm> _monitorForms = new List<MonitorForm>();
        MonitorForm _lastMonitorForm;
        MonitorForm _groupMonitorForm;
        WindowHandle _lastMonitorHandle;
        Point _lastMonitorLocation;
        Size _lastMonitorSize;
        bool _lastMonitorVisualFrameVisible;
        bool _hasLastMonitorDisplayState;
        EveNavigationButton _addMonitorButton;
        EveNavigationButton _settingsButton;
        EveNavigationButton _exitButton;
        EvePrimaryCommand _primaryMonitorCommand;
        Label _monitorCountLabel;
        Label _workspaceTitleLabel;
        TableLayoutPanel _workspaceLayout;
        Panel _workspaceContent;
        SidePanels.OptionsPanel _embeddedSettingsPanel;
        readonly ToolTip _controlPanelToolTip = new ToolTip();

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
            _monitorSelectionMenu = new ContextMenuStrip(components);

            RemoveRightClickMenuImages(
                menuContext, menuWindows, menuOpacity, menuResize, menuFullscreenContext, _monitorSelectionMenu);

            Asztal.Szótár.NativeToolStripRenderer.SetContextMenuFontScale(
                menuContext, menuWindows, menuOpacity, menuResize, menuFullscreenContext, _monitorSelectionMenu
            );

            //Set native renderer on context menus
            Asztal.Szótár.NativeToolStripRenderer.SetToolStripRenderer(
                menuContext, menuWindows, menuOpacity, menuResize, menuFullscreenContext, _monitorSelectionMenu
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
            GlassMargins = Padding.Empty;

            //Managers
            _msgPumpManager.Initialize(this);
            _windowListManager = new WindowListMenuManager(this, menuWindows, () => null);
            _windowListManager.ParentMenus = new System.Windows.Forms.ContextMenuStrip[] {
                menuContext, menuFullscreenContext
            };
            _windowListManager.WindowSelected += WindowListManager_WindowSelected;
            _monitorSelectionWindowListManager =
                new WindowListMenuManager(this, _monitorSelectionMenu, () => null);
            _monitorSelectionWindowListManager.WindowSelected += WindowListManager_WindowSelected;

            //Platform specific form initialization
            Program.Platform.PostHandleFormInit(this);
        }

        protected override void OnShown(EventArgs e) {
            Log.Write("Main form shown");
            base.OnShown(e);

            Program.Platform.OnFormShown(this);

            RestoreMainControlPanelLocation();

            //Apply startup options
            _startupOptions.Apply(this);
        }

        private void RestoreMainControlPanelLocation() {
            if (!Settings.Default.HasMainControlPanelLocation)
                return;

            Point savedLocation = Settings.Default.MainControlPanelLocation;
            Rectangle workingArea = Screen.FromRectangle(new Rectangle(savedLocation, Size)).WorkingArea;
            int x = Math.Min(Math.Max(savedLocation.X, workingArea.Left),
                Math.Max(workingArea.Left, workingArea.Right - Width));
            int y = Math.Min(Math.Max(savedLocation.Y, workingArea.Top),
                Math.Max(workingArea.Top, workingArea.Bottom - Height));

            StartPosition = FormStartPosition.Manual;
            Location = new Point(x, y);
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

            CloseEmbeddedSettings();
            _msgPumpManager.Dispose();
            CaptureLastMonitorState();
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
        public MonitorForm SetThumbnail(WindowHandle handle, ThumbnailRegion region) {
            return CreateMonitorForm(handle, region);
        }

        public MonitorForm CreateMonitorForm(WindowHandle handle, ThumbnailRegion region) {
            try {
                Log.Write("Creating monitor form for HWND {0} of class {1}", handle.Handle, handle.Class);

                var monitorForm = new MonitorForm(handle, region);
                monitorForm.FormClosed += MonitorForm_FormClosed;
                monitorForm.ThumbnailChanged += MonitorForm_ThumbnailChanged;
                _monitorForms.Add(monitorForm);
                _lastMonitorForm = monitorForm;
                monitorForm.Show();
                UpdateMonitorCount();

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

            _msgPumpManager.Get<MessagePumpProcessors.GroupSwitchManager>().Disable();
            _groupMonitorForm = CreateMonitorForm(handles[0], null);
            if (_groupMonitorForm == null)
                return;

            //Handle if no real group
            if (handles.Count == 1)
                return;

            _msgPumpManager.Get<MessagePumpProcessors.GroupSwitchManager>().EnableGroupMode(handles);
        }

        public void SetGroupMonitorThumbnail(WindowHandle handle) {
            if (_groupMonitorForm == null || _groupMonitorForm.IsDisposed)
                return;

            _groupMonitorForm.SetThumbnail(handle, null);
        }

        public void HandleTargetWindowDestroyed(IntPtr handle) {
            bool groupTargetDestroyed = (_groupMonitorForm != null &&
                !_groupMonitorForm.IsDisposed &&
                _groupMonitorForm.IsTrackingTarget(handle));

            foreach (var monitorForm in _monitorForms.ToArray()) {
                if (!monitorForm.IsDisposed && monitorForm.IsTrackingTarget(handle))
                    monitorForm.UnsetThumbnail();
            }

            if (groupTargetDestroyed) {
                _msgPumpManager.Get<MessagePumpProcessors.GroupSwitchManager>().Disable();
                _groupMonitorForm = null;
            }
        }

        /// <summary>
        /// Disables the cloned thumbnail.
        /// </summary>
        public void UnsetThumbnail() {
            foreach (var monitorForm in _monitorForms.ToArray()) {
                if (!monitorForm.IsDisposed)
                    monitorForm.UnsetThumbnail();
            }

            _lastMonitorForm = null;
            _lastMonitorHandle = null;
            _hasLastMonitorDisplayState = false;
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
            MinimumSize = ControlPanelSize;
            MaximumSize = ControlPanelSize;
            ClientSize = ControlPanelSize;

            var frame = new EveFramePanel {
                Dock = DockStyle.Fill,
                Padding = new Padding(2)
            };

            var layout = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                BackColor = EveUiPalette.Background,
                Padding = new Padding(1)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var header = new EveTitleBar {
                Dock = DockStyle.Fill,
                Text = string.Format("OnTopReplica v{0}", Application.ProductVersion),
                Subtitle = string.Empty
            };
            header.MouseDown += TitleBar_MouseDown;
            header.MouseClick += TitleBar_MouseClick;

            var minimizeButton = CreateNavigationButton(EveGlyph.Minimize, Strings.ControlPanelMinimizeTT, false, false);
            minimizeButton.Dock = DockStyle.Right;
            minimizeButton.Width = 48;
            minimizeButton.GlyphSize = 19;
            minimizeButton.Margin = Padding.Empty;
            minimizeButton.Click += (sender, args) => WindowState = FormWindowState.Minimized;

            var closeToTrayButton = CreateNavigationButton(EveGlyph.Close, Strings.ControlPanelHideToTrayTT, false, false);
            closeToTrayButton.Dock = DockStyle.Right;
            closeToTrayButton.Width = 48;
            closeToTrayButton.GlyphSize = 19;
            closeToTrayButton.Margin = Padding.Empty;
            closeToTrayButton.Click += (sender, args) => Program.Platform.HideForm(this);
            header.Controls.Add(minimizeButton);
            header.Controls.Add(closeToTrayButton);

            var rail = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(3, 10, 3, 3),
                BackColor = EveUiPalette.TitleBar
            };
            rail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            rail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            rail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            rail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            rail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _addMonitorButton = CreateNavigationButton(EveGlyph.Monitor, Strings.ControlPanelAddMonitor, true, false);
            _addMonitorButton.Click += MonitorDashboardButton_Click;

            _settingsButton = CreateNavigationButton(EveGlyph.Settings, Strings.MenuSettings, false, false);
            _settingsButton.GlyphSize = 22;
            _settingsButton.Click += (sender, args) => ShowSettingsPanel();

            var aboutButton = CreateNavigationButton(EveGlyph.About, Strings.MenuAbout, false, false);
            aboutButton.GlyphSize = 20;
            aboutButton.Click += Menu_About_click;

            _exitButton = CreateNavigationButton(EveGlyph.Exit, Strings.MenuClose, false, true);
            _exitButton.GlyphSize = 22;
            _exitButton.Click += (sender, args) => ExitApplication();

            rail.Controls.Add(_addMonitorButton, 0, 0);
            rail.Controls.Add(_settingsButton, 0, 1);
            rail.Controls.Add(aboutButton, 0, 2);
            rail.Controls.Add(_exitButton, 0, 3);

            var workspace = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(18, 16, 18, 12),
                BackColor = EveUiPalette.Background
            };
            _workspaceLayout = workspace;
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _workspaceTitleLabel = new Label {
                Dock = DockStyle.Fill,
                Text = Strings.ControlPanelTitle,
                Font = new Font(Font.FontFamily, 8.0f, FontStyle.Bold),
                ForeColor = EveUiPalette.TextBright,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _monitorCountLabel = new Label {
                Dock = DockStyle.Fill,
                Font = new Font(Font.FontFamily, 7.5f, FontStyle.Regular),
                ForeColor = EveUiPalette.TextMuted,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _primaryMonitorCommand = new EvePrimaryCommand {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 5, 0, 0),
                Text = Strings.ControlPanelAddMonitor,
                Detail = Strings.ControlPanelTargetWindow,
                Glyph = EveGlyph.Monitor
            };
            _primaryMonitorCommand.MouseClick += AddMonitorButton_MouseClick;

            _workspaceContent = new Panel {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = EveUiPalette.Background
            };

            workspace.Controls.Add(_workspaceTitleLabel, 0, 0);
            workspace.Controls.Add(_monitorCountLabel, 0, 1);
            workspace.Controls.Add(_primaryMonitorCommand, 0, 2);
            workspace.Controls.Add(_workspaceContent, 0, 3);

            var titleDivider = new Panel {
                Dock = DockStyle.Fill,
                BackColor = EveUiPalette.Border,
                Margin = Padding.Empty
            };

            layout.Controls.Add(header, 0, 0);
            layout.SetColumnSpan(header, 2);
            layout.Controls.Add(titleDivider, 0, 1);
            layout.SetColumnSpan(titleDivider, 2);
            layout.Controls.Add(rail, 0, 2);
            layout.Controls.Add(workspace, 1, 2);

            frame.Controls.Add(layout);
            Controls.Add(frame);
            UpdateMonitorCount();
        }

        private EveNavigationButton CreateNavigationButton(EveGlyph glyph, string toolTip, bool active, bool destructive) {
            var button = new EveNavigationButton {
                Glyph = glyph,
                IsActive = active,
                IsDestructive = destructive,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            _controlPanelToolTip.SetToolTip(button, toolTip);
            return button;
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();
            MessagingMethods.SendMessage(Handle, WM.NCLBUTTONDOWN, new IntPtr(HT.CAPTION), IntPtr.Zero);
        }

        private void TitleBar_MouseClick(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Right)
                OpenContextMenu(MousePosition);
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private void AddMonitorButton_MouseClick(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left || _primaryMonitorCommand == null)
                return;

            ShowMonitorDashboard();
            ShowMonitorSelectionMenu();
        }

        private void ShowMonitorSelectionMenu() {
            _monitorSelectionWindowListManager.PrepareMenu();
            Point menuLocation = _primaryMonitorCommand.PointToScreen(
                new Point(_primaryMonitorCommand.ClientSize.Width, 0));
            Size menuSize = _monitorSelectionMenu.GetPreferredSize(Size.Empty);
            Rectangle workingArea = Screen.FromPoint(menuLocation).WorkingArea;

            if (menuLocation.Y + menuSize.Height > workingArea.Bottom)
                menuLocation.Y = Math.Max(workingArea.Top, workingArea.Bottom - menuSize.Height);

            _monitorSelectionMenu.Show(menuLocation);
        }

        private void MonitorDashboardButton_Click(object sender, EventArgs e) {
            ShowMonitorDashboard();
        }

        private void ShowMonitorDashboard() {
            CloseEmbeddedSettings();
            SetWorkspaceLayout(false);
            _addMonitorButton.IsActive = true;
            _settingsButton.IsActive = false;
            _workspaceTitleLabel.Visible = true;
            _monitorCountLabel.Visible = true;
            _primaryMonitorCommand.Visible = true;
        }

        private void ShowEmbeddedSettings() {
            if (_workspaceContent == null)
                return;

            _addMonitorButton.IsActive = false;
            _settingsButton.IsActive = true;
            _workspaceTitleLabel.Visible = false;
            _monitorCountLabel.Visible = false;
            _primaryMonitorCommand.Visible = false;
            SetWorkspaceLayout(true);

            if (_embeddedSettingsPanel != null)
                return;

            _embeddedSettingsPanel = new SidePanels.OptionsPanel {
                Dock = DockStyle.Fill,
                MinimumSize = Size.Empty
            };
            _embeddedSettingsPanel.RequestClosing += EmbeddedSettings_RequestClosing;
            _workspaceContent.Controls.Add(_embeddedSettingsPanel);
            _embeddedSettingsPanel.OnFirstShown(this);
        }

        private void EmbeddedSettings_RequestClosing(object sender, EventArgs e) {
            ShowMonitorDashboard();
        }

        private void CloseEmbeddedSettings() {
            if (_embeddedSettingsPanel == null)
                return;

            _embeddedSettingsPanel.RequestClosing -= EmbeddedSettings_RequestClosing;
            _embeddedSettingsPanel.OnClosing(this);
            _workspaceContent.Controls.Remove(_embeddedSettingsPanel);
            _embeddedSettingsPanel.Dispose();
            _embeddedSettingsPanel = null;
        }

        private void SetWorkspaceLayout(bool settingsVisible) {
            if (_workspaceLayout == null)
                return;

            _workspaceLayout.RowStyles[0].Height = settingsVisible ? 0F : 18F;
            _workspaceLayout.RowStyles[1].Height = settingsVisible ? 0F : 18F;
            _workspaceLayout.RowStyles[2].Height = settingsVisible ? 0F : 64F;
            _workspaceLayout.RowStyles[3].SizeType = SizeType.Percent;
            _workspaceLayout.RowStyles[3].Height = 100F;
        }

        private static void RemoveRightClickMenuImages(params ContextMenuStrip[] menus) {
            foreach (ContextMenuStrip menu in menus) {
                menu.ShowImageMargin = false;
                RemoveMenuItemImages(menu.Items);
            }
        }

        private static void RemoveMenuItemImages(ToolStripItemCollection items) {
            foreach (ToolStripItem item in items) {
                item.Image = null;

                var menuItem = item as ToolStripMenuItem;
                var dropDown = menuItem == null ? null : menuItem.DropDown as ToolStripDropDownMenu;
                if (dropDown == null)
                    continue;

                dropDown.ShowImageMargin = false;
                RemoveMenuItemImages(dropDown.Items);
            }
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
                monitorForm.ThumbnailChanged -= MonitorForm_ThumbnailChanged;
                _monitorForms.Remove(monitorForm);
                if (ReferenceEquals(_lastMonitorForm, monitorForm))
                    _lastMonitorForm = FindLastMonitorWithThumbnail();
                if (ReferenceEquals(_groupMonitorForm, monitorForm)) {
                    _groupMonitorForm = null;
                    _msgPumpManager.Get<MessagePumpProcessors.GroupSwitchManager>().Disable();
                }
                UpdateMonitorCount();
            }
        }

        private void MonitorForm_ThumbnailChanged(object sender, EventArgs e) {
            var monitorForm = sender as MonitorForm;
            if (monitorForm == null)
                return;

            if (monitorForm.CurrentThumbnailWindowHandle != null) {
                _lastMonitorForm = monitorForm;
                CaptureLastMonitorState();
            }
            else if (ReferenceEquals(_lastMonitorForm, monitorForm)) {
                _lastMonitorForm = FindLastMonitorWithThumbnail();
                if (_lastMonitorForm != null)
                    CaptureLastMonitorState();
                else if (!_isExiting) {
                    _lastMonitorHandle = null;
                    _hasLastMonitorDisplayState = false;
                }
            }
        }

        private void CaptureLastMonitorState() {
            var monitorForm = _lastMonitorForm;
            if (monitorForm == null || monitorForm.IsDisposed || monitorForm.CurrentThumbnailWindowHandle == null)
                monitorForm = FindLastMonitorWithThumbnail();

            if (monitorForm == null)
                return;

            _lastMonitorForm = monitorForm;
            _lastMonitorHandle = monitorForm.CurrentThumbnailWindowHandle;
            _lastMonitorLocation = monitorForm.Location;
            _lastMonitorSize = monitorForm.ClientSize;
            _lastMonitorVisualFrameVisible = monitorForm.VisualFrameVisible;
            _hasLastMonitorDisplayState = true;
        }

        private MonitorForm FindLastMonitorWithThumbnail() {
            for (int i = _monitorForms.Count - 1; i >= 0; i--) {
                var monitorForm = _monitorForms[i];
                if (!monitorForm.IsDisposed && monitorForm.CurrentThumbnailWindowHandle != null)
                    return monitorForm;
            }

            return null;
        }

        private void UpdateMonitorCount() {
            if (_monitorCountLabel == null)
                return;

            _monitorCountLabel.Text = string.Format(Strings.ControlPanelMonitorCount, _monitorForms.Count);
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
            get {
                if (_lastMonitorForm == null || _lastMonitorForm.IsDisposed)
                    _lastMonitorForm = FindLastMonitorWithThumbnail();

                if (_lastMonitorForm != null && _lastMonitorForm.CurrentThumbnailWindowHandle != null)
                    return _lastMonitorForm.CurrentThumbnailWindowHandle;

                return _lastMonitorHandle;
            }
        }

        public bool HasLastMonitorDisplayState {
            get { return _hasLastMonitorDisplayState; }
        }

        public Point LastMonitorLocation {
            get { return _lastMonitorLocation; }
        }

        public Size LastMonitorSize {
            get { return _lastMonitorSize; }
        }

        public bool LastMonitorVisualFrameVisible {
            get { return _lastMonitorVisualFrameVisible; }
        }

        #endregion
        
    }
}
