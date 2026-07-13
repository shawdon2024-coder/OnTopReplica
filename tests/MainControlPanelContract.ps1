$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$mainForm = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MainForm.cs')
$program = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Program.cs')
$options = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\StartupOptions\Options.cs')
$windowKeeper = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MessagePumpProcessors\WindowKeeper.cs')
$groupSwitchManager = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MessagePumpProcessors\GroupSwitchManager.cs')
$designer = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MainForm.Designer.cs')
$controlsPath = Join-Path $repoRoot 'src\OnTopReplica\EveControlPanelControls.cs'
$hitTest = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Native\HT.cs')
$platformSupport = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\PlatformSupport.cs')
$windowsSeven = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Platforms\WindowsSeven.cs')
$fullscreenManager = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\FullscreenFormManager.cs')
$monitorForm = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MonitorForm.cs')
$thumbnailPanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\ThumbnailPanel.cs')
$windowManagerMethods = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Native\WindowManagerMethods.cs')
$storedMonitorLayout = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\StoredMonitorLayout.cs')
$storedMonitorLayoutArray = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\StoredMonitorLayoutArray.cs')
$regionPanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\RegionPanel.cs')
$regionPanelDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\RegionPanel.Designer.cs')
$monitorRegionForm = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MonitorRegionForm.cs')
$optionsPanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\OptionsPanel.cs')
$optionsDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\OptionsPanel.Designer.cs')
$imageComboBox = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\ImageComboBox.cs')

function Assert-SourceMatch {
    param(
        [string]$Source,
        [string]$Pattern,
        [string]$Message
    )

    if ($Source -notmatch $Pattern) {
        throw $Message
    }
}

function Assert-SourceDoesNotMatch {
    param(
        [string]$Source,
        [string]$Pattern,
        [string]$Message
    )

    if ($Source -match $Pattern) {
        throw $Message
    }
}

