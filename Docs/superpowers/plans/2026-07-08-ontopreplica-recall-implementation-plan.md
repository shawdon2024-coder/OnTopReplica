# OnTopReplica Recall Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use `superpowers:subagent-driven-development` (recommended) or `superpowers:executing-plans` to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 把 OnTopReplica 从“单个克隆窗口”改成“一个常驻主控 UI + 多个独立监视窗口”，并补齐单实例、托盘、配置管理、语言收窄和 EVE ONLINE 风格第一版美化。

**Architecture:** `MainForm` 保留为主控窗体，只负责主 UI、托盘入口、设置入口、窗口选择入口和监视窗口列表管理；新增 `MonitorForm` 承载 DWM 缩略图、目标窗口、截图范围、右键菜单、位置锁定和左键激活目标程序。`WindowListMenuManager` 改为回调选择结果，不再直接修改 `MainForm` 的缩略图状态。

**Tech Stack:** C# WinForms，.NET Framework 4.7，旧式 `packages.config` NuGet 依赖，现有 `Windows-Forms-Aero 3.0.1`、DWM 缩略图、Win32 窗口 API、自带 `Settings.settings` 用户配置。

---

## 已确认基线

- 当前分支：`recall-v3.5.1`。
- 当前 HEAD：`4f73435 Merge branch 'release/v3.5.1'`，同时指向 tag `v3.5.1`。
- 软件名称必须继续保持 `OnTopReplica`。
- 不建立新工作树；后续执行也应直接在 `G:\Codex\OnTopReplica_recall` 内工作。
- 已有设计文档：`Docs/superpowers/specs/2026-07-08-ontopreplica-recall-design.md`。
- 当前项目是 C# WinForms 老项目，主工程为 `src\OnTopReplica\OnTopReplica.csproj`，目标框架为 `.NET Framework 4.7`。
- 依赖管理是 `src\OnTopReplica\packages.config`，当前只看到 `Windows-Forms-Aero 3.0.1`。
- 当前没有现成测试目录。静态检查和构建可以自动化；托盘、窗口激活、DWM 缩略图、多窗口互不影响、多显示器和 DPI 表现必须靠实机测试。

## 文件结构和职责

- `src\OnTopReplica\Program.cs`：启动入口、单实例守卫、主窗体生命周期、最终配置保存。
- `src\OnTopReplica\MainForm.cs`、`MainForm_Gui.cs`、`MainForm_MenuEvents.cs`、`MainForm_ChildForms.cs`、`MainForm.Designer.cs`、`MainForm.resx`：逐步转为主控 UI；保留设置侧边栏和托盘唤起逻辑；移出直接监视职责。
- `src\OnTopReplica\MonitorForm.cs`、`MonitorForm.Designer.cs`、`MonitorForm.resx`：新增监视窗体，拥有独立 `ThumbnailPanel`、目标 `WindowHandle`、`ThumbnailRegion`、右键菜单、缩放、锁定、点击激活目标程序和边框绘制。
- `src\OnTopReplica\WindowSelection.cs`：新增窗口选择结果对象，包含目标窗口和可选截图范围。
- `src\OnTopReplica\WindowListMenuManager.cs`：从“直接调用 `_owner.SetThumbnail`”改为“生成菜单并回传 `WindowSelection`”，同时过滤系统窗口并加入范围管理入口。
- `src\OnTopReplica\StoredRegion.cs`、`StoredRegionArray.cs`、`SidePanels\RegionPanel.cs`：继续复用截图范围配置；补齐改名、删除和管理入口。
- `src\OnTopReplica\StoredMonitorLayout.cs`、`StoredMonitorLayoutArray.cs`：新增位置和大小配置集合，仿照 `StoredRegionArray` 做 XML 序列化。
- `src\OnTopReplica\ProfileManagerForm.cs` 或 `src\OnTopReplica\SidePanels\ProfileManagerPanel.cs`：新增轻量管理 UI，用于截图范围、位置和大小配置的改名与删除。优先选 `Form`，因为它可从主控和监视窗口菜单共同打开。
- `src\OnTopReplica\NotificationIcon.cs`：托盘菜单精简为“显示界面、设置、退出”。
- `src\OnTopReplica\SidePanels\OptionsPanel.cs`：语言列表只保留 English 和 简体中文。
- `src\OnTopReplica\Properties\Settings.settings`、`Settings.Designer.cs`、`app.config`：新增 `SavedMonitorLayouts`，不改变旧的 `RestoreLastPosition`、`RestoreLastSize` 含义。
- `src\OnTopReplica\Strings.resx`、`Strings.zh.resx`、`Strings.zh-TW.resx`：新增主 UI、监视窗口、托盘和管理对话框文案。第一版只从设置 UI 隐藏其他语言资源，不物理删除非中英文 `.resx`。
- `src\OnTopReplica\OnTopReplica.csproj`：登记新增 C# 文件、窗体资源和资源依赖。
- `HANDOFF.md`：仓库当前没有该文件，提交前新增并记录实现状态、验证结果和遗留风险。
- `Docs/superpowers/specs/2026-07-08-ontopreplica-recall-change-record.md`：提交前新增，记录本轮实现原因、涉及文件、验证命令、测试结果和遗留风险。

## 阶段 1：工作区和文档基线准备

**目标：** 在改功能代码前确认基线、保留未跟踪设计资料，并准备执行记录位置。

