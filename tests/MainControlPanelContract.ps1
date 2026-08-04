$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$mainForm = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MainForm.cs')
$program = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Program.cs')
$options = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\StartupOptions\Options.cs')
$windowKeeper = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MessagePumpProcessors\WindowKeeper.cs')
$groupSwitchManager = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MessagePumpProcessors\GroupSwitchManager.cs')
$mainChildForms = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MainForm_ChildForms.cs')
$designer = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MainForm.Designer.cs')
$controlsPath = Join-Path $repoRoot 'src\OnTopReplica\EveControlPanelControls.cs'
$hitTest = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Native\HT.cs')
$platformSupport = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\PlatformSupport.cs')
$windowsSeven = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Platforms\WindowsSeven.cs')
$fullscreenManager = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\FullscreenFormManager.cs')
$monitorForm = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MonitorForm.cs')
$thumbnailPanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\ThumbnailPanel.cs')
$windowListMenuManager = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\WindowListMenuManager.cs')
$windowManagerMethods = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Native\WindowManagerMethods.cs')
$storedMonitorLayout = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\StoredMonitorLayout.cs')
$storedMonitorLayoutArray = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\StoredMonitorLayoutArray.cs')
$settings = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Properties\Settings.settings')
$settingsDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Properties\Settings.Designer.cs')
$assemblyInfo = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Properties\AssemblyInfo.cs')
$projectFile = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\OnTopReplica.csproj')
$aboutPanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\AboutPanel.cs')
$aboutPanelDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\AboutPanel.Designer.cs')
$aboutContents = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\AboutPanelContents.cs')
$aboutContentsDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\AboutPanelContents.Designer.cs')
$sidePanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanel.cs')
$sidePanelContainer = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanelContainer.cs')
$sidePanelContainerDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanelContainer.Designer.cs')
$strings = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Strings.resx')
$stringsZh = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Strings.zh.resx')
$stringsZhTw = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Strings.zh-TW.resx')
$stringsDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Strings.Designer.cs')
$regionPanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\RegionPanel.cs')
$regionPanelDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\RegionPanel.Designer.cs')
$monitorRegionForm = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\MonitorRegionForm.cs')
$optionsPanel = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\OptionsPanel.cs')
$optionsDesigner = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\SidePanels\OptionsPanel.Designer.cs')
$imageComboBox = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\ImageComboBox.cs')
$nativeToolStripRenderer = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\NativeToolStripRenderer.cs')
$appPaths = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\AppPaths.cs')
$fixedPathSettingsProvider = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\FixedPathSettingsProvider.cs')
$settingsProviderBinding = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\Properties\Settings.cs')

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
Assert-SourceMatch $mainForm '_primaryMonitorCommand' 'MainForm must retain the primary command used to open the window menu.'
Assert-SourceMatch $mainForm '_primaryMonitorCommand\.MouseClick \+= AddMonitorButton_MouseClick' 'The primary monitor command must capture its click position before the dashboard changes.'
Assert-SourceMatch $mainForm '_monitorSelectionMenu\s*=\s*new ContextMenuStrip\(components\);' 'The primary monitor command must use a dedicated standalone menu.'
Assert-SourceMatch $mainForm 'new WindowListMenuManager\(this, _monitorSelectionMenu, \(\) => null\)' 'The dedicated monitor menu must use its own window-list manager.'
Assert-SourceMatch $mainForm '_monitorSelectionWindowListManager\.WindowSelected \+= WindowListManager_WindowSelected' 'The dedicated monitor menu must create monitor windows through the existing selection callback.'
Assert-SourceMatch $mainForm '_monitorSelectionWindowListManager\.PrepareMenu\(\);\s*Point menuLocation = _primaryMonitorCommand\.PointToScreen' 'Window selection must populate the dedicated menu before calculating the button-right screen position.'
Assert-SourceMatch $mainForm 'Size menuSize = _monitorSelectionMenu\.GetPreferredSize\(Size\.Empty\);' 'Window selection must calculate the final dedicated-menu size before positioning.'
Assert-SourceMatch $mainForm 'if \(menuLocation\.Y \+ menuSize\.Height > workingArea\.Bottom\)\s*menuLocation\.Y = Math\.Max\(workingArea\.Top, workingArea\.Bottom - menuSize\.Height\);' 'Window selection must move upward only when its bottom would cross the taskbar working area.'
Assert-SourceMatch $mainForm '_monitorSelectionMenu\.Show\(menuLocation\);' 'Window selection must show the dedicated standalone menu at the calculated screen position.'
Assert-SourceDoesNotMatch $mainForm 'menuWindows\.Show\(menuLocation\)' 'The primary monitor command must not directly show the shared submenu.'
Assert-SourceDoesNotMatch $mainForm '_monitorSelectionMenu\.OwnerItem' 'The dedicated monitor menu must not be attached to a parent menu item.'
Assert-SourceDoesNotMatch $mainForm 'menuWindows\.Show\(MousePosition\)' 'Window selection must not follow the cursor.'
Assert-SourceDoesNotMatch $mainForm '_monitorSelectionMenu\.MaximumSize' 'Window selection must not limit the dedicated menu height.'
Assert-SourceMatch $windowListMenuManager 'public void PrepareMenu\(\)\s*\{\s*RefreshMenu\(\);\s*_menuPrepared = true;\s*\}' 'WindowListMenuManager must expose a pre-show refresh operation.'
Assert-SourceMatch $windowListMenuManager 'if \(_menuPrepared\)\s*\{\s*_menuPrepared = false;\s*return;\s*\}' 'WindowListMenuManager must not rebuild the prepared menu during its opening event.'
Assert-SourceMatch $thumbnailPanel 'GetDwmDestination\(target\)' 'DWM thumbnails must translate their child-panel destination into top-level form coordinates.'
Assert-SourceMatch $thumbnailPanel 'owner\.PointToClient\(PointToScreen\(localTarget\.Location\)\)' 'DWM destination translation must preserve the thumbnail panel offset below the custom title bar.'
Assert-SourceMatch $mainForm 'RemoveRightClickMenuImages' 'MainForm right-click menus must remove image content.'
Assert-SourceMatch $mainForm '_addMonitorButton\.Click \+= MonitorDashboardButton_Click' 'The left monitor icon must only switch back to the monitor dashboard.'
Assert-SourceDoesNotMatch $mainForm '_primaryMonitorCommand\.Click \+= AddMonitorButton_Click' 'The primary command click event must not defer coordinate capture.'
Assert-SourceMatch $mainForm 'private void AddMonitorButton_MouseClick\(object sender, MouseEventArgs e\)' 'The primary monitor command must receive its original mouse event.'
Assert-SourceMatch $mainForm 'private void MonitorDashboardButton_Click\(object sender, EventArgs e\)\s*\{\s*ShowMonitorDashboard\(\);\s*\}' 'The left monitor icon handler must not open the window menu.'
Assert-SourceDoesNotMatch $mainForm 'TopMost\s*=\s*true' 'MainForm must not restore an always-on-top state.'
Assert-SourceMatch $mainForm 'Strings\.ControlPanelMinimizeTT' 'The main minimize tooltip must use localized resources.'
Assert-SourceMatch $mainForm 'Strings\.ControlPanelHideToTrayTT' 'The main tray-hide tooltip must use localized resources.'
Assert-SourceMatch $mainForm 'Strings\.ControlPanelAddMonitor' 'The add-monitor labels must use localized resources.'
Assert-SourceMatch $mainForm 'Strings\.ControlPanelTitle' 'The main workspace title must use localized resources.'
Assert-SourceMatch $mainForm 'Strings\.ControlPanelTargetWindow' 'The target-window detail must use localized resources.'
Assert-SourceMatch $mainForm 'Strings\.ControlPanelMonitorCount' 'The monitor count must use a localized format.'
Assert-SourceMatch $monitorForm 'Strings\.MonitorWindowDefaultTitle' 'Default monitor titles must use localized resources.'
Assert-SourceMatch $monitorForm 'Strings\.MonitorWindowRenameTitle' 'Monitor title rename commands must use localized resources.'
Assert-SourceMatch $monitorForm 'Strings\.MonitorWindowNameLabel' 'The monitor title dialog label must use localized resources.'
Assert-SourceMatch $strings '<data name="ControlPanelAddMonitor"' 'English resources must include the localized control-panel text.'
Assert-SourceMatch $stringsZh '<data name="ControlPanelAddMonitor"' 'Simplified Chinese resources must include the localized control-panel text.'
Assert-SourceMatch $stringsZhTw '<data name="ControlPanelAddMonitor"' 'Traditional Chinese resources must include the localized control-panel text.'
Assert-SourceMatch $stringsDesigner 'internal static string ControlPanelAddMonitor' 'Strongly typed resources must expose the localized control-panel text.'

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
Assert-SourceMatch $controls 'About' 'EveGlyph must include an About icon.'
Assert-SourceMatch $controls 'DrawAbout' 'The EVE glyph renderer must draw the About icon.'
Assert-SourceMatch $controls 'DrawAbout[\s\S]*?new SolidBrush\(pen\.Color\)[\s\S]*?FillEllipse' 'The About glyph must draw a visible lowercase-i dot inside its circle.'
Assert-SourceDoesNotMatch $controls 'DrawLine\(pen, centerX, bounds\.Top \+ 5, centerX, bounds\.Top \+ 5\)' 'The About glyph must not rely on a zero-length line for the lowercase-i dot.'
Assert-SourceMatch $controls 'class EveFramePanel' 'EveFramePanel must be implemented.'
Assert-SourceMatch $controls 'class EveFramePanel[\s\S]*?new Rectangle\(1, 1, ClientSize\.Width - 3, ClientSize\.Height - 3\)[\s\S]*?new Pen\(EveUiPalette\.Border, 1\.0f\)' 'MainForm must use the same border line as MonitorForm.'
Assert-SourceDoesNotMatch $controls 'BorderlessHitTest' 'EveFramePanel must not own top-level resize hit testing.'
Assert-SourceDoesNotMatch $controls 'class EveActionButton' 'The boxed action-button skin must not remain in the Neocom controller.'
Assert-SourceDoesNotMatch $controls 'for \(int x = 12' 'The title bar must not draw decorative cyan dash lines.'
Assert-SourceDoesNotMatch $controls 'DrawLine\(accentPen' 'The frame must not draw decorative cyan accent lines.'
Assert-SourceDoesNotMatch $controls 'DrawLine\(accent, 0, 0' 'The title bar must not draw a cyan accent line.'
Assert-SourceMatch $mainForm 'minimizeButton\.Width\s*=\s*48' 'The taskbar-minimize button must use the enlarged hit target.'
Assert-SourceMatch $mainForm 'closeToTrayButton\.Width\s*=\s*48' 'The tray-hide button must use the enlarged hit target.'
Assert-SourceMatch $mainForm 'RowCount\s*=\s*5' 'The navigation rail must reserve rows for monitor, settings, About, exit, and spacing.'
Assert-SourceMatch $mainForm 'CreateNavigationButton\(EveGlyph\.About, Strings\.MenuAbout' 'The navigation rail must include a localized About button.'
Assert-SourceMatch $mainForm 'aboutButton\.Click \+= Menu_About_click' 'The About navigation button must reuse the existing About action.'
Assert-SourceMatch $mainForm 'rail\.Controls\.Add\(aboutButton, 0, 2\);\s*rail\.Controls\.Add\(_exitButton, 0, 3\);' 'The About navigation button must appear immediately above Exit.'