Assert-SourceMatch $designer 'FormBorderStyle\s*=\s*System\.Windows\.Forms\.FormBorderStyle\.None' 'MainForm must use a borderless window surface.'
Assert-SourceMatch $designer 'TopMost\s*=\s*false' 'MainForm must not be always on top.'
Assert-SourceMatch $mainForm 'GlassMargins\s*=\s*Padding\.Empty' 'MainForm must use an opaque client surface.'
Assert-SourceDoesNotMatch $mainForm 'WS_THICKFRAME' 'MainForm must not add a visible Windows resize frame.'
Assert-SourceDoesNotMatch $mainForm 'protected override CreateParams CreateParams' 'MainForm must not override window creation only to add a system frame.'
Assert-SourceDoesNotMatch $mainForm 'GetBorderlessResizeHitTest' 'MainForm must not run custom border resize hit testing.'
Assert-SourceDoesNotMatch $mainForm 'GetHitTestScreenPoint' 'MainForm must not translate WM_NCHITTEST coordinates for resizing.'
Assert-SourceDoesNotMatch $mainForm 'BorderlessResizeGrip' 'MainForm must not retain an inactive resize grip.'
Assert-SourceMatch $mainForm 'TitleBar_MouseDown' 'MainForm must handle title-bar drag.'
Assert-SourceMatch $mainForm 'new EveTitleBar' 'MainForm must compose the EVE title bar.'
Assert-SourceMatch $mainForm 'new EveNavigationButton' 'MainForm must compose the Neocom navigation rail.'
Assert-SourceMatch $mainForm 'new EvePrimaryCommand' 'MainForm must compose the primary monitor command.'
Assert-SourceMatch $mainForm 'UpdateMonitorCount' 'MainForm must refresh the monitor count.'
Assert-SourceMatch $mainForm 'RowStyle\(SizeType\.Absolute, 32F\)' 'MainForm must use the compact title-bar height.'
Assert-SourceMatch $mainForm 'new Size\(420, 265\)' 'MainForm must use the original compact controller size.'
Assert-SourceMatch $mainForm 'Text\s*=\s*string\.Format\("OnTopReplica v\{0\}"' 'The title must retain the OnTopReplica product name and version.'
Assert-SourceDoesNotMatch $mainForm 'OnTopReplica_recall' 'The branch name must not appear in the product UI.'
Assert-SourceMatch $mainForm 'GlyphSize\s*=\s*19' 'The title-bar glyphs must use the reduced size.'
Assert-SourceMatch $mainForm 'ShowEmbeddedSettings\(\)' 'Settings must render inside the main form.'
Assert-SourceMatch $mainForm 'AutoScroll\s*=\s*true' 'The embedded settings host must support scrolling.'
Assert-SourceMatch $mainForm 'SetWorkspaceLayout\(true\)' 'Settings must expand the embedded content area.'
Assert-SourceMatch $mainForm 'settingsVisible \? 0F : 64F' 'Settings must release the monitor command row height.'
Assert-SourceMatch $mainForm 'MinimumSize\s*=\s*Size\.Empty' 'Embedded settings must not expand the compact main window.'
Assert-SourceDoesNotMatch $mainForm 'protected override void OnMouseWheel' 'MainForm must not resize when the mouse wheel is used.'
Assert-SourceMatch $mainForm 'ControlPanelSize' 'MainForm must define a fixed controller size.'
Assert-SourceMatch $mainForm 'MaximumSize\s*=\s*ControlPanelSize' 'MainForm must not be resizable.'
Assert-SourceMatch $mainForm '_settingsButton\.GlyphSize\s*=\s*22' 'The settings glyph must retain the reference-sized artwork.'
Assert-SourceMatch $mainForm '_exitButton\.GlyphSize\s*=\s*22' 'The exit glyph must retain the reference-sized artwork.'
Assert-SourceMatch $mainForm 'WindowState\s*=\s*FormWindowState\.Minimized' 'MainForm must minimize to the taskbar.'
Assert-SourceMatch $mainForm 'monitorForm\.Show\(\);' 'Monitor windows must be independent from the main-form lifecycle.'
Assert-SourceDoesNotMatch $mainForm 'monitorForm\.Show\(this\);' 'Monitor windows must not be owned by the main form.'
Assert-SourceMatch $mainForm '_primaryMonitorCommand' 'MainForm must retain the primary command as the window-menu anchor.'
Assert-SourceMatch $mainForm '_primaryMonitorCommand\.MouseClick \+= AddMonitorButton_MouseClick' 'The primary monitor command must capture its click position before the dashboard changes.'
Assert-SourceMatch $mainForm 'menuWindows\.Show\(_primaryMonitorCommand, new Point\(_primaryMonitorCommand\.ClientSize\.Width, 0\)\)' 'Window selection must use the clicked command as its WinForms anchor.'
Assert-SourceDoesNotMatch $mainForm 'BeginInvoke\(new MethodInvoker\(ShowMonitorSelectionMenu\)\)' 'Window selection must not defer its anchor to a later layout cycle.'
Assert-SourceDoesNotMatch $mainForm '_monitorSelectionMenuPosition' 'Window selection must not retain a manual screen coordinate.'
Assert-SourceDoesNotMatch $mainForm 'menuWindows\.Show\(_primaryMonitorCommand, new Point\(_primaryMonitorCommand\.Width, 0\)\)' 'Window selection must not use an unlaid-out control coordinate.'
Assert-SourceDoesNotMatch $mainForm 'RectangleToScreen\(_primaryMonitorCommand\.ClientRectangle\)' 'Window selection must not depend on the dashboard layout coordinate chain.'
Assert-SourceMatch $mainForm 'RemoveRightClickMenuImages' 'MainForm right-click menus must remove image content.'
Assert-SourceMatch $mainForm '_addMonitorButton\.Click \+= MonitorDashboardButton_Click' 'The left monitor icon must only switch back to the monitor dashboard.'
Assert-SourceDoesNotMatch $mainForm '_primaryMonitorCommand\.Click \+= AddMonitorButton_Click' 'The primary command click event must not defer coordinate capture.'
Assert-SourceMatch $mainForm 'private void AddMonitorButton_MouseClick\(object sender, MouseEventArgs e\)' 'The primary monitor command must receive its original mouse event.'
Assert-SourceMatch $mainForm 'private void MonitorDashboardButton_Click\(object sender, EventArgs e\)\s*\{\s*ShowMonitorDashboard\(\);\s*\}' 'The left monitor icon handler must not open the window menu.'
Assert-SourceDoesNotMatch $mainForm 'TopMost\s*=\s*true' 'MainForm must not restore an always-on-top state.'