**涉及文件：**
- 读取：`AGENTS.md`
- 读取：`Docs/superpowers/specs/2026-07-08-ontopreplica-recall-design.md`
- 读取：`src\OnTopReplica\OnTopReplica.csproj`
- 读取：`src\OnTopReplica\packages.config`
- 后续提交前新增：`HANDOFF.md`
- 后续提交前新增：`Docs/superpowers/specs/2026-07-08-ontopreplica-recall-change-record.md`

**建议修改点：**
- 不改功能代码。
- 开始执行时先运行只读命令确认分支、HEAD 和未跟踪文件：

```powershell
git status --short --branch
git log -1 --decorate --oneline
```

- 确认 `Docs` 是实际目录名，后续文档继续放在 `Docs/superpowers/...`，不要新增小写 `docs` 目录。
- 确认 `OnTopReplica修改要素.docx` 是否需要纳入最终提交；如果总控未确认，提交前只记录为未跟踪资料，不主动 `git add`。

**验证方法：**
- `git status --short --branch` 显示仍在 `recall-v3.5.1`。
- `rg --files Docs\superpowers` 能看到设计文档和本计划。

**验收标准：**
- 后续执行者清楚当前基线和未跟踪文件来源。
- 没有新工作树。
- 没有功能代码改动。

**是否需要新执行对话：** 不需要。这个阶段适合作为任何执行对话的开场检查。

## 阶段 2：单实例和托盘/退出生命周期

**目标：** 保证只运行一个 OnTopReplica 进程，并统一“隐藏到托盘”和“真正退出”的语义。

**涉及文件：**
- 修改：`src\OnTopReplica\Program.cs`
- 修改：`src\OnTopReplica\MainForm.cs`
- 修改：`src\OnTopReplica\MainForm_Gui.cs`
- 修改：`src\OnTopReplica\MainForm_MenuEvents.cs`
- 修改：`src\OnTopReplica\NotificationIcon.cs`
- 修改：`src\OnTopReplica\Strings.resx`
- 修改：`src\OnTopReplica\Strings.zh.resx`
- 修改：`src\OnTopReplica\Strings.zh-TW.resx`

**建议修改点：**
- 在 `Program.Main` 早期创建命名 `Mutex`。`Mutex` 是 Windows 的互斥锁，通俗说就是用一个系统级名字判断程序是否已经开过。
- 建议命名为 `OnTopReplica.SingleInstance` 或包含程序集 GUID 的稳定名字，避免和其他程序冲突。
- 如果 `createdNew == false`，当前进程立即退出。第二次启动唤起已有主 UI 可以作为同阶段第二步做；如果总控希望降低风险，先只实现“不多开”。
- 给 `MainForm` 增加退出意图字段，例如 `_isApplicationExitRequested`。关闭按钮触发时如果不是退出意图，就 `Hide()` 到托盘并取消关闭。
- 新增公开方法：

```csharp
public void ShowMainInterface();
public void ShowSettingsPanel();
public void RequestApplicationExit();
```

- `ShowMainInterface` 负责 `Show()`、`WindowState = FormWindowState.Normal`、`Activate()`，并调用平台恢复方法。
- `ShowSettingsPanel` 先显示主界面，再 `SetSidePanel(new OptionsPanel())`。
- `RequestApplicationExit` 设置退出意图，关闭所有监视窗口，保存必要配置，再调用 `Close()` 或 `Application.Exit()`。
- `NotificationIcon` 只保留三个菜单项：`显示界面`、`设置`、`退出`。删除旧的 `窗口` 和 `重置` 托盘入口。
- 保留双击托盘图标显示主界面的行为。

**验证方法：**
- 静态检查：搜索 `NotificationIcon.cs`，确认托盘菜单只创建三个 `ToolStripMenuItem`。
- 构建验证：

```powershell
nuget restore src\OnTopReplica.sln
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 启动 `src\OnTopReplica\bin\Release\OnTopReplica.exe`。
  - 再启动同一个 exe，确认没有第二个常驻进程。
  - 点击主 UI 关闭按钮，确认程序仍在托盘且进程未退出。
  - 托盘右键只显示“显示界面、设置、退出”。
  - 托盘“退出”能真正结束进程。

**验收标准：**
- 进程只能常驻一个。
- 主 UI 关闭按钮只隐藏，不退出。
- 托盘退出路径能释放 `NotifyIcon`，没有残留托盘图标。
- 旧托盘“窗口”和“重置”入口不再出现。

**是否需要新执行对话：** 建议需要。这个阶段涉及生命周期，适合独立实现和实机验证。

## 阶段 3：主控 MainForm 与多 MonitorForm 架构拆分

**目标：** 让 `MainForm` 成为常驻主控 UI，让新增 `MonitorForm` 承载真正的监视窗口；支持单进程内创建多个监视窗口。

**涉及文件：**
- 新增：`src\OnTopReplica\MonitorForm.cs`
- 新增：`src\OnTopReplica\MonitorForm.Designer.cs`
- 新增：`src\OnTopReplica\MonitorForm.resx`
- 修改：`src\OnTopReplica\MainForm.cs`
- 修改：`src\OnTopReplica\MainForm_Features.cs`
- 修改：`src\OnTopReplica\MainForm_MenuEvents.cs`
- 修改：`src\OnTopReplica\MainForm_ChildForms.cs`
- 修改：`src\OnTopReplica\MainForm.Designer.cs`
- 修改：`src\OnTopReplica\MainForm.resx`
- 修改：`src\OnTopReplica\Program.cs`
- 修改：`src\OnTopReplica\OnTopReplica.csproj`

**建议修改点：**
- `MonitorForm` 先继承 `AspectRatioForm`，最大化复用 `MainForm` 现有缩略图能力、比例控制和平台处理。
- 先把当前 `MainForm` 中和监视强相关的字段、方法迁到 `MonitorForm`：`_thumbnailPanel`、`SetThumbnail`、`UnsetThumbnail`、`SelectedThumbnailRegion`、`FitToThumbnail`、`ClickForwardingEnabled`、`ClickThroughEnabled`、`IsChromeVisible`、`PositionLock`、`RefreshScreenLock`、`Thumbnail_CloneClick`。
- `MainForm` 保留 `MessagePumpManager` 和设置侧边栏时要谨慎：热键和平台消息如果只对主窗体有效，先不要让多个 `MonitorForm` 共享同一个消息泵；监视窗口需要的消息处理可以后续按实际编译错误拆分。
- `MainForm` 新增集合管理监视窗体：

```csharp
readonly List<MonitorForm> _monitorForms = new List<MonitorForm>();

