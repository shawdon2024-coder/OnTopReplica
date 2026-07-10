using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OnTopReplica.Native;
using OnTopReplica.Properties;
using WindowsFormsAero.TaskDialog;

namespace OnTopReplica {

    class MonitorForm : AspectRatioForm {

        readonly ThumbnailPanel _thumbnailPanel;
        readonly WindowListMenuManager _windowListManager;
        readonly MonitorFullscreenFormManager _fullscreenManager;

        readonly ContextMenuStrip _menuContext;
        readonly ContextMenuStrip _menuWindows;
        readonly ContextMenuStrip _menuOpacity;
        readonly ContextMenuStrip _menuResize;
        readonly ContextMenuStrip _menuFullscreenContext;

        readonly ToolStripMenuItem _selectRegionToolStripMenuItem;
        readonly ToolStripMenuItem _clickForwardingToolStripMenuItem;
        readonly ToolStripMenuItem _clickThroughToolStripMenuItem;
        readonly ToolStripMenuItem _resizeToolStripMenuItem;
        readonly ToolStripMenuItem _chromeToolStripMenuItem;
        readonly ToolStripMenuItem _restorePositionAndSizeToolStripMenuItem;
        readonly ToolStripMenuItem _disabledToolStripMenuItem;
        readonly ToolStripMenuItem _enabledToolStripMenuItem;
        readonly ToolStripMenuItem _modeStandardToolStripMenuItem;
        readonly ToolStripMenuItem _modeFullscreenToolStripMenuItem;
        readonly ToolStripMenuItem _modeAllScreensToolStripMenuItem;

        readonly Panel _titleBar;
        readonly Color _accentColor;
        readonly ThumbnailPanel.RegionDrawnHandler _quickRegionDrawingHandler;
        readonly FormBorderStyle _defaultBorderStyle;
        readonly Color _defaultNonClickTransparencyKey;

        static int _nextAccentIndex;

        bool _clickThrough;
        Timer _clickThroughComeBackTimer;
        long _clickThroughComeBackTicks;
        bool _positionLocked;
        bool _restoringLockedPosition;
        Point _lockedLocation;

        const int FixMargin = 10;
        const int TitleBarHeight = 18;
        const int FrameThickness = 2;
        const double ClickThroughHoverOpacity = 0.6;
        const int ClickThroughComeBackTimerInterval = 1000;

        public MonitorForm(WindowHandle handle, ThumbnailRegion region) {
            _fullscreenManager = new MonitorFullscreenFormManager(this);
            _quickRegionDrawingHandler = new ThumbnailPanel.RegionDrawnHandler(HandleQuickRegionDrawn);
            _accentColor = EveUiPalette.GetMonitorAccent(_nextAccentIndex++);

            Text = string.Empty;
            TopMost = true;
            ShowInTaskbar = false;
            HideCaption = true;
            MinimumSize = new Size(160, 116);
            Size = new Size(340, 258);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.Text;
            Padding = new Padding(FrameThickness);
            ExtraPadding = new Padding(FrameThickness * 2, TitleBarHeight + (FrameThickness * 2), FrameThickness * 2, FrameThickness * 2);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _defaultNonClickTransparencyKey = TransparencyKey;
            _defaultBorderStyle = FormBorderStyle;

            _thumbnailPanel = new ThumbnailPanel {
                Location = Point.Empty,
                Dock = DockStyle.Fill
            };
            _thumbnailPanel.CloneClick += Thumbnail_CloneClick;
            Controls.Add(_thumbnailPanel);

            _titleBar = new Panel {
                Dock = DockStyle.Top,
                Height = TitleBarHeight,
                Cursor = Cursors.SizeAll,
                BackColor = EveUiPalette.TitleBar
            };
            _titleBar.Paint += TitleBar_Paint;
            _titleBar.MouseDown += TitleBar_MouseDown;
            _titleBar.MouseClick += TitleBar_MouseClick;
            Controls.Add(_titleBar);
            _titleBar.BringToFront();

            _menuContext = new ContextMenuStrip();
            _menuWindows = new ContextMenuStrip();
            _menuOpacity = new ContextMenuStrip();
            _menuResize = new ContextMenuStrip();
            _menuFullscreenContext = new ContextMenuStrip();

            _selectRegionToolStripMenuItem = new ToolStripMenuItem(Strings.MenuRegion, Resources.regions, Menu_Region_click);
            _clickForwardingToolStripMenuItem = new ToolStripMenuItem(Strings.MenuClickForwarding, Resources.clickforwarding, Menu_ClickForwarding_click);
            _clickThroughToolStripMenuItem = new ToolStripMenuItem(Strings.MenuClickThrough, Resources.window_opacity, Menu_ClickThrough_click);
            _resizeToolStripMenuItem = new ToolStripMenuItem(Strings.MenuResize) {
                DropDown = _menuResize
            };
            _chromeToolStripMenuItem = new ToolStripMenuItem(Strings.MenuChrome, null, Menu_Chrome_click);
            _restorePositionAndSizeToolStripMenuItem = new ToolStripMenuItem(Strings.MenuRecall, null, Menu_Resize_RecallPosition_click) {
                ToolTipText = Strings.MenuRecallTT
            };
            _disabledToolStripMenuItem = new ToolStripMenuItem(Strings.MenuPosDisabled, Resources.pos_null, Menu_Position_Disable);
            _enabledToolStripMenuItem = new ToolStripMenuItem(Strings.MenuPosEnabled, Resources.window_border16, Menu_Position_Enable);
            _modeStandardToolStripMenuItem = new ToolStripMenuItem("Standard", null, Menu_Fullscreen_Mode_Standard_click);
            _modeFullscreenToolStripMenuItem = new ToolStripMenuItem("Fullscreen", null, Menu_Fullscreen_Mode_Fullscreen_click);
            _modeAllScreensToolStripMenuItem = new ToolStripMenuItem("All screens", null, Menu_Fullscreen_Mode_AllScreens_click);

            InitializeMenus();

            _windowListManager = new WindowListMenuManager(this, _menuWindows, () => CurrentThumbnailWindowHandle);
            _windowListManager.ParentMenus = new[] { _menuContext, _menuFullscreenContext };
            _windowListManager.WindowSelected += WindowListManager_WindowSelected;

            Asztal.Szótár.NativeToolStripRenderer.SetToolStripRenderer(
                _menuContext, _menuWindows, _menuOpacity, _menuResize, _menuFullscreenContext
            );

            KeyPreview = true;

            SetThumbnail(handle, region);
        }

