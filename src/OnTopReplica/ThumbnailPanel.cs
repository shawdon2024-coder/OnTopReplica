using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using WindowsFormsAero.Dwm;
using System.Drawing;
using System.Windows.Forms.VisualStyles;
using OnTopReplica.Native;
using System.Runtime.InteropServices;

namespace OnTopReplica {

    class ThumbnailPanel : Panel {

        //DWM Thumbnail stuff
        Thumbnail _thumbnail = null;

        const uint PW_CLIENTONLY = 0x00000001;
        const uint PW_RENDERFULLCONTENT = 0x00000002;

        readonly Timer _bitmapCaptureTimer;
        Bitmap _bitmapCaptureFrame;
        IntPtr _bitmapCaptureWindow;
        bool _hasBitmapCaptureFrame;
        bool _initialCaptureRequiresReminimize;
        bool _dwmThumbnailVisible = true;
        bool _useBitmapCapture;
        bool _showPlaceholderLabel = true;

        //Labels
        WindowsFormsAero.ThemeLabel _labelGlass;

        public ThumbnailPanel() {
            InitFormComponents();

            _bitmapCaptureTimer = new Timer { Interval = 100 };
            _bitmapCaptureTimer.Tick += BitmapCaptureTimer_Tick;
        }

        private void InitFormComponents() {
            BackColor = Color.Black;
            DoubleBuffered = true;

            //Themed Label
            _labelGlass = new WindowsFormsAero.ThemeLabel {
                Dock = DockStyle.Fill,
                ForeColor = SystemColors.ControlText,
                Location = Point.Empty,
                Size = ClientSize,
                Name = "labelGlass",
                Text = Strings.RightClick,
                TextAlign = HorizontalAlignment.Center,
                TextAlignVertical = VerticalAlignment.Center
            };
            this.Controls.Add(_labelGlass);
        }

        #region Properties and settings

        ThumbnailRegion _currentRegion;

        /// <summary>
        /// Gets or sets the region that is currently shown on the thumbnail. When set, also enables region constrain.
        /// </summary>
        public ThumbnailRegion SelectedRegion {
            get {
                return _currentRegion;
            }
            set {
                _currentRegion = value;
                _regionEnabled = (value != null);
                UpdateThubmnail();
                Invalidate();
            }
        }

        bool _regionEnabled = false;

        /// <summary>
        /// Gets or sets whether the thumbnail is constrained to a region or not.
        /// </summary>
        public bool ConstrainToRegion {
            get {
                return _regionEnabled;
            }
            set {
                if (_regionEnabled != value) {
                    _regionEnabled = value;
                    UpdateThubmnail();
                }
            }
        }

        /// <summary>
        /// Enables mouse regions drawing, simulating one first click on the panel at the current cursor's position.
        /// </summary>
        public void EnableMouseRegionsDrawingWithMouseDown() {
            if (DrawMouseRegions)
                return;

            var localCursor = this.PointToClient(Cursor.Position);

            DrawMouseRegions = true;
            OnMouseDown(new MouseEventArgs(System.Windows.Forms.MouseButtons.Left, 1, localCursor.X, localCursor.Y, 0));
        }

        bool _drawMouseRegions = false;