private void CreateMonitorForm(WindowSelection selection) {
    var form = new MonitorForm(selection);
    form.FormClosed += MonitorForm_Closed;
    _monitorForms.Add(form);
    form.Show(this);
}
```

- `MonitorForm_Closed` 从集合移除已关闭的监视窗体，避免保留无效对象。
- 启动参数如果指定了恢复上次窗口或命令行克隆目标，改为由 `MainForm` 创建一个 `MonitorForm`，不要让主 UI 自己进入监视模式。
- 主 UI 保留新增监视窗口按钮、设置按钮、最小化按钮、关闭按钮、退出按钮。第一版可以使用 WinForms 普通按钮和深色背景，不在本阶段做完整美化。
- `OnTopReplica.csproj` 添加 `MonitorForm` 三个文件的 `Compile` 和 `EmbeddedResource` 项。

**验证方法：**
- 静态检查：
  - `rg "class MonitorForm" src\OnTopReplica`
  - `rg "new MonitorForm|_monitorForms" src\OnTopReplica`
  - `rg "Application.Run" src\OnTopReplica\Program.cs`
- 构建验证：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 启动后显示主 UI，软件名仍为 `OnTopReplica`。
  - 连续新增 2 个以上监视窗口。
  - 主 UI 不消失，不被替换为缩略图窗口。
  - 每个监视窗口关闭后不影响其他监视窗口和主 UI。

**验收标准：**
- `MainForm` 不再直接承载 DWM 缩略图作为主用途。
- 每个 `MonitorForm` 有独立 `ThumbnailPanel`。
- 多个监视窗口互不覆盖目标窗口、截图范围、大小和位置。
- 关闭某个监视窗口不退出程序。

**是否需要新执行对话：** 建议需要。这个阶段风险最高，最好单独执行并在构建通过后实机检查。

## 阶段 4：窗口选择菜单回调化与过滤

**目标：** 让窗口选择菜单只负责选择，选择结果回传给主控或监视窗口；同时过滤不该显示的系统窗口。

**涉及文件：**
- 新增：`src\OnTopReplica\WindowSelection.cs`
- 修改：`src\OnTopReplica\WindowListMenuManager.cs`
- 修改：`src\OnTopReplica\MainForm.cs`
- 修改：`src\OnTopReplica\MonitorForm.cs`
- 修改：`src\OnTopReplica\WindowSeekers\TaskWindowSeeker.cs` 或只在 `WindowListMenuManager.cs` 局部过滤
- 修改：`src\OnTopReplica\Strings.resx`
- 修改：`src\OnTopReplica\Strings.zh.resx`
- 修改：`src\OnTopReplica\Strings.zh-TW.resx`
- 修改：`src\OnTopReplica\OnTopReplica.csproj`

**建议修改点：**
- 新增选择结果类：

```csharp
class WindowSelection {
    public WindowSelection(WindowHandle window, ThumbnailRegion region) {
        Window = window;
        Region = region;
    }