if (-not (Test-Path -LiteralPath $controlsPath)) {
    throw 'EveControlPanelControls.cs is missing.'
}

$controls = Get-Content -Raw $controlsPath
Assert-SourceMatch $controls 'class EveTitleBar' 'EveTitleBar must be implemented.'
Assert-SourceMatch $controls 'class EveNavigationButton' 'EveNavigationButton must be implemented.'
Assert-SourceMatch $controls 'class EvePrimaryCommand' 'EvePrimaryCommand must be implemented.'
Assert-SourceMatch $controls 'enum EveGlyph' 'EveGlyph must define monochrome navigation icons.'
Assert-SourceMatch $controls 'Minimize' 'EveGlyph must include a taskbar-minimize icon.'
Assert-SourceMatch $controls 'Close' 'EveGlyph must include a tray-hide close icon.'
Assert-SourceMatch $controls 'class EveFramePanel' 'EveFramePanel must be implemented.'
Assert-SourceDoesNotMatch $controls 'BorderlessHitTest' 'EveFramePanel must not own top-level resize hit testing.'
Assert-SourceDoesNotMatch $controls 'class EveActionButton' 'The boxed action-button skin must not remain in the Neocom controller.'
Assert-SourceDoesNotMatch $controls 'for \(int x = 12' 'The title bar must not draw decorative cyan dash lines.'
Assert-SourceDoesNotMatch $controls 'DrawLine\(accentPen' 'The frame must not draw decorative cyan accent lines.'
Assert-SourceDoesNotMatch $controls 'DrawLine\(accent, 0, 0' 'The title bar must not draw a cyan accent line.'
Assert-SourceMatch $mainForm 'minimizeButton\.Width\s*=\s*48' 'The taskbar-minimize button must use the enlarged hit target.'
Assert-SourceMatch $mainForm 'closeToTrayButton\.Width\s*=\s*48' 'The tray-hide button must use the enlarged hit target.'

Assert-SourceMatch $platformSupport 'virtual void OnFormShown\(MainForm form\)' 'PlatformSupport must expose a post-show lifecycle hook.'
Assert-SourceMatch $mainForm 'Program\.Platform\.OnFormShown\(this\)' 'MainForm must initialize post-show platform behavior after it is visible.'
Assert-SourceDoesNotMatch $windowsSeven 'base\.PostHandleFormInit\(form\)' 'WindowsSeven must not create the notification icon during handle creation.'
Assert-SourceMatch $windowsSeven 'override void OnFormShown\(MainForm form\)' 'WindowsSeven must defer notification icon creation until the form is shown.'
Assert-SourceMatch $windowsSeven 'new NotificationIcon\(form\)' 'WindowsSeven must install the notification icon after the form is shown.'
Assert-SourceMatch $windowsSeven 'form\.ShowInTaskbar\s*=\s*true' 'WindowsSeven must keep the main form in the taskbar.'
Assert-SourceMatch $windowsSeven 'form\.Hide\(\)' 'WindowsSeven must hide the main form to the tray.'
Assert-SourceMatch $windowsSeven 'if \(!form\.Visible\)\s*\{\s*form\.Show\(\)' 'WindowsSeven must only show a hidden form to avoid activation recursion.'
Assert-SourceMatch $windowsSeven '_icon\.Dispose\(\)' 'WindowsSeven must dispose the delayed notification icon on exit.'
Assert-SourceDoesNotMatch $fullscreenManager '_mainForm\.TopMost\s*=\s*!enabled' 'Fullscreen recovery must not make the main form always on top.'
Assert-SourceMatch $fullscreenManager '_mainForm\.GlassMargins\s*=\s*Padding\.Empty' 'Fullscreen recovery must restore the opaque client surface.'