        private void InitializeMenus() {
            var menuContextWindows = new ToolStripMenuItem(Strings.MenuWindows, Resources.list) {
                DropDown = _menuWindows,
                ToolTipText = Strings.MenuWindowsTT
            };
            var advancedToolStripMenuItem = new ToolStripMenuItem(Strings.MenuAdvanced, Resources.xiao_wrench);
            advancedToolStripMenuItem.DropDownOpening += Menu_Advanced_opening;
            advancedToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                _clickForwardingToolStripMenuItem,
                _clickThroughToolStripMenuItem,
                new ToolStripMenuItem(Strings.MenuRestoreLast, null, Menu_RestoreLastWindow_click) {
                    ToolTipText = Strings.MenuRestoreLastTT
                }
            });

            var opacityToolStripMenuItem = new ToolStripMenuItem(Strings.MenuOpacity, Resources.window_opacity) {
                DropDown = _menuOpacity
            };
            _menuOpacity.Items.AddRange(new ToolStripItem[] {
                CreateOpacityMenuItem("100%", 1.0),
                CreateOpacityMenuItem("75%", 0.75),
                CreateOpacityMenuItem("50%", 0.5),
                CreateOpacityMenuItem("25%", 0.25)
            });
            _menuOpacity.Opening += Menu_Opacity_opening;

            _menuResize.Items.AddRange(new ToolStripItem[] {
                new ToolStripMenuItem(Strings.MenuFitDouble, null, Menu_Resize_Double),
                new ToolStripMenuItem(Strings.MenuFitOriginal, null, Menu_Resize_FitToWindow),
                new ToolStripMenuItem(Strings.MenuFitHalf, null, Menu_Resize_Half),
                new ToolStripMenuItem(Strings.MenuFitQuarter, null, Menu_Resize_Quarter),
                new ToolStripSeparator(),
                new ToolStripMenuItem(Strings.MenuFitFullscreen, Resources.fullscreen, Menu_Resize_Fullscreen),
                new ToolStripSeparator(),
                _restorePositionAndSizeToolStripMenuItem
            });
            _menuResize.Opening += Menu_Resize_opening;