    public WindowHandle Window { get; private set; }
    public ThumbnailRegion Region { get; private set; }
}
```

- `WindowListMenuManager` 构造函数改为接收 `Action<WindowSelection>` 或暴露事件 `SelectionMade`。推荐事件，便于多个调用方解绑。
- `MenuWindowClickHandler` 不再调用 `_owner.SetThumbnail`，改为触发 `SelectionMade(new WindowSelection(handle, null))`。
- `MenuRegionWindowClickHandler` 触发 `SelectionMade(new WindowSelection(tuple.Item1, tuple.Item2.Region))`。
- “None” 在主控新增监视窗口场景没有意义，主控菜单可隐藏或禁用；如果监视窗口未来支持换目标，“None” 可以用于清空当前监视。
- 过滤规则建议放在 `WindowListMenuManager`，便于只影响这个菜单：
  - 标题为空的窗口不显示。
  - 标题为 `设置`、`Settings` 的窗口不显示。
  - 标题包含 `Windows 输入体验` 或 `Windows Input Experience` 的窗口不显示。
  - 当前 OnTopReplica 主 UI 和已有 `MonitorForm` 不显示。
  - 保留设计文档要求的普通应用窗口。
- 主 UI 的“新增监视窗口”按钮打开 `menuWindows`，选中后创建 `MonitorForm`。
- 删除主 UI 和监视窗口右键菜单中的“切换至窗口”入口；相关 handler 可以保留到确认无引用后再删，避免 Designer 事件残留导致编译失败。

**验证方法：**
- 静态检查：

```powershell
rg "SetThumbnail\(" src\OnTopReplica\WindowListMenuManager.cs
rg "switchToWindowToolStripMenuItem" src\OnTopReplica
```

- 第一条期望无输出；第二条只允许出现在清理过程中尚未提交的 Designer 声明里，最终应无菜单展示路径。
- 构建验证：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 打开新增监视窗口菜单，确认“设置”和“Windows 输入体验”不出现。
  - 从菜单选择目标窗口后创建新的监视窗口。
  - 选择已保存截图范围后，新监视窗口显示该范围。
  - 主 UI 和监视窗口右键菜单没有“切换至窗口”。

**验收标准：**
- `WindowListMenuManager` 不再直接写回 `MainForm`。
- 选择菜单可被 `MainForm` 和未来的 `MonitorForm` 复用。
- 系统窗口过滤符合设计文档。
- 删除“切换至窗口”后无编译错误、无残留菜单项。

**是否需要新执行对话：** 建议需要。这个阶段和阶段 3 紧密相关，可在同一执行对话中完成，但需要独立验证。

## 阶段 5：截图范围配置管理

**目标：** 继续复用 `SavedRegions`，新增“管理监视范围配置文件”入口，支持范围配置改名和删除。

**涉及文件：**
- 修改：`src\OnTopReplica\StoredRegion.cs`
- 修改：`src\OnTopReplica\StoredRegionArray.cs`
- 修改：`src\OnTopReplica\SidePanels\RegionPanel.cs`
- 修改：`src\OnTopReplica\SidePanels\RegionPanel.Designer.cs`
- 修改：`src\OnTopReplica\WindowListMenuManager.cs`
- 新增或修改：`src\OnTopReplica\ProfileManagerForm.cs`
- 修改：`src\OnTopReplica\Strings.resx`
- 修改：`src\OnTopReplica\Strings.zh.resx`
- 修改：`src\OnTopReplica\Strings.zh-TW.resx`
- 修改：`src\OnTopReplica\OnTopReplica.csproj`

**建议修改点：**
- 不改 `SavedRegions` 的配置格式，避免破坏用户已有 XML。
- `RegionPanel` 当前已有保存和删除，但删除后未立即 `Settings.Default.Save()`；管理入口执行改名、删除后必须保存。
- `StoredRegion.Name` 已有 setter，可直接改名。改名前检查同名：

```csharp
bool RegionNameExists(string name) {
    return Settings.Default.SavedRegions != null &&
        Settings.Default.SavedRegions.Any(r => string.Equals(r.Name, name, StringComparison.CurrentCultureIgnoreCase));
}
```

- 如果项目不使用 LINQ，就用普通 `foreach`，避免为了小功能引入不必要风格变化。
- `WindowListMenuManager.PopulateRegionsDropdown` 在已保存范围列表下方追加分隔线和“管理监视范围配置文件”。
- 管理 UI 使用一个列表、改名按钮、删除按钮、关闭按钮即可；删除前用现有 `TaskDialog` 或 WinForms `MessageBox` 二次确认。
- 改名和删除后刷新菜单：最简单做法是菜单每次 `Opening` 时重新从 `Settings.Default.SavedRegions` 读取。

**验证方法：**
- 静态检查：

```powershell
rg "SavedRegions" src\OnTopReplica
rg "Manage" src\OnTopReplica\Strings.resx src\OnTopReplica\Strings.zh.resx
```

- 构建验证：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 保存一个截图范围配置。
  - 重新打开窗口选择菜单，确认配置显示在目标窗口次级菜单中。
  - 打开“管理监视范围配置文件”，改名后确认菜单显示新名称。
  - 删除该配置后确认菜单不再显示。
  - 退出并重启，确认改名和删除结果仍然生效。

**验收标准：**
- 用户已有 `SavedRegions` 可读。
- 范围配置可改名、可删除、可持久保存。
- 管理入口位于已保存范围下方。
- 没有新增外部依赖。

**是否需要新执行对话：** 可以和阶段 6 同一执行对话完成，但建议在阶段 3、4 稳定后再做。

## 阶段 6：位置和大小配置持久化

**目标：** 新增多个命名位置/大小配置，供监视窗口保存和恢复；不复用旧的单份 `RestoreLastPosition`、`RestoreLastSize`。

**涉及文件：**
- 新增：`src\OnTopReplica\StoredMonitorLayout.cs`
- 新增：`src\OnTopReplica\StoredMonitorLayoutArray.cs`
- 修改：`src\OnTopReplica\Properties\Settings.settings`
- 修改：`src\OnTopReplica\Properties\Settings.Designer.cs`
- 修改：`src\OnTopReplica\app.config`
- 修改：`src\OnTopReplica\MonitorForm.cs`
- 修改：`src\OnTopReplica\MainForm_MenuEvents.cs` 或 `MonitorForm` 自己的菜单事件文件
- 新增或修改：`src\OnTopReplica\ProfileManagerForm.cs`
- 修改：`src\OnTopReplica\Strings.resx`
- 修改：`src\OnTopReplica\Strings.zh.resx`
- 修改：`src\OnTopReplica\Strings.zh-TW.resx`
- 修改：`src\OnTopReplica\OnTopReplica.csproj`

**建议修改点：**
- 新增类结构：

```csharp
public class StoredMonitorLayout {
    public StoredMonitorLayout() {
    }