Assert-SourceMatch $platformSupport 'virtual void OnFormShown\(MainForm form\)' 'PlatformSupport must expose a post-show lifecycle hook.'
Assert-SourceMatch $program 'CultureInfo\.InvariantCulture\.Equals\(Settings\.Default\.Language\)\s*\? CultureInfo\.InstalledUICulture\s*:\s*Settings\.Default\.Language' 'Default language selection must follow the installed Windows UI language.'
Assert-SourceDoesNotMatch $program 'Update\.CheckForUpdate\(\);' 'Program startup must not automatically contact the obsolete update feed.'
Assert-SourceMatch $mainForm 'Program\.Platform\.OnFormShown\(this\)' 'MainForm must initialize post-show platform behavior after it is visible.'
Assert-SourceMatch $mainForm 'RestoreMainControlPanelLocation\(\);\s*//Apply startup options\s*_startupOptions\.Apply\(this\)' 'MainForm must restore its independent saved location before explicit startup options are applied.'
Assert-SourceMatch $mainForm 'Screen\.FromRectangle\(new Rectangle\(savedLocation, Size\)\)\.WorkingArea' 'MainForm must clamp a saved location to an available screen working area.'
Assert-SourceMatch $mainForm 'StartPosition\s*=\s*FormStartPosition\.Manual;\s*Location\s*=\s*new Point\(x, y\);' 'MainForm must use the validated saved location.'
Assert-SourceMatch $program '_mainForm\.WindowState == FormWindowState\.Normal\s*\? _mainForm\.Location\s*:\s*_mainForm\.RestoreBounds\.Location' 'Program must preserve the normal main location when exiting from a minimized state.'
Assert-SourceMatch $program 'Settings\.Default\.MainControlPanelLocation = mainControlPanelLocation;\s*Settings\.Default\.HasMainControlPanelLocation = true;' 'Program must save the main control panel location independently from monitor restore state.'
Assert-SourceMatch $settings 'Setting Name="MainControlPanelLocation" Type="System\.Drawing\.Point" Scope="User"' 'Settings must declare the independent main control panel location.'
Assert-SourceMatch $settings 'Setting Name="HasMainControlPanelLocation" Type="System\.Boolean" Scope="User"' 'Settings must distinguish a saved main location from the default point.'
Assert-SourceMatch $settingsDesigner 'public global::System\.Drawing\.Point MainControlPanelLocation' 'Generated settings access must expose the main control panel location.'
Assert-SourceMatch $settingsDesigner 'public bool HasMainControlPanelLocation' 'Generated settings access must expose whether the main location has been saved.'
Assert-SourceMatch $aboutPanel 'Application\.ProductVersion' 'The About panel must display the actual assembly version.'
Assert-SourceMatch $aboutPanelDesigner 'MinimumSize\s*=\s*new System\.Drawing\.Size\(520, 480\)' 'The About panel must use the enlarged readable size.'
Assert-SourceMatch $aboutPanelDesigner 'panelContents\.Size\s*=\s*new System\.Drawing\.Size\(496, 433\)' 'The enlarged About panel must provide a wider content area.'
Assert-SourceMatch $aboutContents 'linkAuthor\.Links\.Clear\(\)' 'The LaplaceFox maintainer name must not retain the original author hyperlink.'
Assert-SourceMatch $aboutContents 'linkHomepage\.Visible\s*=\s*false' 'The obsolete CodePlex homepage must be hidden from About.'
Assert-SourceMatch $aboutContents 'buttonUpdate\.Visible\s*=\s*false' 'The obsolete CodePlex update action must be hidden from About.'
Assert-SourceMatch $aboutContents 'linkContribute\.Visible\s*=\s*false' 'The obsolete CodePlex contribution action must be hidden from About.'
Assert-SourceMatch $aboutContentsDesigner 'labelTranslators\.Location\s*=\s*new System\.Drawing\.Point\(0, 276\)' 'The About content must use the compact current-version layout.'
Assert-SourceMatch $sidePanel 'public virtual bool UseEveStyle' 'Side panels must be able to opt into the EVE window style.'
Assert-SourceMatch $sidePanel 'public virtual bool KeepOnTop' 'Side panels must explicitly control their topmost behavior.'
Assert-SourceMatch $aboutPanel 'public override bool UseEveStyle[\s\S]*?return true;' 'AboutPanel must opt into the EVE window style.'
Assert-SourceMatch $aboutPanel 'public override bool KeepOnTop[\s\S]*?return false;' 'AboutPanel must not be always on top.'
Assert-SourceMatch $sidePanelContainer 'TopMost\s*=\s*panel\.KeepOnTop' 'SidePanelContainer must apply each panel topmost preference.'
Assert-SourceMatch $sidePanelContainer 'if \(panel\.UseEveStyle\)[\s\S]*?ConfigureEveStyle' 'SidePanelContainer must configure the EVE window only for opted-in panels.'
Assert-SourceMatch $sidePanelContainer 'FormBorderStyle\s*=\s*FormBorderStyle\.None' 'The EVE side-panel window must remove the native frame.'
Assert-SourceMatch $sidePanelContainer 'new EveTitleBar' 'The EVE side-panel window must reuse the main title bar.'
Assert-SourceMatch $sidePanelContainer 'CreateEveCloseButton' 'The EVE side-panel window must provide a matching close button.'
Assert-SourceMatch $sidePanelContainer 'GlassMargins\s*=\s*Padding\.Empty' 'The EVE side-panel window must use an opaque client surface.'
Assert-SourceMatch $sidePanelContainer 'ReleaseCapture\(\)[\s\S]*?WM\.NCLBUTTONDOWN' 'The EVE About title bar must support window dragging.'
Assert-SourceDoesNotMatch $sidePanelContainerDesigner 'TopMost\s*=\s*true' 'SidePanelContainer must not default every panel to always on top.'
Assert-SourceMatch $aboutPanel 'ApplyEveStyle' 'AboutPanel must apply EVE colors to its version area.'
Assert-SourceMatch $aboutContents 'ApplyEveStyle' 'AboutPanelContents must apply EVE colors to visible content.'
Assert-SourceMatch $aboutPanelDesigner 'labelVersion\s*=\s*new System\.Windows\.Forms\.Label\(\)' 'The About version label must use a dark-style-compatible control.'
Assert-SourceMatch $controls 'class EveLabeledDivider\s*:\s*WindowsFormsAero\.LabeledDivider' 'The About panel must use a local divider that can honor the EVE text color.'
Assert-SourceMatch $controls 'DrawString\(Text, Font, textBrush' 'The EVE divider must draw its title with its configured foreground color.'
Assert-SourceMatch $aboutContents 'divider\.ForeColor\s*=\s*EveUiPalette\.TextBright' 'The About divider titles must use bright EVE text.'
if ([regex]::Matches($aboutContentsDesigner, 'new EveLabeledDivider\(\)').Count -ne 4) {
    throw 'All four visible About divider titles must use EveLabeledDivider.'
}
Assert-SourceDoesNotMatch $aboutContentsDesigner 'new WindowsFormsAero\.LabeledDivider\(\)' 'The About panel must not instantiate the third-party divider that hard-codes black text.'
Assert-SourceMatch $strings '<data name="AboutAuthorContent"[\s\S]*?<value>LaplaceFox</value>' 'English About resources must name LaplaceFox as the current maintainer.'
Assert-SourceMatch $stringsZh '<data name="AboutAuthorContent"[\s\S]*?<value>LaplaceFox</value>' 'Simplified Chinese About resources must name LaplaceFox as the current maintainer.'
Assert-SourceMatch $stringsZhTw '<data name="AboutAuthorContent"[\s\S]*?<value>LaplaceFox</value>' 'Traditional Chinese About resources must name LaplaceFox as the current maintainer.'
Assert-SourceMatch $stringsZh 'OnTopReplica 3\.5\.1' 'Simplified Chinese About text must describe the current feature set.'
Assert-SourceMatch $stringsZh 'Lorenz Cuno Klopfenstein' 'About credits must retain the original author attribution.'
Assert-SourceMatch $assemblyInfo 'AssemblyCopyright.*Lorenz Cuno Klopfenstein 2010' 'The About refresh must not replace the original copyright attribution.'
Assert-SourceMatch $assemblyInfo 'AssemblyVersion\("3\.5\.4\.2"\)' 'The assembly version must identify recall v3.5.4.2.'
Assert-SourceMatch $assemblyInfo 'AssemblyFileVersion\("3\.5\.4\.2"\)' 'The file version must identify recall v3.5.4.2.'
Assert-SourceMatch $projectFile '<ApplicationVersion>3\.5\.4\.2</ApplicationVersion>' 'The application version must identify recall v3.5.4.2.'
Assert-SourceMatch $mainChildForms 'x = Math\.Min\(Math\.Max\(x, workingArea\.Left\)' 'Side panels must remain horizontally visible after enlarging About.'
Assert-SourceMatch $mainChildForms 'int y = Math\.Min\(Math\.Max\(Location\.Y, workingArea\.Top\)' 'Side panels must remain vertically visible after enlarging About.'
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
Assert-SourceMatch $nativeToolStripRenderer 'ContextMenuFontScale\s*=\s*1\.2f' 'Context-menu text must be enlarged by exactly 20 percent.'
Assert-SourceMatch $nativeToolStripRenderer 'SystemFonts\.MenuFont[\s\S]*?SizeInPoints\s*\*\s*ContextMenuFontScale' 'Context-menu scaling must preserve the Windows menu font and DPI behavior.'
Assert-SourceMatch $nativeToolStripRenderer 'contextMenu\.AutoSize\s*=\s*true' 'Context menus must expand to fit the enlarged text.'
Assert-SourceMatch $mainForm 'SetContextMenuFontScale\([\s\S]*?menuContext[\s\S]*?_monitorSelectionMenu' 'Main-form context menus must use the enlarged menu font.'
Assert-SourceMatch $monitorForm 'SetContextMenuFontScale\([\s\S]*?_menuContext[\s\S]*?_menuFullscreenContext' 'Monitor-window context menus must use the enlarged menu font.'
Assert-SourceMatch $notificationIcon 'SetContextMenuFontScale\(_contextMenu\)' 'The tray context menu must use the enlarged menu font.'
Assert-SourceMatch $nativeToolStripRenderer 'contextMenu\.Disposed\s*\+=' 'Scaled context-menu fonts must be released when their menu is disposed.'
Assert-SourceMatch $nativeToolStripRenderer 'scaledFont\.Dispose\(\)' 'The scaled context-menu font must have an explicit disposal path.'
Assert-SourceMatch $monitorForm 'protected override void Dispose\(bool disposing\)[\s\S]*?_selectionStateTimer\.Dispose\(\)[\s\S]*?_menuContext\.Dispose\(\)[\s\S]*?_menuFullscreenContext\.Dispose\(\)' 'MonitorForm must dispose its timer and all owned context menus.'
Assert-SourceMatch $notificationIcon '_contextMenu\.Dispose\(\)' 'The tray context menu must be disposed together with the notification icon.'
Assert-SourceDoesNotMatch $notificationIcon 'Strings\.MenuSettings' 'The tray menu must not expose Settings.'
Assert-SourceDoesNotMatch $notificationIcon 'TaskIconSettings_click' 'The tray icon must not retain an unused Settings handler.'
Assert-SourceMatch $mainFormGui 'ShowEmbeddedSettings\(\)' 'ShowSettingsPanel must reuse the embedded settings host.'