            var dockToolStripMenuItem = new ToolStripMenuItem(Strings.MenuPosition, Resources.window_border16);
            dockToolStripMenuItem.DropDownOpening += Menu_Position_Opening;
            dockToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                _enabledToolStripMenuItem,
                _disabledToolStripMenuItem
            });

            _menuContext.Items.AddRange(new ToolStripItem[] {
                menuContextWindows,
                _selectRegionToolStripMenuItem,
                advancedToolStripMenuItem,
                opacityToolStripMenuItem,
                _resizeToolStripMenuItem,
                dockToolStripMenuItem,
                _chromeToolStripMenuItem,
                new ToolStripMenuItem(Strings.MenuReduce, Resources.minimize, Menu_Reduce_click),
                new ToolStripSeparator(),
                new ToolStripMenuItem(Strings.MenuClose, Resources.close_new, Menu_Close_click)
            });
            _menuContext.Opening += Menu_opening;

            var fullscreenWindows = new ToolStripMenuItem(Strings.MenuWindows, Resources.list) {
                DropDown = _menuWindows,
                ToolTipText = Strings.MenuWindowsTT
            };
            var fullscreenOpacity = new ToolStripMenuItem(Strings.MenuOpacity, Resources.window_opacity) {
                DropDown = _menuOpacity
            };
            var modeToolStripMenuItem = new ToolStripMenuItem("Mode");
            modeToolStripMenuItem.DropDownOpening += Menu_Fullscreen_Mode_opening;
            modeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                _modeStandardToolStripMenuItem,
                _modeFullscreenToolStripMenuItem,
                _modeAllScreensToolStripMenuItem
            });

            _menuFullscreenContext.Items.AddRange(new ToolStripItem[] {
                fullscreenWindows,
                modeToolStripMenuItem,
                fullscreenOpacity,
                new ToolStripMenuItem(Strings.MenuClickThrough, Resources.clickforwarding, Menu_ClickThrough_click),
                new ToolStripMenuItem(Strings.MenuQuitFullscreen, Resources.close_new, Menu_Fullscreen_ExitFullscreen_click)
            });
        }

        private ToolStripMenuItem CreateOpacityMenuItem(string text, double opacity) {
            return new ToolStripMenuItem(text, null, Menu_Opacity_click) {
                Tag = opacity
            };
        }

        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);

            KeepAspectRatio = false;
            GlassMargins = new Padding(-1);
        }

        protected override void OnClosing(CancelEventArgs e) {
            base.OnClosing(e);

            UnsetThumbnail();
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            DrawMonitorFrame(e.Graphics);
        }

        protected override void OnMove(EventArgs e) {
            base.OnMove(e);

            if (!_positionLocked || _restoringLockedPosition || Location == _lockedLocation)
                return;

            try {
                _restoringLockedPosition = true;
                Location = _lockedLocation;
            }
            finally {
                _restoringLockedPosition = false;
            }
        }

        protected override void OnResizeEnd(EventArgs e) {
            base.OnResizeEnd(e);

            RefreshScreenLock();
        }

        protected override void OnResizing(EventArgs e) {
            if (_thumbnailPanel.IsShowingThumbnail) {
                SetAspectRatio(_thumbnailPanel.ThumbnailPixelSize, false);
            }
        }

        protected override void OnActivated(EventArgs e) {
            base.OnActivated(e);

            if (ClickThroughEnabled) {
                ClickThroughEnabled = false;
            }
        }

        protected override void OnDeactivate(EventArgs e) {
            base.OnDeactivate(e);

            if (!_fullscreenManager.IsFullscreen) {
                TopMost = false;
                TopMost = true;
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e) {
            base.OnMouseWheel(e);

            if (!_fullscreenManager.IsFullscreen) {
                if (_thumbnailPanel.IsShowingThumbnail) {
                    SetAspectRatio(_thumbnailPanel.ThumbnailPixelSize, false);
                }

                int change = (int)(e.Delta / 6.0);
                AdjustSize(change);

                RefreshScreenLock();
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e) {
            base.OnMouseDoubleClick(e);

            _fullscreenManager.Toggle();
        }

        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);

            if (e.Button == MouseButtons.Right) {
                OpenContextMenu(null);
            }
            else if (e.Button == MouseButtons.Left && !ClickForwardingEnabled) {
                SwitchToThumbnailWindow();
            }
        }

        protected override void OnKeyUp(KeyEventArgs e) {
            base.OnKeyUp(e);

            if (e.Modifiers == Keys.Alt) {
                if (e.KeyCode == Keys.Enter) {
                    e.Handled = true;
                    _fullscreenManager.Toggle();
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
            else if (e.KeyCode == Keys.F11) {
                e.Handled = true;
                _fullscreenManager.Toggle();
            }
            else if (e.KeyCode == Keys.Escape) {
                if (ClickThroughEnabled) {
                    ClickThroughEnabled = false;
                }
                else if (_fullscreenManager.IsFullscreen) {
                    _fullscreenManager.SwitchBack();
                }
                else if (ClickForwardingEnabled) {
                    ClickForwardingEnabled = false;
                }
            }
        }

        protected override void WndProc(ref Message m) {
            switch (m.Msg) {
                case WM.NCRBUTTONUP:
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
                    if (m.WParam.ToInt32() == HT.CAPTION) {
                        _fullscreenManager.Toggle();

                        m.Result = IntPtr.Zero;
                        return;
                    }
                    break;

                case WM.NCHITTEST:
                    if (ClickThroughEnabled) {
                        m.Result = (IntPtr)HT.TRANSPARENT;

                        RefreshClickThroughComeBack();
                        return;
                    }

                    base.WndProc(ref m);
                    if (m.Result.ToInt32() == HT.CLIENT && IsTitleBarHit(m.LParam)) {
                        m.Result = (IntPtr)HT.CAPTION;
                    }
                    return;
            }

            base.WndProc(ref m);
        }

        private bool IsTitleBarHit(IntPtr lParam) {
            if (_titleBar == null || !_titleBar.Visible)
                return false;

            Point clientPoint = PointToClient(new Point(GetSignedLoWord(lParam), GetSignedHiWord(lParam)));
            return _titleBar.Bounds.Contains(clientPoint);
        }

        private static int GetSignedLoWord(IntPtr value) {
            return (short)((long)value & 0xffff);
        }

        private static int GetSignedHiWord(IntPtr value) {
            return (short)(((long)value >> 16) & 0xffff);
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left || _fullscreenManager.IsFullscreen)
                return;

            ReleaseCapture();
            MessagingMethods.SendMessage(Handle, WM.NCLBUTTONDOWN, new IntPtr(HT.CAPTION), IntPtr.Zero);
        }

        private void TitleBar_MouseClick(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Right) {
                OpenContextMenu(MousePosition);
            }
        }

        private void TitleBar_Paint(object sender, PaintEventArgs e) {
            var rect = _titleBar.ClientRectangle;
            using (var back = new SolidBrush(EveUiPalette.TitleBar))
            using (var accent = new Pen(_accentColor))
            using (var dim = new Pen(EveUiPalette.Border)) {
                e.Graphics.FillRectangle(back, rect);
                e.Graphics.DrawLine(accent, 0, 0, rect.Width, 0);
                e.Graphics.DrawLine(dim, 0, rect.Height - 1, rect.Width, rect.Height - 1);

                for (int x = 8; x < Math.Min(rect.Width - 6, 58); x += 8) {
                    e.Graphics.DrawLine(accent, x, 6, x + 3, 6);
                }
            }
        }

        private void DrawMonitorFrame(Graphics graphics) {
            if (_fullscreenManager.IsFullscreen || ClientSize.Width <= 2 || ClientSize.Height <= 2)
                return;

            Rectangle outer = new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            Rectangle inner = Rectangle.Inflate(outer, -2, -2);
            using (var outerPen = new Pen(_accentColor))
            using (var innerPen = new Pen(EveUiPalette.BorderDark))
            using (var glowPen = new Pen(Color.FromArgb(96, _accentColor))) {
                graphics.DrawRectangle(outerPen, outer);
                graphics.DrawRectangle(innerPen, inner);
                graphics.DrawLine(glowPen, 2, TitleBarHeight, ClientSize.Width - 3, TitleBarHeight);
            }
        }

        private void SetVisualFrameVisible(bool visible) {
            if (_titleBar != null) {
                _titleBar.Visible = visible;
            }

            Padding = visible ? new Padding(FrameThickness) : Padding.Empty;
            ExtraPadding = visible
                ? new Padding(FrameThickness * 2, TitleBarHeight + (FrameThickness * 2), FrameThickness * 2, FrameThickness * 2)
                : Padding.Empty;
            Invalidate();
        }

        private void OpenContextMenu(Point? position) {
            Point menuPosition = position.GetValueOrDefault(MousePosition);
            if (_fullscreenManager.IsFullscreen) {
                _menuFullscreenContext.Show(menuPosition);
            }
            else {
                _menuContext.Show(menuPosition);
            }
        }

        public void SetThumbnail(WindowHandle handle, ThumbnailRegion region) {
            try {
                Log.Write("Cloning window HWND {0} of class {1}", handle.Handle, handle.Class);

                CurrentThumbnailWindowHandle = handle;
                _thumbnailPanel.SetThumbnailHandle(handle, region);

                SetAspectRatio(_thumbnailPanel.ThumbnailPixelSize, !_fullscreenManager.IsFullscreen);
            }
            catch (Exception ex) {
                Log.WriteException("Unable to set new thumbnail", ex);

                ThumbnailError(ex, false, Strings.ErrorUnableToCreateThumbnail);
                _thumbnailPanel.UnsetThumbnail();
            }
        }

        public void UnsetThumbnail() {
            CurrentThumbnailWindowHandle = null;
            _thumbnailPanel.UnsetThumbnail();

            KeepAspectRatio = false;
        }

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

        private void ThumbnailError(Exception ex, bool suppress, string title) {
            if (!suppress) {
                ShowErrorDialog(title, Strings.ErrorGenericThumbnailHandleError, ex.Message);
            }

            UnsetThumbnail();
        }

        private void ShowErrorDialog(string mainInstruction, string explanation, string errorMessage) {
            TaskDialog dlg = new TaskDialog(mainInstruction, Strings.ErrorGenericTitle, explanation) {
                CommonIcon = CommonIcon.Stop,
                IsExpanded = false
            };

            if (!string.IsNullOrEmpty(errorMessage)) {
                dlg.ExpandedInformation = Strings.ErrorGenericInfoText + errorMessage;
                dlg.ExpandedControlText = Strings.ErrorGenericInfoButton;
            }

            dlg.Show(this);
        }

        private void HandleQuickRegionDrawn(object sender, ThumbnailRegion region) {
            ThumbnailPanel.DrawMouseRegions = false;
            ThumbnailPanel.RegionDrawn -= _quickRegionDrawingHandler;

            SelectedThumbnailRegion = region;
        }

        private void Thumbnail_CloneClick(object sender, CloneClickEventArgs e) {
            if (CurrentThumbnailWindowHandle == null)
                return;

            Win32Helper.InjectFakeMouseClick(CurrentThumbnailWindowHandle.Handle, e);
        }

        private void WindowListManager_WindowSelected(object sender, WindowSelection e) {
            if (e.Handle == null) {
                UnsetThumbnail();
                return;
            }

            SetThumbnail(e.Handle, e.Region);
        }

        private void SwitchToThumbnailWindow() {
            if (CurrentThumbnailWindowHandle == null)
                return;

            Native.WindowManagerMethods.SetForegroundWindow(CurrentThumbnailWindowHandle.Handle);
        }

        private void Menu_opening(object sender, CancelEventArgs e) {
            if (_fullscreenManager.IsFullscreen) {
                e.Cancel = true;
                return;
            }

            bool showing = _thumbnailPanel.IsShowingThumbnail;

            _selectRegionToolStripMenuItem.Enabled = showing;
            _resizeToolStripMenuItem.Enabled = showing;
            _chromeToolStripMenuItem.Checked = IsChromeVisible;
            _clickForwardingToolStripMenuItem.Checked = ClickForwardingEnabled;
            _clickThroughToolStripMenuItem.Checked = ClickThroughEnabled;
            _chromeToolStripMenuItem.Enabled = showing;
            _clickThroughToolStripMenuItem.Enabled = showing;
            _clickForwardingToolStripMenuItem.Enabled = showing;
        }

        private void Menu_Advanced_opening(object sender, EventArgs e) {
            foreach (ToolStripItem item in ((ToolStripMenuItem)sender).DropDownItems) {
                var menuItem = item as ToolStripMenuItem;
                if (menuItem != null && menuItem.Text == Strings.MenuRestoreLast) {
                    menuItem.Checked = Settings.Default.RestoreLastWindow;
                }
            }
        }

        private void Menu_RestoreLastWindow_click(object sender, EventArgs e) {
            Settings.Default.RestoreLastWindow = !Settings.Default.RestoreLastWindow;
        }

        private void Menu_ClickForwarding_click(object sender, EventArgs e) {
            ClickForwardingEnabled = !ClickForwardingEnabled;
        }

        private void Menu_ClickThrough_click(object sender, EventArgs e) {
            ClickThroughEnabled = true;
        }

        private void Menu_Opacity_opening(object sender, CancelEventArgs e) {
            foreach (ToolStripItem item in _menuOpacity.Items) {
                var menuItem = item as ToolStripMenuItem;
                if (menuItem == null)
                    continue;

                menuItem.Checked = (((double)menuItem.Tag) == Opacity);
            }
        }

        private void Menu_Opacity_click(object sender, EventArgs e) {
            var item = (ToolStripMenuItem)sender;
            if (Visible) {
                Opacity = (double)item.Tag;
            }
        }

        private void Menu_Region_click(object sender, EventArgs e) {
            if (!_thumbnailPanel.IsShowingThumbnail)
                return;

            ThumbnailPanel.DrawMouseRegions = true;
            ThumbnailPanel.RegionDrawn += _quickRegionDrawingHandler;
        }

        private void Menu_Resize_opening(object sender, CancelEventArgs e) {
            if (!_thumbnailPanel.IsShowingThumbnail)
                e.Cancel = true;

            PopulateMonitorLayoutMenuItems();
        }

        private void Menu_Resize_Double(object sender, EventArgs e) {
            FitToThumbnail(2.0);
        }

        private void Menu_Resize_FitToWindow(object sender, EventArgs e) {
            FitToThumbnail(1.0);
        }

        private void Menu_Resize_Half(object sender, EventArgs e) {
            FitToThumbnail(0.5);
        }

        private void Menu_Resize_Quarter(object sender, EventArgs e) {
            FitToThumbnail(0.25);
        }

        private void Menu_Resize_Fullscreen(object sender, EventArgs e) {
            _fullscreenManager.SwitchFullscreen();
        }

        private void Menu_Resize_RecallPosition_click(object sender, EventArgs e) {
            using (var dialog = new ProfileNameDialog(
                Strings.MenuSaveMonitorLayout,
                Strings.ProfileManagerNameLabel,
                GetDefaultMonitorLayoutName())) {

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                if (Settings.Default.SavedMonitorLayouts == null)
                    Settings.Default.SavedMonitorLayouts = new StoredMonitorLayoutArray();

                Settings.Default.SavedMonitorLayouts.Add(new StoredMonitorLayout(
                    Bounds,
                    dialog.ProfileName,
                    Screen.FromControl(this).DeviceName));
                Settings.Default.Save();
            }
        }

        private void PopulateMonitorLayoutMenuItems() {
            int startIndex = _menuResize.Items.IndexOf(_restorePositionAndSizeToolStripMenuItem) + 1;
            while (_menuResize.Items.Count > startIndex) {
                _menuResize.Items.RemoveAt(startIndex);
            }

            var layouts = GetSavedMonitorLayouts();
            if (layouts.Length > 0) {
                _menuResize.Items.Add(new ToolStripSeparator());

                foreach (StoredMonitorLayout layout in layouts) {
                    var layoutItem = new ToolStripMenuItem(layout.Name);
                    layoutItem.Tag = layout;
                    layoutItem.Click += Menu_Resize_ApplyMonitorLayout_click;
                    _menuResize.Items.Add(layoutItem);
                }
            }

            _menuResize.Items.Add(new ToolStripSeparator());
            _menuResize.Items.Add(new ToolStripMenuItem(Strings.MenuManageMonitorLayouts, Resources.xiao_wrench, Menu_Resize_ManageMonitorLayouts_click));
        }

        private StoredMonitorLayout[] GetSavedMonitorLayouts() {
            if (Settings.Default.SavedMonitorLayouts == null || Settings.Default.SavedMonitorLayouts.Count == 0)
                return new StoredMonitorLayout[0];

            StoredMonitorLayout[] ret = new StoredMonitorLayout[Settings.Default.SavedMonitorLayouts.Count];
            Settings.Default.SavedMonitorLayouts.CopyTo(ret);

            Array.Sort<StoredMonitorLayout>(ret, (a, b) => {
                return a.Name.CompareTo(b.Name);
            });

            return ret;
        }

        private void Menu_Resize_ApplyMonitorLayout_click(object sender, EventArgs e) {
            var item = sender as ToolStripMenuItem;
            if (item == null)
                return;

            ApplyMonitorLayout(item.Tag as StoredMonitorLayout);
        }

        private void Menu_Resize_ManageMonitorLayouts_click(object sender, EventArgs e) {
            if (Settings.Default.SavedMonitorLayouts == null)
                Settings.Default.SavedMonitorLayouts = new StoredMonitorLayoutArray();

            using (var form = new ProfileManagerForm(
                Strings.MenuManageMonitorLayouts,
                Settings.Default.SavedMonitorLayouts,
                (profile, name) => ((StoredMonitorLayout)profile).Name = name,
                () => Settings.Default.Save())) {

                form.ShowDialog(this);
            }
        }

        private void ApplyMonitorLayout(StoredMonitorLayout layout) {
            if (layout == null)
                return;

            Bounds = GetVisibleMonitorLayoutBounds(layout);

            if (PositionLocked) {
                _lockedLocation = Location;
            }
        }

        private Rectangle GetVisibleMonitorLayoutBounds(StoredMonitorLayout layout) {
            Rectangle bounds = layout.Bounds;
            Rectangle workingArea = Screen.FromControl(this).WorkingArea;

            foreach (Screen screen in Screen.AllScreens) {
                if (!string.IsNullOrEmpty(layout.ScreenDeviceName) &&
                    string.Equals(screen.DeviceName, layout.ScreenDeviceName, StringComparison.OrdinalIgnoreCase)) {

                    workingArea = screen.WorkingArea;
                    break;
                }
            }

            if (!workingArea.IntersectsWith(bounds)) {
                workingArea = Screen.FromControl(this).WorkingArea;
            }

            int width = Math.Min(Math.Max(bounds.Width, MinimumSize.Width), workingArea.Width);
            int height = Math.Min(Math.Max(bounds.Height, MinimumSize.Height), workingArea.Height);
            int x = Math.Min(Math.Max(bounds.X, workingArea.Left), workingArea.Right - width);
            int y = Math.Min(Math.Max(bounds.Y, workingArea.Top), workingArea.Bottom - height);

            return new Rectangle(x, y, width, height);
        }

        private string GetDefaultMonitorLayoutName() {
            return string.Format("{0} {1}", Strings.MonitorLayoutDefaultName, DateTime.Now.ToString("yyyy-MM-dd HH-mm"));
        }

        private void Menu_Position_Opening(object sender, EventArgs e) {
            _enabledToolStripMenuItem.Checked = PositionLocked;
            _disabledToolStripMenuItem.Checked = !PositionLocked;
        }

        private void Menu_Position_Disable(object sender, EventArgs e) {
            PositionLocked = false;
        }

        private void Menu_Position_Enable(object sender, EventArgs e) {
            PositionLocked = true;
        }

        private void Menu_Reduce_click(object sender, EventArgs e) {
            Hide();
        }

        private void Menu_Chrome_click(object sender, EventArgs e) {
            IsChromeVisible = !IsChromeVisible;
        }

        private void Menu_Close_click(object sender, EventArgs e) {
            Close();
        }

        private void Menu_Fullscreen_ExitFullscreen_click(object sender, EventArgs e) {
            _fullscreenManager.SwitchBack();
        }

        private void Menu_Fullscreen_Mode_opening(object sender, EventArgs e) {
            var mode = Settings.Default.GetFullscreenMode();

            _modeStandardToolStripMenuItem.Checked = (mode == FullscreenMode.Standard);
            _modeFullscreenToolStripMenuItem.Checked = (mode == FullscreenMode.Fullscreen);
            _modeAllScreensToolStripMenuItem.Checked = (mode == FullscreenMode.AllScreens);
        }

        private void Menu_Fullscreen_Mode_Standard_click(object sender, EventArgs e) {
            Settings.Default.SetFullscreenMode(FullscreenMode.Standard);
            _fullscreenManager.SwitchFullscreen(FullscreenMode.Standard);
        }

        private void Menu_Fullscreen_Mode_Fullscreen_click(object sender, EventArgs e) {
            Settings.Default.SetFullscreenMode(FullscreenMode.Fullscreen);
            _fullscreenManager.SwitchFullscreen(FullscreenMode.Fullscreen);
        }

        private void Menu_Fullscreen_Mode_AllScreens_click(object sender, EventArgs e) {
            Settings.Default.SetFullscreenMode(FullscreenMode.AllScreens);
            _fullscreenManager.SwitchFullscreen(FullscreenMode.AllScreens);
        }

        public bool ClickForwardingEnabled {
            get {
                return _thumbnailPanel.ReportThumbnailClicks;
            }
            set {
                if (value && Settings.Default.FirstTimeClickForwarding) {
                    TaskDialog dlg = new TaskDialog(Strings.InfoClickForwarding, Strings.InfoClickForwardingTitle, Strings.InfoClickForwardingContent) {
                        CommonButtons = CommonButton.Yes | CommonButton.No
                    };
                    if (dlg.Show(this).CommonButton == CommonButtonResult.No)
                        return;

                    Settings.Default.FirstTimeClickForwarding = false;
                }

                _thumbnailPanel.ReportThumbnailClicks = value;
            }
        }

        public bool ClickThroughEnabled {
            get {
                return _clickThrough;
            }
            set {
                TransparencyKey = (value) ? Color.Black : _defaultNonClickTransparencyKey;
                if (value) {
                    TopMost = false;
                    Activate();
                    TopMost = true;
                }

                _clickThrough = value;
            }
        }

        private void RefreshClickThroughComeBack() {
            if (Opacity == 1.0) {
                Opacity = ClickThroughHoverOpacity;
            }

            if (_clickThroughComeBackTimer == null) {
                _clickThroughComeBackTimer = new Timer();
                _clickThroughComeBackTimer.Tick += ClickThroughComeBackTimer_Tick;
                _clickThroughComeBackTimer.Interval = ClickThroughComeBackTimerInterval;
            }
            _clickThroughComeBackTicks = DateTime.UtcNow.Ticks;
            _clickThroughComeBackTimer.Start();
        }

        private void ClickThroughComeBackTimer_Tick(object sender, EventArgs e) {
            var diff = DateTime.UtcNow.Subtract(new DateTime(_clickThroughComeBackTicks));
            if (diff.TotalSeconds > 2) {
                var mousePointer = WindowMethods.GetCursorPos();

                if (!this.ContainsMousePointer(mousePointer)) {
                    if (Opacity == ClickThroughHoverOpacity) {
                        Opacity = 1.0;
                    }
                    _clickThroughComeBackTimer.Stop();
                }
            }
        }

        public bool IsChromeVisible {
            get {
                return (FormBorderStyle == _defaultBorderStyle);
            }
            set {
                if (!value && !_thumbnailPanel.IsShowingThumbnail)
                    return;

                if (!value) {
                    Location = new Point {
                        X = Location.X + SystemInformation.FrameBorderSize.Width,
                        Y = Location.Y + SystemInformation.FrameBorderSize.Height
                    };
                    FormBorderStyle = FormBorderStyle.None;
                }
                else if (value) {
                    Location = new Point {
                        X = Location.X - SystemInformation.FrameBorderSize.Width,
                        Y = Location.Y - SystemInformation.FrameBorderSize.Height
                    };
                    FormBorderStyle = _defaultBorderStyle;
                }

                Invalidate();
            }
        }

        public bool PositionLocked {
            get {
                return _positionLocked;
            }
            set {
                _positionLocked = value;
                if (value)
                    _lockedLocation = Location;
            }
        }

        private void RefreshScreenLock() {
            if (PositionLocked && Location != _lockedLocation) {
                Location = _lockedLocation;
            }
        }

        public ThumbnailPanel ThumbnailPanel {
            get {
                return _thumbnailPanel;
            }
        }

        public WindowHandle CurrentThumbnailWindowHandle { get; private set; }

        class MonitorFullscreenFormManager {

            readonly MonitorForm _form;
            Point _preFullscreenLocation;
            Size _preFullscreenSize;
            FormBorderStyle _preFullscreenBorderStyle;

            public MonitorFullscreenFormManager(MonitorForm form) {
                _form = form;
            }

            public bool IsFullscreen { get; private set; }

            public void SwitchFullscreen() {
                SwitchFullscreen(Settings.Default.GetFullscreenMode());
            }

            public void SwitchFullscreen(FullscreenMode mode) {
                if (IsFullscreen) {
                    MoveToFullscreenMode(mode);
                    return;
                }

                if (!_form.ThumbnailPanel.IsShowingThumbnail)
                    return;

                _preFullscreenLocation = _form.Location;
                _preFullscreenSize = _form.ClientSize;
                _preFullscreenBorderStyle = _form.FormBorderStyle;

                _form.FormBorderStyle = FormBorderStyle.None;
                MoveToFullscreenMode(mode);

                CompleteSwitch(true);
            }

            private void MoveToFullscreenMode(FullscreenMode mode) {
                var currentScreen = Screen.FromControl(_form);
                Size size;
                Point location;

                switch (mode) {
                    case FullscreenMode.Standard:
                    default:
                        size = currentScreen.WorkingArea.Size;
                        location = currentScreen.WorkingArea.Location;
                        break;

                    case FullscreenMode.Fullscreen:
                        size = currentScreen.Bounds.Size;
                        location = currentScreen.Bounds.Location;
                        break;

                    case FullscreenMode.AllScreens:
                        size = SystemInformation.VirtualScreen.Size;
                        location = SystemInformation.VirtualScreen.Location;
                        break;
                }

                _form.Size = size;
                _form.Location = location;
            }

            public void SwitchBack() {
                if (!IsFullscreen)
                    return;

                _form.FormBorderStyle = _preFullscreenBorderStyle;
                _form.Location = _preFullscreenLocation;
                _form.ClientSize = _preFullscreenSize;
                _form.RefreshAspectRatio();

                CompleteSwitch(false);
            }

            private void CompleteSwitch(bool enabled) {
                _form.GlassMargins = (!enabled) ? new Padding(-1) : Padding.Empty;
                _form.TopMost = !enabled;
                _form.SetVisualFrameVisible(!enabled);

                IsFullscreen = enabled;
            }

            public void Toggle() {
                if (IsFullscreen)
                    SwitchBack();
                else
                    SwitchFullscreen(Settings.Default.GetFullscreenMode());
            }

        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

    }

    static class EveUiPalette {
        public static readonly Color Background = Color.FromArgb(12, 17, 20);
        public static readonly Color Panel = Color.FromArgb(23, 31, 35);
        public static readonly Color TitleBar = Color.FromArgb(17, 25, 29);
        public static readonly Color Button = Color.FromArgb(29, 40, 45);
        public static readonly Color ButtonHover = Color.FromArgb(42, 60, 66);
        public static readonly Color ButtonPressed = Color.FromArgb(11, 73, 82);
        public static readonly Color Border = Color.FromArgb(72, 94, 98);
        public static readonly Color BorderDark = Color.FromArgb(7, 11, 13);
        public static readonly Color Accent = Color.FromArgb(66, 214, 220);
        public static readonly Color Text = Color.FromArgb(207, 222, 223);
        public static readonly Color TextBright = Color.FromArgb(238, 247, 245);
        public static readonly Color TextMuted = Color.FromArgb(126, 151, 153);

        static readonly Color[] MonitorAccents = {
            Color.FromArgb(66, 214, 220),
            Color.FromArgb(247, 166, 64),
            Color.FromArgb(139, 202, 105),
            Color.FromArgb(199, 128, 222)
        };

        public static Color GetMonitorAccent(int index) {
            return MonitorAccents[Math.Abs(index) % MonitorAccents.Length];
        }
    }

}