    public StoredMonitorLayout(string name, Rectangle bounds, string screenDeviceName) {
        Name = name;
        Bounds = bounds;
        ScreenDeviceName = screenDeviceName;
    }

    public string Name { get; set; }
    public Rectangle Bounds { get; set; }
    public string ScreenDeviceName { get; set; }
}
```

- `StoredMonitorLayoutArray` 仿照 `StoredRegionArray` 实现 `IXmlSerializable`，XML 写出 `StoredMonitorLayout name="..." screen="..."`，内部写 `Rectangle` 的 `X`、`Y`、`Width`、`Height`。
- `Settings.settings` 新增：

```xml
<Setting Name="SavedMonitorLayouts" Type="OnTopReplica.StoredMonitorLayoutArray" Scope="User">
  <Value Profile="(Default)" />
</Setting>
```

- `Settings.Designer.cs` 可由 Visual Studio 设置设计器生成；如果手工修改，必须保持现有自动生成风格。
- 保存当前布局时使用 `MonitorForm.Bounds` 或经过确认的可恢复矩形。监视窗口如果无边框，应明确保存实际窗口外框大小。
- 恢复布局时做可见区域修正：
  - 找到 `ScreenDeviceName` 对应屏幕。
  - 如果屏幕不存在，使用 `Screen.PrimaryScreen.WorkingArea`。
  - 如果保存的 `Bounds` 完全不在任一工作区内，把位置钳制到当前工作区。
- 右键菜单“记录最后的位置和大小”改为“保存当前位置和大小配置”，点击后输入名称并保存。
- 在保存入口下方列出已有布局配置；点击某个配置应用到当前 `MonitorForm`。
- 已保存布局下方增加“管理位置和大小配置文件”，支持改名和删除。

**验证方法：**
- 静态检查：

```powershell
rg "SavedMonitorLayouts|StoredMonitorLayout" src\OnTopReplica
rg "RestoreLastPosition|RestoreLastSize" src\OnTopReplica
```

- 第二条用于确认旧字段仍只承担旧语义，没有被塞入多配置逻辑。
- 构建验证：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 创建监视窗口，调整到明显位置和大小。
  - 保存一个位置/大小配置。
  - 移动窗口后应用该配置，确认位置和大小恢复。
  - 改名配置后菜单显示新名称。
  - 删除配置后菜单不再显示。
  - 重启程序后配置仍可读。
  - 多显示器保存后拔掉副屏，确认窗口不会恢复到屏幕外。

**验收标准：**
- 支持多个命名位置/大小配置。
- 配置可以保存、应用、改名、删除。
- 屏幕不存在或越界时窗口被拉回可见区域。
- 旧的 `RestoreLastPosition`、`RestoreLastSize` 行为不被破坏。

**是否需要新执行对话：** 建议需要。配置序列化和多显示器恢复容易出边界问题，适合独立实现。

## 阶段 7：监视窗口菜单精简与左键激活目标程序

**目标：** 监视窗口菜单保留原有未删除功能，删除“切换至窗口”，精简“锁定位置”，并让普通左键点击监视窗口时激活目标程序。

**涉及文件：**
- 修改：`src\OnTopReplica\MonitorForm.cs`
- 修改：`src\OnTopReplica\MonitorForm.Designer.cs`
- 修改：`src\OnTopReplica\MainForm_MenuEvents.cs` 中迁移后的对应逻辑
- 修改：`src\OnTopReplica\MainForm.Designer.cs` 中迁移后的菜单定义
- 修改：`src\OnTopReplica\Win32Helper.cs` 或直接使用现有 `Native.WindowManagerMethods`
- 修改：`src\OnTopReplica\Strings.resx`
- 修改：`src\OnTopReplica\Strings.zh.resx`
- 修改：`src\OnTopReplica\Strings.zh-TW.resx`

**建议修改点：**
- 监视窗口右键菜单保留：窗口选择或范围、区域选择、透明度、缩放、锁定位置、隐藏、设置相关的必要项。已明确删除的“切换至窗口”必须移除。
- “锁定位置”只保留两项：
  - 打开：锁定当前监视窗口位置。
  - 关闭：解除锁定。
- 删除旧的 `TopLeft`、`TopRight`、`Center`、`BottomLeft`、`BottomRight` 入口在监视窗口菜单中的展示。旧 `ScreenPosition` 类型可以保留给启动参数或旧逻辑，避免扩大改动范围。
- 左键点击监视窗口时：
  - 如果 `ClickForwardingEnabled` 为 `false`，调用 `SetForegroundWindow(CurrentThumbnailWindowHandle.Handle)`。
  - 如果 `ClickForwardingEnabled` 为 `true`，保留旧的点击转发，再确保目标窗口获得前台。
- 对标题栏拖拽区域的左键按下不应立即激活目标程序，否则拖动监视窗口会误切目标。实现时把“拖拽条区域”和“缩略图内容区域”分开处理。

**验证方法：**
- 静态检查：

```powershell
rg "Menu_Switch_click|switchToWindowToolStripMenuItem" src\OnTopReplica
rg "Menu_Position_TopLeft|Menu_Position_TopRight|Menu_Position_Center|Menu_Position_Bottom" src\OnTopReplica
```

- 构建验证：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 监视窗口右键菜单没有“切换至窗口”。
  - “锁定位置”只有“打开”和“关闭”。
  - 左键点击监视窗口内容区域，被监视程序获得前台。
  - 拖动监视窗口标题栏时窗口移动，不误触发目标窗口激活。
  - 开启点击转发后，点击行为仍符合旧功能，并尽量让目标程序获得前台。

**验收标准：**
- 菜单精简符合需求。
- 左键激活目标程序可用。
- 点击转发和拖拽移动没有明显冲突。

**是否需要新执行对话：** 可以和阶段 3 同一执行对话完成初版，但建议在阶段 3 架构稳定后单独回修。

## 阶段 8：语言只保留中文/英文

**目标：** 设置界面的语言选择只显示 English 和 简体中文；不物理删除其他语言资源文件。

**涉及文件：**
- 修改：`src\OnTopReplica\SidePanels\OptionsPanel.cs`
- 修改：`src\OnTopReplica\Strings.resx`
- 修改：`src\OnTopReplica\Strings.zh.resx`
- 修改：`src\OnTopReplica\Strings.zh-TW.resx`

**建议修改点：**
- 将 `_languageList` 收窄为：

```csharp
CultureWrapper[] _languageList = {
    new CultureWrapper("English", new CultureInfo("en-US"), Resources.flag_usa),
    new CultureWrapper("简体中文", new CultureInfo("zh-CN"), Resources.flag_china),
};
```

- 不删除 `Strings.cs.resx`、`Strings.da.resx`、`Strings.de.resx` 等文件，避免资源清理引入编译风险。
- 如果当前用户配置里保存的是其他语言，打开设置时选中项可能为 `-1`。建议在 `PopulateLanguageComboBox` 中遇到未列出的当前语言时默认选中中文或英文，并写回 `Settings.Default.Language`。默认选 English 风险更低，因为基准资源是英文；如果总控希望中文优先，可默认简体中文。

**验证方法：**
- 静态检查：

```powershell
rg "new CultureWrapper" src\OnTopReplica\SidePanels\OptionsPanel.cs
```

- 构建验证：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 打开设置，语言列表只显示 English 和 简体中文。
  - 切换语言后重启，界面语言生效。
  - 旧配置为其他语言时，设置界面不崩溃。

**验收标准：**
- 设置 UI 只提供中文和英文。
- 不删除非中英文资源文件。
- 旧语言配置不会导致空选中或异常。

**是否需要新执行对话：** 不需要。这个阶段改动小，可和阶段 10 或阶段 12 一起做。

## 阶段 9：EVE ONLINE 风格 UI 美化

**目标：** 在不引入新 UI 框架的前提下，给主 UI 和监视窗口做第一版 EVE ONLINE 方向的深色、细边框、蓝青色高亮和紧凑标题栏。

**涉及文件：**
- 修改：`src\OnTopReplica\MainForm.Designer.cs`
- 修改：`src\OnTopReplica\MainForm.cs`
- 修改：`src\OnTopReplica\MainForm_Gui.cs`
- 修改：`src\OnTopReplica\MonitorForm.cs`
- 修改：`src\OnTopReplica\MonitorForm.Designer.cs`
- 修改：`src\OnTopReplica\NativeToolStripRenderer.cs`
- 可选新增：`src\OnTopReplica\EveStyleColors.cs`
- 修改：`src\OnTopReplica\OnTopReplica.csproj`

**建议修改点：**
- 不新增 WPF、WinUI、第三方皮肤库。
- 可新增 `EveStyleColors` 保存少量颜色常量：

```csharp
static class EveStyleColors {
    public static readonly Color Background = Color.FromArgb(18, 24, 31);
    public static readonly Color Panel = Color.FromArgb(27, 36, 46);
    public static readonly Color Accent = Color.FromArgb(68, 190, 210);
    public static readonly Color Border = Color.FromArgb(74, 92, 110);
    public static readonly Color Text = Color.FromArgb(230, 238, 242);
}
```

- 主 UI：
  - 顶部显示 `OnTopReplica` 和版本号。
  - 放置“新增监视窗口”“设置”“最小化”“关闭”“退出”按钮。
  - 背景深色，按钮紧凑，文字可读。
- 监视窗口：
  - `FormBorderStyle.None`。
  - 顶部添加小高度拖拽条，不显示文字。
  - 外层绘制边框。多个窗口可以用固定色差或按创建序号取不同边框色。
  - 保留调整大小能力。无边框后可通过 `WndProc` 的 `WM_NCHITTEST` 返回边缘命中值来实现。
- 菜单使用现有 `NativeToolStripRenderer` 扩展颜色即可，避免重写菜单系统。
- 先保证功能清楚，不追求复杂贴图、动效或仿游戏级视觉。

**验证方法：**
- 静态检查：

```powershell
rg "EveStyleColors|FormBorderStyle.None|WM_NCHITTEST" src\OnTopReplica
```

- 构建验证：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 实机测试：
  - 主 UI 首屏能看出 OnTopReplica 名称和版本。
  - 监视窗口标题栏无文字，可拖动。
  - 监视窗口边框可见，方便区分和调整大小。
  - 125%、150% DPI 下按钮、菜单、标题栏不重叠、不裁剪文字。
  - 深色和浅色系统主题下文字仍可读。

**验收标准：**
- UI 具备第一版 EVE ONLINE 方向视觉，但仍是稳定 WinForms 实现。
- 无新增大型依赖。
- 监视窗口无边框后仍能拖动和调整大小。

**是否需要新执行对话：** 建议需要。视觉改动容易影响可用性，最好在核心功能稳定后单独做。

## 阶段 10：构建验证

**目标：** 用当前机器可用工具确认项目能还原依赖并编译；缺工具时记录为环境阻塞，不误判为代码失败。

**涉及文件：**
- 读取：`src\OnTopReplica.sln`
- 读取：`src\OnTopReplica\packages.config`
- 读取：`src\OnTopReplica\OnTopReplica.csproj`
- 不修改功能代码

**建议修改点：**
- 不为通过构建新增依赖。
- 如果缺 `nuget`，优先查找 Visual Studio 自带 NuGet 或仓库本地工具；仍缺失时记录环境阻塞。
- 如果缺 `msbuild`，查找 Visual Studio Build Tools 的 `MSBuild.exe`；仍缺失时记录环境阻塞。

**验证方法：**
- 工具探测：

```powershell
Get-Command nuget
Get-Command msbuild
```

- 依赖还原：

```powershell
nuget restore src\OnTopReplica.sln
```

- Release 构建：

```powershell
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