Assert-SourceMatch $appPaths 'SpecialFolder\.LocalApplicationData' 'User settings must use the writable per-user location on the C drive.'
Assert-SourceMatch $appPaths 'Path\.Combine\(localAppData, AppDataFolder, "user\.config"\)' 'User settings must use one stable OnTopReplica user.config path.'
Assert-SourceMatch $fixedPathSettingsProvider 'class FixedPathSettingsProvider\s*:\s*SettingsProvider,\s*IApplicationSettingsProvider' 'Settings must use a provider that supports normal saves and application-settings lifecycle calls.'
Assert-SourceMatch $fixedPathSettingsProvider 'ConfigurationManager\.OpenExeConfiguration\([\s\S]*?ConfigurationUserLevel\.PerUserRoamingAndLocal\)' 'The fixed provider must migrate the active legacy user.config on first use.'
Assert-SourceMatch $fixedPathSettingsProvider 'FindLegacySettingsPath\(legacyConfiguration\.FilePath\)' 'The fixed provider must locate a previous config when the new version path does not exist yet.'
Assert-SourceMatch $fixedPathSettingsProvider 'GetDirectories\("OnTopReplica\.exe_\*", SearchOption\.TopDirectoryOnly\)' 'Cross-folder migration must only inspect OnTopReplica legacy settings directories.'
Assert-SourceMatch $fixedPathSettingsProvider 'OrderByDescending\(file\s*=>\s*file\.LastWriteTimeUtc\)' 'Legacy migration must prefer the most recently used OnTopReplica user.config.'
Assert-SourceMatch $fixedPathSettingsProvider 'MigrateLegacySettings\(legacyPath, fixedPath\)' 'The fixed provider must copy the selected legacy settings into the stable path.'
Assert-SourceMatch $fixedPathSettingsProvider 'AppPaths\.UserSettingsFilePath' 'The fixed provider must read and write the stable C-drive settings file.'
Assert-SourceMatch $settingsProviderBinding 'SettingsProvider\(typeof\(FixedPathSettingsProvider\)\)' 'The generated Settings wrapper must be bound to the fixed-path provider through a partial class.'
Assert-SourceMatch $projectFile '<Compile Include="FixedPathSettingsProvider\.cs"\s*/>' 'The project must compile the fixed-path settings provider.'
Assert-SourceMatch $projectFile '<Compile Include="Properties\\Settings\.cs"\s*/>' 'The project must compile the non-generated settings-provider binding.'
Assert-SourceMatch $projectFile '<Reference Include="System\.Configuration"\s*/>' 'The fixed-path settings provider must use the framework System.Configuration assembly.'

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
Assert-SourceMatch $strings '<data name="MonitorWindowDefaultTitle"[\s\S]*?\{0:D2\}' 'MonitorForm resources must assign readable numbered titles.'
Assert-SourceMatch $monitorForm 'Menu_RenameTitle_click' 'MonitorForm must offer a title rename command.'
Assert-SourceMatch $monitorForm 'const int FrameThickness = 3' 'MonitorForm must reserve enough space for a visible frame on every edge.'
Assert-SourceMatch $monitorForm 'new Pen\(EveUiPalette\.Border, 1\.0f\)' 'MonitorForm must use the main title-divider color with the reduced single frame.'
Assert-SourceMatch $monitorForm 'case WM\.NCLBUTTONDOWN:[\s\S]*?m\.WParam\.ToInt32\(\) == HT\.CAPTION[\s\S]*?SelectMonitor\(\);[\s\S]*?if \(PositionLocked\)[\s\S]*?m\.Result = IntPtr\.Zero;[\s\S]*?return;' 'A locked monitor must reject native caption dragging before Windows starts moving it.'
Assert-SourceMatch $monitorForm 'TitleBar_MouseDown[\s\S]*?PositionLocked[\s\S]*?ReleaseCapture\(\)' 'The custom title bar must not initiate ordinary dragging while its monitor position is locked.'
Assert-SourceMatch $monitorForm '_selectionHighlighted[\s\S]*?new Pen\(EveUiPalette\.Accent, 2\.0f\)' 'The selected monitor must draw a cyan EVE accent frame.'
Assert-SourceMatch $monitorForm 'SelectionStateTimer_Tick[\s\S]*?WindowManagerMethods\.GetForegroundWindow\(\)' 'Monitor selection must observe foreground-window changes.'
Assert-SourceMatch $monitorForm 'IsForegroundRelatedTo\(foregroundWindow, CurrentThumbnailWindowHandle\.Handle\)' 'The selected frame must remain visible while the monitor target is active.'
Assert-SourceMatch $monitorForm 'ClearMonitorSelection\(\)' 'Monitor selection must be cleared when focus moves to an unrelated window.'
Assert-SourceDoesNotMatch $monitorForm '_chromeToolStripMenuItem' 'MonitorForm must not expose a window-edge toggle.'
Assert-SourceDoesNotMatch $monitorForm 'Menu_Chrome_click' 'MonitorForm must not retain the window-edge toggle handler.'
Assert-SourceMatch $monitorForm 'FormBorderStyle\s*=\s*FormBorderStyle\.None' 'MonitorForm must start without the Windows window edge.'
Assert-SourceDoesNotMatch $monitorForm 'DrawLine\(accent, 0, 0' 'MonitorForm title bar must not draw a top accent line.'
Assert-SourceMatch $monitorForm 'RemoveRightClickMenuImages' 'MonitorForm right-click menus must remove image content.'
Assert-SourceMatch $monitorForm 'var positionDropDown\s*=\s*new ToolStripDropDownMenu' 'The monitor position-lock submenu must be explicit so WinForms does not replace its custom renderer.'
Assert-SourceMatch $monitorForm 'dockToolStripMenuItem\.DropDown\s*=\s*positionDropDown' 'The monitor position-lock item must own the explicit green-dot submenu.'
Assert-SourceMatch $monitorForm 'positionDropDown[\s\S]*?ShowCheckMargin\s*=\s*true' 'The monitor position-lock submenu must keep a visible check margin while menu images are hidden.'
Assert-SourceMatch $monitorForm 'var positionDropDown\s*=\s*new ToolStripDropDownMenu[\s\S]*?Renderer\s*=\s*new Asztal\.Szótár\.EveGreenDotToolStripRenderer\(\)' 'The monitor position-lock submenu must use the dedicated green-dot status renderer.'
Assert-SourceMatch $nativeToolStripRenderer 'class EveGreenDotToolStripRenderer[\s\S]*?OnRenderItemCheck[\s\S]*?EveUiPalette\.StatusGreen[\s\S]*?FillEllipse' 'The position-lock status renderer must draw a green circle instead of the standard boxed check mark.'
Assert-SourceMatch $nativeToolStripRenderer 'class EveGreenDotToolStripRenderer[\s\S]*?OnRenderImageMargin[\s\S]*?EveUiPalette\.Panel[\s\S]*?FillRectangle' 'The green-dot renderer must blend its check margin into the menu panel instead of drawing a black square.'
Assert-SourceMatch $monitorForm '_form\.TopMost\s*=\s*true' 'MonitorForm must stay topmost in every fullscreen state.'
Assert-SourceDoesNotMatch $monitorForm '_form\.TopMost\s*=\s*!enabled' 'MonitorForm fullscreen must not disable topmost mode.'
Assert-SourceMatch $monitorForm 'new MonitorRegionForm\(this\)' 'MonitorForm must reopen the full region editor.'
Assert-SourceMatch $thumbnailPanel 'ReceiveMouseClicks' 'ThumbnailPanel must support monitor click activation.'
Assert-SourceMatch $thumbnailPanel 'e\.Button != MouseButtons\.Right' 'ThumbnailPanel must reserve right clicks for the monitor menu.'
Assert-SourceDoesNotMatch $monitorForm 'UseBitmapCapture' 'Monitor windows must use the original DWM thumbnail path.'
Assert-SourceMatch $monitorForm 'ShowPlaceholderLabel\s*=\s*false' 'Monitor windows must not restore the placeholder overlay after region selection.'
Assert-SourceMatch $monitorForm '_titleBar\.SendToBack\(\);' 'The custom title bar must reserve layout space before the fill-docked thumbnail panel.'
Assert-SourceDoesNotMatch $monitorForm '_titleBar\.BringToFront\(\);' 'The custom title bar must not overlap the fill-docked thumbnail panel.'
Assert-SourceMatch $thumbnailPanel 'public bool ShowPlaceholderLabel' 'ThumbnailPanel must let monitor windows suppress the placeholder overlay.'
Assert-SourceMatch $thumbnailPanel '_labelGlass\.Visible = _showPlaceholderLabel && !value' 'Region drawing state must preserve the placeholder visibility choice.'
Assert-SourceDoesNotMatch $thumbnailPanel 'UseBitmapCapture|PrintWindow|_bitmapCaptureTimer|PW_RENDERFULLCONTENT' 'ThumbnailPanel must not run the custom continuous bitmap capture path.'
Assert-SourceMatch $thumbnailPanel '_thumbnail\.Update\(GetDwmDestination\(target\), source, ThumbnailOpacity, true, true\)' 'ThumbnailPanel must render through the original DWM thumbnail path.'
Assert-SourceMatch $thumbnailPanel '_currentRegion = value;\s*_regionEnabled = \(value != null\);\s*UpdateThubmnail\(\);\s*Invalidate\(\);' 'Changing a monitor region must update and repaint the DWM thumbnail.'
Assert-SourceMatch $windowManagerMethods 'IsIconic' 'Window manager methods must expose minimized-state detection.'
Assert-SourceMatch $windowManagerMethods 'ShowWindowCommand' 'Window manager methods must expose the restore command.'
Assert-SourceMatch $windowManagerMethods 'Restore\s*=\s*9' 'The restore command must use the Windows SW_RESTORE value.'
Assert-SourceDoesNotMatch $windowManagerMethods 'ShowNoActivate|ShowMinNoActive' 'Window manager methods must not retain bitmap-capture-only window state commands.'
Assert-SourceMatch $storedMonitorLayout 'MonitorTitle' 'Saved monitor layouts must retain the monitor title.'
Assert-SourceMatch $storedMonitorLayoutArray 'MonitorTitle' 'Monitor layout XML must read and write the monitor title.'
Assert-SourceMatch $monitorForm 'layout\.MonitorTitle' 'Applying a saved layout must restore its monitor title.'
Assert-SourceMatch $monitorForm 'SetMonitorTitle\(' 'MonitorForm must centralize title updates for saved layouts and rename commands.'
Assert-SourceMatch $storedMonitorLayout 'public bool PositionLocked' 'Saved monitor layouts must retain the position lock state.'
Assert-SourceMatch $storedMonitorLayoutArray 'Boolean\.TryParse\(xPositionLocked\.Value, out positionLocked\)' 'Monitor layout XML must read an optional position lock state for backward compatibility.'
Assert-SourceMatch $storedMonitorLayoutArray 'WriteElementString\("PositionLocked", layout\.PositionLocked\.ToString\(\)\)' 'Monitor layout XML must write the position lock state.'
Assert-SourceMatch $monitorForm '_monitorTitle,\s*PositionLocked\)\)' 'Saving a monitor layout must include its current position lock state.'
Assert-SourceMatch $monitorForm 'PositionLocked = false;\s*Bounds = GetVisibleMonitorLayoutBounds\(layout\);[\s\S]*PositionLocked = layout\.PositionLocked;' 'Applying a monitor layout must move it while unlocked and then restore its saved lock state.'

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