$notificationIcon = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\NotificationIcon.cs')
$mainFormGui = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MainForm_Gui.cs')
Assert-SourceMatch $notificationIcon 'RenderMode\s*=\s*ToolStripRenderMode\.System' 'The tray menu must use the Windows system renderer.'
Assert-SourceMatch $notificationIcon 'ShowImageMargin\s*=\s*false' 'The tray menu must not reserve an image column.'
Assert-SourceDoesNotMatch $notificationIcon 'NativeToolStripRenderer\.SetToolStripRenderer\(_contextMenu\)' 'The tray menu must not use the EVE renderer.'
Assert-SourceMatch $mainFormGui 'ShowEmbeddedSettings\(\)' 'ShowSettingsPanel must reuse the embedded settings host.'

Assert-SourceMatch $monitorForm 'FormBorderStyle\s*=\s*FormBorderStyle\.None' 'MonitorForm must default to the custom EVE frame instead of a system border.'
Assert-SourceMatch $monitorForm 'GlassMargins\s*=\s*Padding\.Empty' 'MonitorForm must avoid an opaque system glass border.'
Assert-SourceMatch $monitorForm 'GetBorderlessResizeHitTest' 'MonitorForm must retain edge resize hit testing without a system border.'
Assert-SourceMatch $monitorForm 'ReceiveMouseClicks\s*=\s*true' 'MonitorForm must receive plain thumbnail clicks.'
Assert-SourceMatch $monitorForm 'ThumbnailPanel_MouseClick' 'MonitorForm must switch the target window from thumbnail clicks.'
Assert-SourceMatch $monitorForm '_thumbnailPanel\.PointToScreen\(e\.Location\)' 'A right click on the thumbnail must open the monitor menu at the cursor.'
Assert-SourceDoesNotMatch $monitorForm 'Strings\.MenuReduce' 'MonitorForm must not expose a minimize or hide command.'
Assert-SourceDoesNotMatch $monitorForm 'Menu_Reduce_click' 'MonitorForm must not retain the minimize or hide handler.'
Assert-SourceMatch $monitorForm 'case WM\.SYSCOMMAND' 'MonitorForm must intercept system minimize commands.'
Assert-SourceMatch $monitorForm '0xF020' 'MonitorForm must block the Windows minimize system command.'
Assert-SourceMatch $monitorForm 'IsIconic\(CurrentThumbnailWindowHandle\.Handle\)' 'MonitorForm must detect a minimized target before activating it.'
Assert-SourceMatch $monitorForm 'ShowWindow\(CurrentThumbnailWindowHandle\.Handle, WindowManagerMethods\.ShowWindowCommand\.Restore\)' 'MonitorForm must restore a minimized target before activating it.'
Assert-SourceMatch $monitorForm 'const int TitleBarHeight = 23' 'MonitorForm title bar must use the requested taller height.'
Assert-SourceMatch $monitorForm 'D2\}' 'MonitorForm must assign readable numbered titles.'
Assert-SourceMatch $monitorForm 'Menu_RenameTitle_click' 'MonitorForm must offer a title rename command.'
Assert-SourceMatch $monitorForm 'const int FrameThickness = 3' 'MonitorForm must reserve enough space for a visible frame on every edge.'
Assert-SourceMatch $monitorForm 'new Pen\(EveUiPalette\.Border, 1\.0f\)' 'MonitorForm must use the main title-divider color with the reduced single frame.'
Assert-SourceDoesNotMatch $monitorForm '_chromeToolStripMenuItem' 'MonitorForm must not expose a window-edge toggle.'
Assert-SourceDoesNotMatch $monitorForm 'Menu_Chrome_click' 'MonitorForm must not retain the window-edge toggle handler.'
Assert-SourceMatch $monitorForm 'FormBorderStyle\s*=\s*FormBorderStyle\.None' 'MonitorForm must start without the Windows window edge.'
Assert-SourceDoesNotMatch $monitorForm 'DrawLine\(accent, 0, 0' 'MonitorForm title bar must not draw a top accent line.'
Assert-SourceMatch $monitorForm 'RemoveRightClickMenuImages' 'MonitorForm right-click menus must remove image content.'
Assert-SourceMatch $monitorForm '_form\.TopMost\s*=\s*true' 'MonitorForm must stay topmost in every fullscreen state.'
Assert-SourceDoesNotMatch $monitorForm '_form\.TopMost\s*=\s*!enabled' 'MonitorForm fullscreen must not disable topmost mode.'
Assert-SourceMatch $monitorForm 'new MonitorRegionForm\(this\)' 'MonitorForm must reopen the full region editor.'
Assert-SourceMatch $thumbnailPanel 'ReceiveMouseClicks' 'ThumbnailPanel must support monitor click activation.'
Assert-SourceMatch $thumbnailPanel 'e\.Button != MouseButtons\.Right' 'ThumbnailPanel must reserve right clicks for the monitor menu.'
Assert-SourceMatch $monitorForm 'UseBitmapCapture\s*=\s*true' 'Monitor windows must use bitmap capture to avoid DWM thumbnail color shifts.'
Assert-SourceMatch $monitorForm 'ShowPlaceholderLabel\s*=\s*false' 'Monitor windows must not restore the placeholder overlay after region selection.'
Assert-SourceMatch $thumbnailPanel 'public bool UseBitmapCapture' 'ThumbnailPanel must expose monitor-only bitmap capture mode.'
Assert-SourceMatch $thumbnailPanel 'public bool ShowPlaceholderLabel' 'ThumbnailPanel must let monitor windows suppress the placeholder overlay.'
Assert-SourceMatch $thumbnailPanel '_labelGlass\.Visible = _showPlaceholderLabel && !value' 'Region drawing state must preserve the placeholder visibility choice.'
Assert-SourceMatch $thumbnailPanel 'PrintWindow' 'Bitmap capture must request the source window to render its client content.'
Assert-SourceMatch $thumbnailPanel 'PW_CLIENTONLY' 'Bitmap capture must exclude the source window frame.'
Assert-SourceMatch $thumbnailPanel 'PW_RENDERFULLCONTENT' 'Bitmap capture must request full client rendering where supported.'
Assert-SourceMatch $thumbnailPanel 'showDwmThumbnail' 'Bitmap capture failures must fall back to the DWM thumbnail.'
Assert-SourceMatch $thumbnailPanel 'IsIconic\(_bitmapCaptureWindow\)' 'Bitmap capture must fall back before trying to render a minimized target.'
Assert-SourceDoesNotMatch $thumbnailPanel 'IsIconic\(_bitmapCaptureWindow\)\)\s*\{\s*RestoreDwmThumbnail\(\)' 'A minimized target must retain its last bitmap frame instead of switching back to DWM colors.'
Assert-SourceMatch $thumbnailPanel 'bool becameAvailable\s*=\s*!_hasBitmapCaptureFrame' 'Bitmap capture must identify only its first successful frame.'
Assert-SourceMatch $thumbnailPanel 'if \(becameAvailable \|\| _dwmThumbnailVisible\)\s*\{?\s*UpdateThubmnail\(\)' 'DWM visibility must switch when a bitmap crop becomes drawable after fallback.'
Assert-SourceMatch $thumbnailPanel 'DoubleBuffered\s*=\s*true' 'Bitmap capture must use double-buffered painting to avoid visible redraw flashes.'
Assert-SourceMatch $thumbnailPanel '_dwmThumbnailVisible' 'Bitmap capture must track DWM visibility separately from its bitmap frame.'
Assert-SourceMatch $thumbnailPanel 'showDwmThumbnail != _dwmThumbnailVisible' 'Region resizing must not update an already-hidden DWM thumbnail.'
Assert-SourceMatch $thumbnailPanel 'HasDrawableBitmapCaptureFrame' 'Bitmap capture must distinguish a drawable crop from a merely available frame.'
Assert-SourceMatch $thumbnailPanel 'showDwmThumbnail = !_useBitmapCapture \|\| !HasDrawableBitmapCaptureFrame\(\)' 'DWM must remain visible when the current bitmap crop cannot be drawn.'
Assert-SourceMatch $thumbnailPanel 'if \(becameAvailable \|\| _dwmThumbnailVisible\)' 'A newly drawable bitmap crop must replace its DWM fallback.'
Assert-SourceMatch $thumbnailPanel 'ShowNoActivate' 'Initial minimized monitoring must restore the target without activation for first-frame capture.'
Assert-SourceMatch $thumbnailPanel 'ShowMinNoActive' 'Initial minimized monitoring must return the target to a minimized state after capture.'
Assert-SourceMatch $thumbnailPanel '_currentRegion = value;\s*_regionEnabled = \(value != null\);\s*UpdateThubmnail\(\);\s*Invalidate\(\);' 'Changing a monitor region must repaint the bitmap immediately.'
Assert-SourceMatch $windowManagerMethods 'IsIconic' 'Window manager methods must expose minimized-state detection.'
Assert-SourceMatch $windowManagerMethods 'ShowWindowCommand' 'Window manager methods must expose the restore command.'
Assert-SourceMatch $windowManagerMethods 'Restore\s*=\s*9' 'The restore command must use the Windows SW_RESTORE value.'
Assert-SourceMatch $windowManagerMethods 'ShowNoActivate\s*=\s*4' 'Window manager methods must expose no-activate restoration.'
Assert-SourceMatch $windowManagerMethods 'ShowMinNoActive\s*=\s*7' 'Window manager methods must expose no-activate minimization.'
Assert-SourceMatch $storedMonitorLayout 'MonitorTitle' 'Saved monitor layouts must retain the monitor title.'
Assert-SourceMatch $storedMonitorLayoutArray 'MonitorTitle' 'Monitor layout XML must read and write the monitor title.'
Assert-SourceMatch $monitorForm 'layout\.MonitorTitle' 'Applying a saved layout must restore its monitor title.'
Assert-SourceMatch $monitorForm 'SetMonitorTitle\(' 'MonitorForm must centralize title updates for saved layouts and rename commands.'