- 空白检查：

```powershell
git diff --check
```

**验收标准：**
- 工具齐全时，Release 构建成功。
- 如果工具缺失，最终记录具体缺哪个命令和探测结果。
- `git diff --check` 无输出。

**是否需要新执行对话：** 不需要。每个功能阶段结束都应运行本阶段能运行的验证。

## 阶段 11：实机测试和回修

**目标：** 用真实 Windows 桌面验证自动化构建无法覆盖的行为，并按 AGENTS 规则先确认原因和方案，再做测试阶段回修。

**涉及文件：**
- 按发现问题定位到对应源码文件。
- 测试阶段如需修改，先把原因和方案发给总控或用户确认，再改。

**建议修改点：**
- 实机测试前先固定测试样本：
  - 目标窗口 A：记事本或浏览器。
  - 目标窗口 B：资源管理器或另一个普通 WinForms/Win32 窗口。
  - 截图范围：保存一个明显小区域，便于肉眼确认。
- 按清单执行：
  - 启动后显示主 UI，名称仍为 `OnTopReplica`。
  - 主 UI 关闭按钮隐藏到托盘。
  - 主 UI 退出按钮关闭所有监视窗口并退出。
  - 托盘菜单只有“显示界面、设置、退出”。
  - 连续新增 2 个以上监视窗口。
  - 每个监视窗口可显示不同目标或不同区域。
  - 左键点击监视窗口内容区域可激活目标程序。
  - 监视窗口右键菜单无“切换至窗口”。
  - 主 UI 新增监视窗口菜单里的“锁定位置”不可用或不显示。
  - 监视窗口“锁定位置”只有“打开”和“关闭”。
  - 范围配置可保存、显示、改名、删除、重启后仍正确。
  - 位置/大小配置可保存、应用、改名、删除、重启后仍正确。
  - 设置语言只显示中文和英文。
  - “设置”和“Windows 输入体验”不在窗口选择列表。
  - 125%、150% DPI 下无明显裁剪或重叠。
  - 多显示器保存位置后拔掉副屏，窗口不跑到屏幕外。