        /// <summary>
        /// Gets or sets whether the control is is "region drawing" mode and reports them via events.
        /// </summary>
        public bool DrawMouseRegions {
            get {
                return _drawMouseRegions;
            }
            set {
                //Set mode and reset region
                _drawMouseRegions = value;
                _drawingRegion = false;

                //Cursor change
                Cursor = (value) ? Cursors.Cross : Cursors.Default;

                //Refresh gui
                UpdateThubmnail();
                _labelGlass.Visible = _showPlaceholderLabel && !value;
                this.Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether the placeholder overlay is displayed while no region is being drawn.
        /// </summary>
        public bool ShowPlaceholderLabel {
            get {
                return _showPlaceholderLabel;
            }
            set {
                _showPlaceholderLabel = value;
                _labelGlass.Visible = _showPlaceholderLabel && !_drawMouseRegions;
            }
        }

        /// <summary>
        /// Gets the target opacity of the thumbnail, depending on the control's state.
        /// </summary>
        protected byte ThumbnailOpacity {
            get {
                return (_drawMouseRegions) ? (byte)130 : (byte)255;
            }
        }

        /// <summary>
        /// Gets or sets whether the control should report clicks made on the cloned thumbnail.
        /// </summary>
        public bool ReportThumbnailClicks {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the panel should receive mouse clicks without forwarding them.
        /// </summary>
        public bool ReceiveMouseClicks {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether this panel renders a window-provided bitmap instead of its DWM thumbnail.
        /// The DWM thumbnail stays registered for source geometry and as a capture failure fallback.
        /// </summary>
        public bool UseBitmapCapture {
            get {
                return _useBitmapCapture;
            }
            set {
                if (_useBitmapCapture == value)
                    return;

                _useBitmapCapture = value;

                if (_useBitmapCapture)
                    StartBitmapCapture();
                else
                    StopBitmapCapture();

                UpdateThubmnail();
                Invalidate();
            }
        }

        /// <summary>
        /// Gets the thumbnail's size (in effectively thumbnailed pixels).
        /// </summary>
        /// <remarks>
        /// This size varies if the thumbnail has been cropped to a region.
        /// </remarks>
        public Size ThumbnailPixelSize {
            get {
                if (_thumbnail != null && !_thumbnail.IsInvalid) {
                    if (_regionEnabled) {
                        return _currentRegion.ComputeRegionSize(_thumbnail.GetSourceSize());
                    }
                    else {
                        //Thumbnail is not cropped, return full thumbnail source size
                        return _thumbnail.GetSourceSize();
                    }
                }
                else {
#if DEBUG
                    throw new InvalidOperationException(Strings.ErrorNoThumbnail);
#else
                    return Size.Empty;
#endif
                }
            }
        }

        /// <summary>
        /// Gets the thumbnailed window's original size.
        /// </summary>
        /// <remarks>
        /// This size is not influenced by the region cropping applied to the thumbnail.
        /// </remarks>
        public Size ThumbnailOriginalSize {
            get {
                if (_thumbnail != null && !_thumbnail.IsInvalid) {
                    return _thumbnail.GetSourceSize();
                }
                else {
#if DEBUG
                    throw new InvalidOperationException(Strings.ErrorNoThumbnail);
#else
                    return Size.Empty;
#endif
                }
            }
        }

        #endregion

        #region GUI event handling

        protected override void OnResize(EventArgs eventargs) {
            base.OnResize(eventargs);
            UpdateThubmnail();
        }

        protected override void WndProc(ref Message m) {
            base.WndProc(ref m);

            //Check whether this is a hit-test on "client" surface
            if (m.Msg == WM.NCHITTEST && m.Result.ToInt32() == HT.CLIENT) {
                //Check whether clicks must be reported
                if(!DrawMouseRegions && !ReportThumbnailClicks && !ReceiveMouseClicks){
                    m.Result = new IntPtr(HT.TRANSPARENT);
                }
            }
        }

        #endregion

        #region Thumbnail interface

        /// <summary>
        /// Creates a new thumbnail of a certain window.
        /// </summary>
        /// <param name="handle">Handle of the window to clone.</param>
        /// <param name="region">Optional region.</param>
        public void SetThumbnailHandle(WindowHandle handle, ThumbnailRegion region) {
            Log.WriteDetails("Setting new thumbnail",
                "HWND {0}, region {1}", handle, region
            );

            if (_thumbnail != null && !_thumbnail.IsInvalid) {
                _thumbnail.Close();
                _thumbnail = null;
            }

            //Attempt to get top level Form from Control
            Form owner = this.TopLevelControl as Form;
            if (owner == null)
                throw new Exception("Internal error: ThumbnailPanel.TopLevelControl is not a Form.");

            _labelGlass.Visible = false;

            //Register new thumbnail, update regioning directly and refresh thumbnail
            _thumbnail = DwmManager.Register(owner, handle.Handle);
            _dwmThumbnailVisible = true;
            _currentRegion = region;
            _regionEnabled = (region != null);
            UpdateThubmnail();

            _bitmapCaptureWindow = handle.Handle;
            StartBitmapCapture();
        }

        /// <summary>
        /// Disposes current thumbnail and enters stand-by mode.
        /// </summary>
        public void UnsetThumbnail() {
            Log.Write("Unsetting thumbnail");

            StopBitmapCapture();
            _bitmapCaptureWindow = IntPtr.Zero;

            if (_thumbnail != null && !_thumbnail.IsInvalid) {
                _thumbnail.Close();
            }

            _thumbnail = null;
            _dwmThumbnailVisible = true;
            _labelGlass.Visible = true;
        }

        /// <summary>
        /// Gets whether the control is currently displaying a thumbnail.
        /// </summary>
        public bool IsShowingThumbnail {
            get {
                return (_thumbnail != null && !_thumbnail.IsInvalid);
            }
        }

        int _padWidth = 0;
        int _padHeight = 0;
        Size _thumbnailSize;

        /// <summary>
        /// Updates the thumbnail options and the right-click label.
        /// </summary>
        private void UpdateThubmnail() {
            if (_thumbnail != null && !_thumbnail.IsInvalid){
                try {
                    //Get thumbnail size and attempt to fit to control, with padding
                    Size sourceSize = ThumbnailPixelSize;
                    _thumbnailSize = sourceSize.Fit(Size);
                    _padWidth = (Size.Width - _thumbnailSize.Width) / 2;
                    _padHeight = (Size.Height - _thumbnailSize.Height) / 2;

                    System.Diagnostics.Debug.WriteLine("Fitting {0} inside {1} as {2}. Padding {3},{4}.", sourceSize, Size, _thumbnailSize, _padWidth, _padHeight);

                    var target = new Rectangle(_padWidth, _padHeight, _thumbnailSize.Width, _thumbnailSize.Height);
                    Rectangle source = (_regionEnabled) ? _currentRegion.ComputeRegionRectangle(_thumbnail.GetSourceSize()) : new Rectangle(Point.Empty, _thumbnail.GetSourceSize());

                    bool showDwmThumbnail = !_useBitmapCapture || !HasDrawableBitmapCaptureFrame();
                    if (showDwmThumbnail || showDwmThumbnail != _dwmThumbnailVisible) {
                        _thumbnail.Update(GetDwmDestination(target), source, ThumbnailOpacity, showDwmThumbnail, true);
                        _dwmThumbnailVisible = showDwmThumbnail;
                    }
                }
                catch {
                    //Any error updating the thumbnail forces to unset (handle may not be valid anymore)
                    UnsetThumbnail();
                    return;
                }
            }
        }

        private Rectangle GetDwmDestination(Rectangle localTarget) {
            var owner = TopLevelControl as Form;
            if (owner == null)
                return localTarget;

            Point ownerLocation = owner.PointToClient(PointToScreen(localTarget.Location));
            return new Rectangle(ownerLocation, localTarget.Size);
        }

        private void StartBitmapCapture() {
            if (!_useBitmapCapture || _bitmapCaptureWindow == IntPtr.Zero)
                return;

            if (WindowManagerMethods.IsIconic(_bitmapCaptureWindow)) {
                _initialCaptureRequiresReminimize = true;
                WindowManagerMethods.ShowWindow(_bitmapCaptureWindow, WindowManagerMethods.ShowWindowCommand.ShowNoActivate);
                _bitmapCaptureTimer.Start();
                return;
            }

            CaptureBitmapFrame();
            _bitmapCaptureTimer.Start();
        }

        private void StopBitmapCapture() {
            _bitmapCaptureTimer.Stop();
            _hasBitmapCaptureFrame = false;
            _initialCaptureRequiresReminimize = false;

            if (_bitmapCaptureFrame != null) {
                _bitmapCaptureFrame.Dispose();
                _bitmapCaptureFrame = null;
            }
        }

        private void BitmapCaptureTimer_Tick(object sender, EventArgs e) {
            CaptureBitmapFrame();
        }

        private void CaptureBitmapFrame() {
            if (!_useBitmapCapture || _bitmapCaptureWindow == IntPtr.Zero)
                return;

            if (WindowManagerMethods.IsIconic(_bitmapCaptureWindow)) {
                return;
            }

            NRectangle clientRect;
            if (!WindowMethods.GetClientRect(_bitmapCaptureWindow, out clientRect) || clientRect.Width < 1 || clientRect.Height < 1) {
                RestoreDwmThumbnail();
                return;
            }

            Bitmap frame = new Bitmap(clientRect.Width, clientRect.Height);
            bool captured = false;

            using (Graphics graphics = Graphics.FromImage(frame)) {
                IntPtr deviceContext = graphics.GetHdc();
                try {
                    captured = PrintWindow(_bitmapCaptureWindow, deviceContext, PW_CLIENTONLY | PW_RENDERFULLCONTENT);
                }
                finally {
                    graphics.ReleaseHdc(deviceContext);
                }
            }

            if (_initialCaptureRequiresReminimize) {
                _initialCaptureRequiresReminimize = false;
                WindowManagerMethods.ShowWindow(_bitmapCaptureWindow, WindowManagerMethods.ShowWindowCommand.ShowMinNoActive);
            }

            if (!captured) {
                frame.Dispose();
                return;
            }

            bool becameAvailable = !_hasBitmapCaptureFrame;
            Bitmap previous = _bitmapCaptureFrame;
            _bitmapCaptureFrame = frame;
            _hasBitmapCaptureFrame = true;

            if (previous != null)
                previous.Dispose();

            if (becameAvailable || _dwmThumbnailVisible)
                UpdateThubmnail();

            Invalidate();
        }

        private void RestoreDwmThumbnail() {
            if (!_hasBitmapCaptureFrame)
                return;

            _hasBitmapCaptureFrame = false;

            if (_bitmapCaptureFrame != null) {
                _bitmapCaptureFrame.Dispose();
                _bitmapCaptureFrame = null;
            }

            UpdateThubmnail();
            Invalidate();
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint flags);

        #endregion

        #region Region drawing

        const int MinimumRegionSize = 1;

        //Set if currently drawing a window (first click/drag was initiated)
        bool _drawingRegion = false;
        //Set if drawing was suspended because the mouse left the control
        bool _drawingSuspended = false;
        Point _regionStartPoint;
        Point _regionLastPoint;

        public delegate void RegionDrawnHandler(object sender, ThumbnailRegion region);

        public event RegionDrawnHandler RegionDrawn;

        protected virtual void OnRegionDrawn(Rectangle region) {
            //Fix region if necessary (bug report by Gunter, via comment)
            if (region.Width < MinimumRegionSize)
                region.Width = MinimumRegionSize;
            if (region.Height < MinimumRegionSize)
                region.Height = MinimumRegionSize;

            var evt = RegionDrawn;
            if (evt != null)
                evt(this, new ThumbnailRegion(region));
        }

        /// <summary>
        /// Raises a RegionDrawn event, given a starting and an ending point of the drawn region.
        /// </summary>
        protected void RaiseRegionDrawn(Point start, Point end) {
            if (_thumbnailSize.Width < 1 || _thumbnailSize.Height < 1) //causes DivBy0
                return;

            //Compute bounds and clip to boundaries
            int left = Math.Min(start.X, end.X);
            int right = Math.Max(start.X, end.X);
            int top = Math.Min(start.Y, end.Y);
            int bottom = Math.Max(start.Y, end.Y);

            //Clip to boundaries
            left = Math.Max(0, left);
            right = Math.Min(_thumbnailSize.Width, right);
            top = Math.Max(0, top);
            bottom = Math.Min(_thumbnailSize.Height, bottom);

            //Compute region rectangle in thumbnail coordinates
            var startPoint = ClientToThumbnail(new Point(left, top));
            var endPoint = ClientToThumbnail(new Point(right, bottom));
            var final = new Rectangle(
                startPoint.X,
                startPoint.Y,
                endPoint.X - startPoint.X,
                endPoint.Y - startPoint.Y
            );

            //System.Diagnostics.Trace.WriteLine(string.Format("Drawn from {0} to {1}, as region {2}.", start, end, final));

            //Signal
            OnRegionDrawn(final);
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            if (DrawMouseRegions && e.Button == MouseButtons.Left) {
                //Start new region drawing
                _drawingRegion = true;
                _drawingSuspended = false;
                _regionStartPoint = _regionLastPoint = e.Location;

                this.Invalidate();
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            if (DrawMouseRegions && e.Button == MouseButtons.Left) {
                //Region completed
                _drawingRegion = false;
                _drawingSuspended = false;
                RaiseRegionDrawn(_regionStartPoint, _regionLastPoint);

                this.Invalidate();
            }

            base.OnMouseUp(e);
        }

        protected override void OnMouseLeave(EventArgs e) {
            _drawingSuspended = true;

            this.Invalidate();

            base.OnMouseLeave(e);
        }

        protected override void OnMouseEnter(EventArgs e) {
            _drawingSuspended = false;

            this.Invalidate();

            base.OnMouseEnter(e);
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            if (_drawingRegion && e.Button == MouseButtons.Left) {
                //Continue drawing
                _regionLastPoint = e.Location;

                this.Invalidate();
            }
            else if(DrawMouseRegions && !_drawingRegion){
                //Keep track of region start point
                _regionLastPoint = e.Location;

                this.Invalidate();
            }

            base.OnMouseMove(e);
        }

        readonly static Pen RedPen = new Pen(Color.FromArgb(255, Color.Red), 1.5f); //TODO: check width

        protected override void OnPaint(PaintEventArgs e) {
            DrawBitmapCapture(e.Graphics);

            if (_drawingRegion) {
                //Is currently drawing, show rectangle
                int left = Math.Min(_regionStartPoint.X, _regionLastPoint.X);
                int right = Math.Max(_regionStartPoint.X, _regionLastPoint.X);
                int top = Math.Min(_regionStartPoint.Y, _regionLastPoint.Y);
                int bottom = Math.Max(_regionStartPoint.Y, _regionLastPoint.Y);

                e.Graphics.DrawRectangle(RedPen, left, top, right - left, bottom - top);
            }
            else if (DrawMouseRegions && ! _drawingSuspended) {
                //Show cursor coordinates
                e.Graphics.DrawLine(RedPen, new Point(0, _regionLastPoint.Y), new Point(ClientSize.Width, _regionLastPoint.Y));
                e.Graphics.DrawLine(RedPen, new Point(_regionLastPoint.X, 0), new Point(_regionLastPoint.X, ClientSize.Height));
            }

            base.OnPaint(e);
        }

        private void DrawBitmapCapture(Graphics graphics) {
            if (_thumbnailSize.Width < 1 || _thumbnailSize.Height < 1)
                return;

            Rectangle bitmapSource;
            if (!TryGetBitmapCaptureSource(out bitmapSource))
                return;

            Rectangle target = new Rectangle(_padWidth, _padHeight, _thumbnailSize.Width, _thumbnailSize.Height);
            graphics.DrawImage(_bitmapCaptureFrame, target, bitmapSource.X, bitmapSource.Y, bitmapSource.Width, bitmapSource.Height, GraphicsUnit.Pixel);
        }

        private bool HasDrawableBitmapCaptureFrame() {
            Rectangle bitmapSource;
            return TryGetBitmapCaptureSource(out bitmapSource);
        }

        private bool TryGetBitmapCaptureSource(out Rectangle bitmapSource) {
            bitmapSource = Rectangle.Empty;

            if (!_useBitmapCapture || !_hasBitmapCaptureFrame || _bitmapCaptureFrame == null)
                return false;

            Size sourceSize = ThumbnailOriginalSize;
            if (sourceSize.Width < 1 || sourceSize.Height < 1)
                return false;

            Rectangle source = (_regionEnabled)
                ? _currentRegion.ComputeRegionRectangle(sourceSize)
                : new Rectangle(Point.Empty, sourceSize);

            bitmapSource = new Rectangle(
                source.X * _bitmapCaptureFrame.Width / sourceSize.Width,
                source.Y * _bitmapCaptureFrame.Height / sourceSize.Height,
                Math.Max(1, source.Width * _bitmapCaptureFrame.Width / sourceSize.Width),
                Math.Max(1, source.Height * _bitmapCaptureFrame.Height / sourceSize.Height)
            );
            bitmapSource.Intersect(new Rectangle(Point.Empty, _bitmapCaptureFrame.Size));

            return bitmapSource.Width > 0 && bitmapSource.Height > 0;
        }

        #endregion

        #region Thumbnail clone click

        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);

            if (_thumbnail == null)
                return;

            //Raise clicking event to allow click forwarding
            if (ReportThumbnailClicks && e.Button != MouseButtons.Right) {
                OnCloneClick(ClientToThumbnail(e.Location), e.Button, false);
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e) {
            base.OnMouseDoubleClick(e);

            if (_thumbnail == null)
                return;

            //Raise double clicking event to allow click forwarding
            if (ReportThumbnailClicks) {
                OnCloneClick(ClientToThumbnail(e.Location), e.Button, true);
            }
        }

        /// <summary>
        /// Is raised when the thumbnail clone is clicked.
        /// </summary>
        public event EventHandler<CloneClickEventArgs> CloneClick;

        protected virtual void OnCloneClick(Point location, MouseButtons buttons, bool doubleClick){
            var evt = CloneClick;
            if(evt != null)
                evt(this, new CloneClickEventArgs(location, buttons, doubleClick));
        }

        #endregion

        /// <summary>
        /// Convert a point in client coordinates to a point expressed in terms of a cloned thumbnail window.
        /// </summary>
        /// <param name="position">Point in client coordinates.</param>
        protected Point ClientToThumbnail(Point position) {
            //Compensate padding
            position.X -= _padWidth;
            position.Y -= _padHeight;

            //Determine position in fractional terms (on the size of the thumbnail control)
            PointF proportionalPosition = new PointF(
                (float)position.X / _thumbnailSize.Width,
                (float)position.Y / _thumbnailSize.Height
            );

            //Get real pixel region info
            Size source = ThumbnailPixelSize;
            Point offset = (_regionEnabled) ? SelectedRegion.Offset : Point.Empty;

            return new Point(
                (int)((proportionalPosition.X * source.Width) + offset.X),
                (int)((proportionalPosition.Y * source.Height) + offset.Y)
            );
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                StopBitmapCapture();
                _bitmapCaptureTimer.Dispose();
            }

            base.Dispose(disposing);
        }

    }

}