# Controller-to-monitor lifecycle regressions.
Assert-SourceMatch $mainForm 'MonitorForm _lastMonitorForm' 'MainForm must track the monitor form used for last-window persistence.'
Assert-SourceMatch $mainForm 'HandleTargetWindowDestroyed\(' 'MainForm must dispatch destroyed target handles to monitor forms.'
Assert-SourceMatch $windowKeeper 'Form\.HandleTargetWindowDestroyed\(destroyedHandle\)' 'WindowKeeper must dispatch destroyed targets instead of reading only MainForm thumbnail state.'
Assert-SourceMatch $groupSwitchManager 'Form\.SetGroupMonitorThumbnail\(next\.WindowHandle\)' 'Group switching must retarget its existing monitor instead of creating a new one.'
Assert-SourceDoesNotMatch $groupSwitchManager 'Form\.SetThumbnail\(next\.WindowHandle, null\)' 'Group switching must not create a new monitor for every activation.'
Assert-SourceMatch $program 'if \(_mainForm\.CurrentThumbnailWindowHandle != null\)' 'Program must persist the tracked monitor target without requiring a MainForm thumbnail.'
Assert-SourceDoesNotMatch $program '_mainForm\.ThumbnailPanel\.IsShowingThumbnail && _mainForm\.CurrentThumbnailWindowHandle != null' 'Program must not use the controller thumbnail as the restore condition.'
Assert-SourceMatch $mainForm 'CaptureLastMonitorState\(\);\s*CloseMonitorForms\(\)' 'MainForm must capture the last monitor state before closing monitor windows.'
Assert-SourceMatch $program '_mainForm\.HasLastMonitorDisplayState' 'Program must persist the captured monitor display state.'
Assert-SourceMatch $mainForm 'else if \(!_isExiting\)\s*\{\s*_lastMonitorHandle = null;\s*_hasLastMonitorDisplayState = false;' 'Destroyed targets must clear stale restore data outside the shutdown path.'
Assert-SourceMatch $options 'monitorForm\.ApplyStartupOptions\(this\)' 'Startup display options must be applied to the created monitor form.'
Assert-SourceMatch $mainForm 'CloseEmbeddedSettings\(\);\s*_msgPumpManager\.Dispose\(\)' 'Exit must commit embedded settings before disposing the message pump.'
Assert-SourceMatch $regionPanel 'void Attach\(IThumbnailRegionHost regionHost\)' 'RegionPanel must be reusable by monitor windows.'
Assert-SourceMatch $regionPanel '_regionHost\.SelectedThumbnailRegion' 'RegionPanel must persist monitor window regions.'
Assert-SourceMatch $regionPanelDesigner 'textRegionName\.TextChanged' 'Region saving must react when the typed region name changes.'
Assert-SourceMatch $regionPanel 'buttonSave\.Enabled = !string\.IsNullOrWhiteSpace\(textRegionName\.Text\)' 'The save button must only enable after a region name is entered.'
Assert-SourceMatch $monitorRegionForm 'ShowBesideMonitor' 'The monitor region editor must display beside its monitor window.'
Assert-SourceMatch $optionsPanel 'groupLanguage\.ForeColor\s*=\s*EveUiPalette\.TextBright' 'The language heading must remain visible on the dark settings surface.'
Assert-SourceMatch $optionsPanel 'groupHotkeys\.ForeColor\s*=\s*EveUiPalette\.TextBright' 'The hotkey heading must remain visible on the dark settings surface.'
Assert-SourceMatch $optionsPanel 'btnClose\.Visible\s*=\s*false' 'The embedded settings panel must not show its redundant close button.'
Assert-SourceMatch $optionsPanel 'new EveScrollHost' 'The settings panel must use the EVE scroll host.'
Assert-SourceMatch $optionsPanel 'AutoScroll\s*=\s*false' 'The settings panel must not display a system scrollbar.'
Assert-SourceMatch $optionsPanel 'new EveComboBoxOverlay' 'The language selector must overlay the complete native combo box.'
Assert-SourceMatch $optionsPanel 'AnchorStyles\.Top \| AnchorStyles\.Left \| AnchorStyles\.Right' 'The language selector overlay must stretch with the native combo box.'
Assert-SourceMatch $optionsPanel 'comboLanguage\.Visible\s*=\s*false' 'The native language combo box must not remain visible under the EVE selector.'
Assert-SourceMatch $controls 'class EveScrollHost' 'The EVE scroll host must be implemented.'
Assert-SourceMatch $controls 'class EveNavigationButton' 'EveNavigationButton must be implemented.'
Assert-SourceMatch $controls 'class EveComboBoxOverlay' 'The EVE language combo box overlay must be implemented.'
Assert-SourceMatch $controls 'DrawRectangle\(border' 'The EVE language selector must draw its own dark border.'
Assert-SourceMatch $controls '_dropDown\.Show\(this' 'The EVE language selector must open its custom dark menu.'
Assert-SourceMatch $controls 'ContextMenuStrip _dropDown' 'The EVE language selector must own a custom dark menu.'
Assert-SourceMatch $controls 'class EveGroupBox' 'The settings panel must use custom EVE group borders.'
Assert-SourceMatch $controls 'new Pen\(EveUiPalette\.Accent\)' 'The settings group borders must use the EVE cyan accent.'
Assert-SourceMatch $controls '_dropDown\.MinimumSize\s*=\s*new Size\(Width, 0\)' 'The language menu must match the selector width.'
Assert-SourceMatch $optionsDesigner 'new EveGroupBox\(\)' 'The settings groups must avoid Windows-native group-box borders.'

$onActivatedSection = $mainForm.Substring($mainForm.IndexOf('protected override void OnActivated'), $mainForm.IndexOf('protected override void OnMouseDoubleClick') - $mainForm.IndexOf('protected override void OnActivated'))
Assert-SourceDoesNotMatch $onActivatedSection 'RestoreForm' 'OnActivated must not recursively restore the form.'

$hitTestSection = $mainForm.Substring($mainForm.IndexOf('case WM.NCHITTEST:'))
Assert-SourceMatch $hitTestSection 'HT\.TRANSPARENT' 'Click-through mode must retain WM_NCHITTEST transparency.'

Write-Host 'Main control EVE UI contract passed.'