- 回修原则：
  - 编译错误可直接修。
  - 实机测试发现的行为偏差，先说明原因、涉及文件和拟修改点，获得同意后再改。

**验证方法：**
- 人工记录每项测试结果。
- 对每个失败项记录：步骤、预期、实际、截图或文字描述、对应文件、拟修方案。
- 每次回修后运行：

```powershell
git diff --check
msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"
```

**验收标准：**
- 所有核心功能实机通过。
- 未通过项有明确原因、风险和下一步处理意见。
- 测试阶段回修遵守“先确认原因与方案，再改”的仓库规则。

**是否需要新执行对话：** 建议需要。实机测试和回修最好由总控协调，避免在无人确认时改动测试阶段代码。

## 阶段 12：提交前 HANDOFF.md 与 change-record 文档同步

**目标：** 在准备 commit 前同步交接文档和改动记录，满足仓库规则；本计划所在对话不执行 commit。

**涉及文件：**
- 新增或修改：`HANDOFF.md`
- 新增：`Docs/superpowers/specs/2026-07-08-ontopreplica-recall-change-record.md`
- 修改：`Docs/superpowers/specs/2026-07-08-ontopreplica-recall-design.md`，仅当设计决策发生变化时修改
- 修改：`Docs/superpowers/plans/2026-07-08-ontopreplica-recall-implementation-plan.md`，仅当实施计划需要修订时修改

**建议修改点：**
- `HANDOFF.md` 建议包含：
  - 当前分支和基线 commit。
  - 已完成阶段。
  - 构建命令和结果。
  - 实机测试清单和结果。
  - 未解决风险。
  - 下一位执行者注意事项。
