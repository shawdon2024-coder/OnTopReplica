using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OnTopReplica {

    class EveFramePanel : Panel {

        public EveFramePanel() {
            BackColor = EveUiPalette.Background;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            if (ClientSize.Width <= 2 || ClientSize.Height <= 2)
                return;

            Rectangle frame = new Rectangle(1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
            using (var framePen = new Pen(EveUiPalette.Border, 1.0f)) {
                e.Graphics.DrawRectangle(framePen, frame);
            }
        }

    }

    class EveTitleBar : Panel {

        string _subtitle;

        [DefaultValue("")]
        public string Subtitle {
            get { return _subtitle; }
            set {
                _subtitle = value ?? string.Empty;
                Invalidate();
            }
        }

        public EveTitleBar() {
            BackColor = EveUiPalette.TitleBar;
            ForeColor = EveUiPalette.TextBright;
            DoubleBuffered = true;
            ResizeRedraw = true;
            Cursor = Cursors.SizeAll;
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            Rectangle rect = ClientRectangle;
            using (var background = new SolidBrush(EveUiPalette.TitleBar)) {
                e.Graphics.FillRectangle(background, rect);
            }

            var titleBounds = new Rectangle(10, 0, Math.Max(0, rect.Width - 112), rect.Height);
            using (var titleFont = new Font(Font.FontFamily, 9.35f, FontStyle.Bold)) {
                TextRenderer.DrawText(e.Graphics, Text, titleFont,
                    titleBounds, EveUiPalette.TextBright, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }
        }
    }

    enum EveGlyph {
        Monitor,
        Settings,
        About,
        Exit,
        Minimize,
        Close
    }

    abstract class EveInteractiveControl : Control {

        protected bool IsHovered { get; private set; }
        protected bool IsPressed { get; private set; }

        protected EveInteractiveControl() {
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            ResizeRedraw = true;
            TabStop = true;
        }

        protected override void OnMouseEnter(EventArgs e) {
            base.OnMouseEnter(e);
            IsHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e) {
            base.OnMouseLeave(e);
            IsHovered = false;
            IsPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) {
                IsPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseUp(e);
            IsPressed = false;
            Invalidate();
        }

        protected override bool IsInputKey(Keys keyData) {
            return keyData == Keys.Space || keyData == Keys.Enter || base.IsInputKey(keyData);
        }

        protected override void OnKeyUp(KeyEventArgs e) {
            base.OnKeyUp(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
        }
    }

    class EveComboBoxOverlay : EveInteractiveControl {

        ImageComboBox _comboBox;
        ContextMenuStrip _dropDown;

        public ImageComboBox ComboBox {
            get { return _comboBox; }
            set {
                if (_comboBox != null)
                    _comboBox.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;

                _comboBox = value;

                if (_comboBox != null)
                    _comboBox.SelectedIndexChanged += ComboBox_SelectedIndexChanged;

                Invalidate();
            }
        }

        void ComboBox_SelectedIndexChanged(object sender, EventArgs e) {
            Invalidate();
        }

        protected override void OnClick(EventArgs e) {
            base.OnClick(e);

            if (ComboBox == null || !ComboBox.Enabled)
                return;

            ShowDropDown();
        }

        void ShowDropDown() {
            if (_dropDown == null) {
                _dropDown = new ContextMenuStrip {
                    ShowCheckMargin = false,
                    ShowImageMargin = true
                };
                Asztal.Szótár.NativeToolStripRenderer.SetToolStripRenderer(_dropDown);

                for (int index = 0; index < ComboBox.Items.Count; index++) {
                    var item = ComboBox.Items[index] as ImageComboBoxItem;
                    if (item == null)
                        continue;

                    int selectedIndex = index;
                    var menuItem = new ToolStripMenuItem(item.Text);
                    if (item.ImageListIndex != -1 && ComboBox.IconList != null) {
                        menuItem.Image = ComboBox.IconList.Images[item.ImageListIndex];
                        menuItem.ImageScaling = ToolStripItemImageScaling.None;
                    }
                    menuItem.Click += (sender, e) => ComboBox.SelectedIndex = selectedIndex;
                    _dropDown.Items.Add(menuItem);
                }
            }

            _dropDown.MinimumSize = new Size(Width, 0);
            _dropDown.Show(this, new Point(0, Height));
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            Rectangle rect = ClientRectangle;
            Color surface = IsPressed
                ? EveUiPalette.ButtonPressed
                : (IsHovered ? EveUiPalette.ButtonHover : EveUiPalette.Panel);
            Color arrowColor = IsHovered ? EveUiPalette.TextBright : EveUiPalette.TextMuted;

            using (var fill = new SolidBrush(surface))
            using (var border = new Pen(EveUiPalette.Border))
            using (var arrow = new SolidBrush(arrowColor)) {
                e.Graphics.FillRectangle(fill, rect);
                e.Graphics.DrawRectangle(border, 0, 0, Math.Max(0, rect.Width - 1), Math.Max(0, rect.Height - 1));

                int buttonWidth = Math.Min(24, Math.Max(18, rect.Height));
                var buttonBounds = new Rectangle(rect.Width - buttonWidth, 1, buttonWidth - 1, Math.Max(0, rect.Height - 2));
                using (var buttonSurface = new SolidBrush(EveUiPalette.TitleBar)) {
                    e.Graphics.FillRectangle(buttonSurface, buttonBounds);
                    e.Graphics.DrawLine(border, buttonBounds.Left, buttonBounds.Top, buttonBounds.Left, buttonBounds.Bottom);
                }

                int textLeft = 6;
                var item = ComboBox == null ? null : ComboBox.SelectedItem as ImageComboBoxItem;
                if (item != null && item.ImageListIndex != -1 && ComboBox.IconList != null) {
                    int iconTop = Math.Max(1, (rect.Height - ComboBox.IconList.ImageSize.Height) / 2);
                    e.Graphics.DrawImage(ComboBox.IconList.Images[item.ImageListIndex], 5, iconTop);
                    textLeft += ComboBox.IconList.ImageSize.Width + 5;
                }

                if (item != null) {
                    var textBounds = new Rectangle(textLeft, 0, Math.Max(0, buttonBounds.Left - textLeft - 3), rect.Height);
                    TextRenderer.DrawText(e.Graphics, item.Text, Font, textBounds,
                        EveUiPalette.TextBright, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }

                int centerX = buttonBounds.Left + buttonBounds.Width / 2;
                int centerY = rect.Height / 2;
                e.Graphics.FillPolygon(arrow, new[] {
                    new Point(centerX - 4, centerY - 2),
                    new Point(centerX + 4, centerY - 2),
                    new Point(centerX, centerY + 3)
                });
            }
        }
    }

    class EveGroupBox : GroupBox {

        public EveGroupBox() {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.TextBright;
        }

        protected override void OnPaint(PaintEventArgs e) {
            Rectangle rect = ClientRectangle;
            e.Graphics.Clear(BackColor);

            string title = Text ?? string.Empty;
            Size titleSize = TextRenderer.MeasureText(title, Font, Size.Empty, TextFormatFlags.NoPadding);
            int titleX = 9;
            int lineY = Math.Max(5, titleSize.Height / 2);
            int titleRight = Math.Min(rect.Width - 1, titleX + titleSize.Width + 6);

            using (var border = new Pen(EveUiPalette.Accent)) {
                e.Graphics.DrawLine(border, 0, lineY, Math.Max(0, titleX - 4), lineY);
                e.Graphics.DrawLine(border, titleRight, lineY, Math.Max(titleRight, rect.Width - 1), lineY);
                e.Graphics.DrawLine(border, 0, lineY, 0, Math.Max(lineY, rect.Height - 1));
                e.Graphics.DrawLine(border, Math.Max(0, rect.Width - 1), lineY, Math.Max(0, rect.Width - 1), Math.Max(lineY, rect.Height - 1));
                e.Graphics.DrawLine(border, 0, Math.Max(0, rect.Height - 1), Math.Max(0, rect.Width - 1), Math.Max(0, rect.Height - 1));
            }

            TextRenderer.DrawText(e.Graphics, title, Font, new Point(titleX, 0),
                EveUiPalette.TextBright, TextFormatFlags.NoPadding);
        }
    }

    class EveLabeledDivider : WindowsFormsAero.LabeledDivider {

        public EveLabeledDivider() {
            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.TextBright;
            DividerColor = EveUiPalette.Border;
        }

        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.Clear(BackColor);

            SizeF textSize;
            using (var textBrush = new SolidBrush(ForeColor)) {
                e.Graphics.DrawString(Text, Font, textBrush, ClientRectangle.X, ClientRectangle.Y);
                textSize = e.Graphics.MeasureString(Text, Font);
            }

            int textWidth = (int)Math.Ceiling(textSize.Width);
            int textHeight = (int)Math.Ceiling(textSize.Height);
            Rectangle dividerBounds;
            if (DividerPosition == DividerPositions.Center) {
                dividerBounds = new Rectangle(
                    Math.Min(textWidth, Width),
                    Math.Min(Math.Max(0, textHeight / 2 + 1), Math.Max(0, Height - 1)),
                    Math.Max(0, Width - textWidth),
                    1);
            }
            else {
                dividerBounds = new Rectangle(
                    Math.Min(1, Width),
                    Math.Min(textHeight, Math.Max(0, Height - 1)),
                    Math.Max(0, Width - 1),
                    1);
            }

            if (dividerBounds.Width > 0 && Height > 0) {
                using (var dividerBrush = new SolidBrush(DividerColor)) {
                    e.Graphics.FillRectangle(dividerBrush, dividerBounds);
                }
            }
        }
    }

    class EveScrollHost : Panel {

        const int ScrollBarWidth = 10;
        Control _content;
        int _scrollOffset;
        bool _dragging;
        int _dragStartY;
        int _dragStartOffset;

        public EveScrollHost() {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = EveUiPalette.Background;
        }

        public void SetContent(Control content) {
            if (_content != null)
                Controls.Remove(_content);

            _content = content;
            _content.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _content.AutoSize = false;
            Controls.Add(_content);
            LayoutContent();
        }

        public void ScrollBy(int delta) {
            SetScrollOffset(_scrollOffset + delta);
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);
            LayoutContent();
        }

        protected override void OnMouseWheel(MouseEventArgs e) {
            base.OnMouseWheel(e);
            ScrollBy(-(e.Delta / 3));
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || _content == null || e.X < ClientSize.Width - ScrollBarWidth)
                return;

            _dragging = true;
            _dragStartY = e.Y;
            _dragStartOffset = _scrollOffset;
            Capture = true;
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            if (!_dragging)
                return;

            int maximum = GetScrollMaximum();
            int trackHeight = Math.Max(1, ClientSize.Height - GetThumbHeight());
            SetScrollOffset(_dragStartOffset + ((e.Y - _dragStartY) * maximum / trackHeight));
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseUp(e);
            _dragging = false;
            Capture = false;
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            if (_content == null || GetScrollMaximum() <= 0)
                return;

            int x = ClientSize.Width - ScrollBarWidth;
            using (var track = new SolidBrush(Color.FromArgb(13, 22, 26)))
            using (var thumb = new SolidBrush(EveUiPalette.Border))
            using (var thumbBorder = new Pen(EveUiPalette.Accent)) {
                e.Graphics.FillRectangle(track, x, 0, ScrollBarWidth, ClientSize.Height);
                var thumbRect = new Rectangle(x + 2, GetThumbTop(), ScrollBarWidth - 4, GetThumbHeight());
                e.Graphics.FillRectangle(thumb, thumbRect);
                e.Graphics.DrawRectangle(thumbBorder, thumbRect);
            }
        }

        void LayoutContent() {
            if (_content == null)
                return;

            _content.Width = Math.Max(0, ClientSize.Width - ScrollBarWidth - 2);
            SetScrollOffset(_scrollOffset);
        }

        int GetScrollMaximum() {
            if (_content == null)
                return 0;

            return Math.Max(0, _content.Height - ClientSize.Height);
        }

        int GetThumbHeight() {
            if (_content == null || _content.Height <= 0)
                return ClientSize.Height;

            return Math.Max(20, ClientSize.Height * ClientSize.Height / _content.Height);
        }

        int GetThumbTop() {
            int maximum = GetScrollMaximum();
            if (maximum <= 0)
                return 0;

            return _scrollOffset * (ClientSize.Height - GetThumbHeight()) / maximum;
        }

        void SetScrollOffset(int offset) {
            _scrollOffset = Math.Max(0, Math.Min(GetScrollMaximum(), offset));
            if (_content != null)
                _content.Location = new Point(0, -_scrollOffset);
            Invalidate();
        }
    }

    class EveNavigationButton : EveInteractiveControl {

        EveGlyph _glyph;
        bool _isActive;
        bool _isDestructive;
        int _glyphSize;

        public EveGlyph Glyph {
            get { return _glyph; }
            set {
                _glyph = value;
                Invalidate();
            }
        }

        public bool IsActive {
            get { return _isActive; }
            set {
                _isActive = value;
                Invalidate();
            }
        }

        public bool IsDestructive {
            get { return _isDestructive; }
            set {
                _isDestructive = value;
                Invalidate();
            }
        }

        [DefaultValue(0)]
        public int GlyphSize {
            get { return _glyphSize; }
            set {
                _glyphSize = Math.Max(0, value);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            Rectangle rect = ClientRectangle;
            Color glyphColor;
            if (Glyph == EveGlyph.Settings)
                glyphColor = EveUiPalette.TextBright;
            else if (Glyph == EveGlyph.Exit)
                glyphColor = IsHovered ? EveUiPalette.TextBright : Color.FromArgb(152, 177, 183);
            else
                glyphColor = IsDestructive && IsHovered
                    ? Color.FromArgb(236, 144, 96)
                    : (IsActive || IsHovered ? EveUiPalette.Accent : EveUiPalette.TextMuted);
            Color surface = IsPressed
                ? EveUiPalette.ButtonPressed
                : (IsHovered || IsActive ? Color.FromArgb(31, 50, 56) : EveUiPalette.TitleBar);

            using (var fill = new SolidBrush(surface))
            using (var marker = new Pen(glyphColor, IsActive ? 2.0f : 1.0f)) {
                e.Graphics.FillRectangle(fill, rect);
                if (IsActive)
                    e.Graphics.DrawLine(marker, 0, 4, 0, Math.Max(4, rect.Height - 5));
            }

            int maximumGlyphSize = Math.Max(8, Math.Min(rect.Width - 8, rect.Height - 8));
            int glyphSize = GlyphSize > 0
                ? Math.Min(GlyphSize, maximumGlyphSize)
                : Math.Min(18, Math.Max(12, rect.Height - 14));
            var glyphBounds = new Rectangle((rect.Width - glyphSize) / 2, (rect.Height - glyphSize) / 2, glyphSize, glyphSize);
            EveGlyphRenderer.Draw(e.Graphics, Glyph, glyphBounds, glyphColor);
        }
    }

    class EvePrimaryCommand : EveInteractiveControl {

        string _detail;
        EveGlyph _glyph;

        [DefaultValue("")]
        public string Detail {
            get { return _detail; }
            set {
                _detail = value ?? string.Empty;
                Invalidate();
            }
        }

        public EveGlyph Glyph {
            get { return _glyph; }
            set {
                _glyph = value;
                Invalidate();
            }
        }

        public EvePrimaryCommand() {
            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.TextBright;
            Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 9.5f, FontStyle.Regular);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            Rectangle rect = ClientRectangle;
            Color surface = IsPressed
                ? EveUiPalette.ButtonPressed
                : (IsHovered ? Color.FromArgb(28, 47, 53) : Color.FromArgb(18, 28, 32));
            Color accent = IsHovered || IsPressed ? EveUiPalette.TextBright : EveUiPalette.Accent;

            using (var fill = new SolidBrush(surface))
            using (var guide = new Pen(Color.FromArgb(130, EveUiPalette.Border)))
            using (var marker = new Pen(accent, 2.0f)) {
                e.Graphics.FillRectangle(fill, rect);
                e.Graphics.DrawLine(marker, 0, 9, 0, Math.Max(9, rect.Height - 10));
                e.Graphics.DrawLine(guide, 8, rect.Height - 1, rect.Width - 8, rect.Height - 1);
            }

            var glyphBounds = new Rectangle(14, Math.Max(8, (rect.Height - 22) / 2), 22, 22);
            EveGlyphRenderer.Draw(e.Graphics, Glyph, glyphBounds, accent);

            var titleBounds = new Rectangle(50, 13, Math.Max(0, rect.Width - 86), 18);
            var detailBounds = new Rectangle(50, 32, Math.Max(0, rect.Width - 86), 14);
            using (var titleFont = new Font(Font.FontFamily, 10.0f, FontStyle.Bold))
            using (var detailFont = new Font(Font.FontFamily, 7.5f, FontStyle.Regular)) {
                TextRenderer.DrawText(e.Graphics, Text, titleFont, titleBounds, ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, Detail, detailFont, detailBounds, EveUiPalette.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            }

            using (var chevron = new Pen(accent, 1.5f)) {
                int x = Math.Max(0, rect.Width - 20);
                int y = rect.Height / 2;
                e.Graphics.DrawLine(chevron, x, y - 4, x + 5, y);
                e.Graphics.DrawLine(chevron, x + 5, y, x, y + 4);
            }
        }
    }

    static class EveGlyphRenderer {

        public static void Draw(Graphics graphics, EveGlyph glyph, Rectangle bounds, Color color) {
            SmoothingMode previousSmoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var pen = new Pen(color, glyph == EveGlyph.Exit || glyph == EveGlyph.Settings ? 2.8f : 1.6f)) {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                switch (glyph) {
                    case EveGlyph.Monitor:
                        DrawMonitor(graphics, pen, bounds);
                        break;
                    case EveGlyph.Settings:
                        DrawSettings(graphics, pen, bounds);
                        break;
                    case EveGlyph.About:
                        DrawAbout(graphics, pen, bounds);
                        break;
                    case EveGlyph.Exit:
                        DrawExit(graphics, pen, bounds);
                        break;
                    case EveGlyph.Minimize:
                        DrawMinimize(graphics, pen, bounds);
                        break;
                    case EveGlyph.Close:
                        DrawClose(graphics, pen, bounds);
                        break;
                }
            }

            graphics.SmoothingMode = previousSmoothing;
        }

        private static void DrawMonitor(Graphics graphics, Pen pen, Rectangle bounds) {
            Rectangle main = Rectangle.Inflate(bounds, -2, -4);
            graphics.DrawRectangle(pen, main);
            graphics.DrawLine(pen, main.Left + 3, main.Bottom + 3, main.Right - 3, main.Bottom + 3);
            graphics.DrawLine(pen, bounds.Left + 4, bounds.Bottom - 1, bounds.Right - 4, bounds.Bottom - 1);
        }

        private static void DrawSettings(Graphics graphics, Pen pen, Rectangle bounds) {
            Point center = new Point(bounds.Left + (bounds.Width / 2), bounds.Top + (bounds.Height / 2));
            float radius = (Math.Min(bounds.Width, bounds.Height) / 2.0f) - 2.5f;
            var normalizedPoints = new PointF[] {
                new PointF(-0.22f, -1.00f), new PointF(0.22f, -1.00f),
                new PointF(0.25f, -0.65f), new PointF(0.52f, -0.52f),
                new PointF(0.76f, -0.76f), new PointF(1.00f, -0.52f),
                new PointF(0.70f, -0.20f), new PointF(0.70f, 0.20f),
                new PointF(1.00f, 0.52f), new PointF(0.76f, 0.76f),
                new PointF(0.52f, 0.52f), new PointF(0.25f, 0.65f),
                new PointF(0.22f, 1.00f), new PointF(-0.22f, 1.00f),
                new PointF(-0.25f, 0.65f), new PointF(-0.52f, 0.52f),
                new PointF(-0.76f, 0.76f), new PointF(-1.00f, 0.52f),
                new PointF(-0.70f, 0.20f), new PointF(-0.70f, -0.20f),
                new PointF(-1.00f, -0.52f), new PointF(-0.76f, -0.76f),
                new PointF(-0.52f, -0.52f), new PointF(-0.25f, -0.65f)
            };
            var gearPoints = new PointF[normalizedPoints.Length];
            for (int index = 0; index < normalizedPoints.Length; ++index) {
                gearPoints[index] = new PointF(
                    center.X + (normalizedPoints[index].X * radius),
                    center.Y + (normalizedPoints[index].Y * radius)
                );
            }
            graphics.DrawPolygon(pen, gearPoints);

            float ringDiameter = radius * 1.25f;
            graphics.DrawEllipse(pen, center.X - (ringDiameter / 2), center.Y - (ringDiameter / 2), ringDiameter, ringDiameter);
        }

        private static void DrawAbout(Graphics graphics, Pen pen, Rectangle bounds) {
            Rectangle ring = Rectangle.Inflate(bounds, -2, -2);
            int centerX = bounds.Left + (bounds.Width / 2);
            graphics.DrawEllipse(pen, ring);

            float dotDiameter = Math.Max(3.0f, pen.Width * 1.6f);
            float dotCenterY = bounds.Top + 5.5f;
            using (var dotBrush = new SolidBrush(pen.Color)) {
                graphics.FillEllipse(dotBrush,
                    centerX - (dotDiameter / 2.0f),
                    dotCenterY - (dotDiameter / 2.0f),
                    dotDiameter,
                    dotDiameter);
            }

            graphics.DrawLine(pen, centerX, bounds.Top + 10, centerX, bounds.Bottom - 5);
        }

        private static void DrawExit(Graphics graphics, Pen pen, Rectangle bounds) {
            int centerY = bounds.Top + (bounds.Height / 2);
            int doorLeft = bounds.Left + 4;
            int doorRight = bounds.Left + (bounds.Width / 2) - 1;
            int arrowStart = bounds.Left + 9;
            int arrowTip = bounds.Right - 3;
            graphics.DrawLine(pen, doorRight, bounds.Top + 4, doorLeft, bounds.Top + 4);
            graphics.DrawLine(pen, doorLeft, bounds.Top + 4, doorLeft, bounds.Bottom - 4);
            graphics.DrawLine(pen, doorLeft, bounds.Bottom - 4, doorRight, bounds.Bottom - 4);
            graphics.DrawLine(pen, arrowStart, centerY, arrowTip, centerY);
            graphics.DrawLine(pen, arrowTip, centerY, bounds.Right - 8, centerY - 5);
            graphics.DrawLine(pen, arrowTip, centerY, bounds.Right - 8, centerY + 5);
        }

        private static void DrawMinimize(Graphics graphics, Pen pen, Rectangle bounds) {
            int centerY = bounds.Top + (bounds.Height / 2);
            graphics.DrawLine(pen, bounds.Left + 4, centerY, bounds.Right - 4, centerY);
        }

        private static void DrawClose(Graphics graphics, Pen pen, Rectangle bounds) {
            graphics.DrawLine(pen, bounds.Left + 4, bounds.Top + 4, bounds.Right - 4, bounds.Bottom - 4);
            graphics.DrawLine(pen, bounds.Right - 4, bounds.Top + 4, bounds.Left + 4, bounds.Bottom - 4);
        }
    }
}