- `change-record` 建议包含：
  - 改动原因。
  - 涉及文件。
  - 关键实现说明。
  - 验证命令。
  - 构建和实机测试结果。
  - 遗留风险。
- 提交前命令：

```powershell
git status --short --branch
git diff --check
git diff --stat
```

- 获得总控或用户明确提交许可后再执行：

```powershell
git add AGENTS.md Docs\superpowers\specs\2026-07-08-ontopreplica-recall-design.md Docs\superpowers\plans\2026-07-08-ontopreplica-recall-implementation-plan.md HANDOFF.md Docs\superpowers\specs\2026-07-08-ontopreplica-recall-change-record.md src\OnTopReplica
git commit -m "feat: add multi-monitor recall workflow"
```

- `OnTopReplica修改要素.docx` 是否纳入提交需要总控确认；未确认前不要加入 `git add`。

**验证方法：**
- `git diff --check` 无输出。
- `git status --short --branch` 中应能看出代码、交接文档和 change-record 都已纳入待提交范围。
- 如果已提交，最终回复要包含 commit hash、改动文件、交接文档位置、change-record 位置、验证结果。

**验收标准：**
- 提交前文档与代码状态一致。
- 没有遗漏 `HANDOFF.md` 和 change-record。
- 没有把未确认的需求附件误提交。

**是否需要新执行对话：** 建议由完成实现和验证的执行对话处理；如果总控希望独立复核，也可以新开提交准备对话。

## 总体验证矩阵

| 验证项 | 可自动化 | 命令或方法 | 必须实机 |
| --- | --- | --- | --- |
| 分支和工作树 | 是 | `git status --short --branch` | 否 |
| 空白错误 | 是 | `git diff --check` | 否 |
| 依赖还原 | 是 | `nuget restore src\OnTopReplica.sln` | 否 |
| 编译 | 是 | `msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"` | 否 |
| 单实例 | 部分 | 进程列表可辅助确认 | 是 |
| 托盘菜单 | 否 | 人工右键托盘 | 是 |
| DWM 缩略图 | 否 | 人工选择窗口观察 | 是 |
| 多监视窗口互不影响 | 否 | 人工创建多个窗口观察 | 是 |
| 左键激活目标程序 | 否 | 人工点击确认前台窗口 | 是 |
| 点击转发兼容 | 否 | 开启功能后人工点击 | 是 |
| 截图范围配置管理 | 部分 | 设置文件可辅助确认 | 是 |
| 位置和大小配置管理 | 部分 | 设置文件可辅助确认 | 是 |
| 多显示器越界恢复 | 否 | 拔插副屏或模拟显示器变化 | 是 |
| DPI 和视觉裁剪 | 否 | 125%、150% 缩放人工观察 | 是 |

## 总控待确认

1. 单实例第二次启动是否必须唤起已有主 UI。推荐第一步先保证“不多开”，第二步再做唤起。
2. 左键点击监视窗口激活目标程序与旧“点击转发”同时开启时，是否接受“先转发点击，再尽量激活目标窗口”的规则。
3. “锁定位置”的新语义是否确认改为“打开 = 锁定当前监视窗口位置，关闭 = 解除锁定”，不再提供左上、右上、居中、左下、右下锚点。
4. 语言默认值在旧配置为非中英文时应回落到 English 还是 简体中文。推荐 English，因为基准资源是默认英文。
5. `OnTopReplica修改要素.docx` 是否要纳入版本控制。推荐先不提交附件，只提交 `AGENTS.md`、设计文档、计划、代码和交接记录。
6. EVE ONLINE 风格第一版是否只做深色、细边框、蓝青色高亮和紧凑标题栏。推荐不引入贴图包和新 UI 依赖。
7. `HANDOFF.md` 是新增在仓库根目录，还是总控希望放在 `Docs` 下。按当前 AGENTS 规则推荐根目录 `HANDOFF.md`。

## 执行顺序建议

1. 阶段 1：基线准备。
2. 阶段 2：单实例和托盘生命周期。
3. 阶段 3：`MainForm` 与 `MonitorForm` 架构拆分。
4. 阶段 4：窗口选择菜单回调化与过滤。
5. 阶段 10：构建验证。
6. 阶段 11：第一轮实机测试，只测架构和生命周期。
7. 阶段 5：截图范围配置管理。
8. 阶段 6：位置和大小配置持久化。
9. 阶段 7：监视窗口菜单精简与左键激活目标程序。
10. 阶段 8：语言只保留中文/英文。
11. 阶段 9：EVE ONLINE 风格 UI 美化。
12. 阶段 10：最终构建验证。
13. 阶段 11：最终实机测试和经确认的回修。
14. 阶段 12：提交前文档同步和提交准备。

## 本计划自检清单

- 已覆盖设计文档中的单实例、多监视窗口、主 UI、托盘菜单、窗口选择过滤、截图范围管理、位置大小配置、监视窗口菜单、语言收窄、EVE ONLINE 风格、构建验证、实机测试和提交前文档同步。
- 已明确老式 WinForms 项目没有现成测试目录，不能用单元测试替代实机测试。
- 每个阶段都写明目标、涉及文件、建议修改点、验证方法、验收标准、是否需要新执行对话。
- 未要求建立新工作树。
- 未要求改软件名称，继续使用 `OnTopReplica`。
