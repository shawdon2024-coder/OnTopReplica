# OnTopReplica Recall Design

日期：2026-07-08

范围：阶段 0 和阶段 1 设计文档。本文只记录需求、源码现状和推荐方案，不包含功能代码实现。软件名称继续保持 `OnTopReplica`。

## 阶段 0 现状确认

- 当前分支：`recall-v3.5.1`。
- 当前 HEAD：`4f7343576afc654f4825d96aaf12ce7c39963132`，`git log -1 --decorate --oneline` 显示为 `4f73435 (HEAD -> recall-v3.5.1, tag: v3.5.1) Merge branch 'release/v3.5.1'`。
- 当前未跟踪文件：`AGENTS.md`、`OnTopReplica修改要素.docx`。
- `G:\OnTopReplica修改要素.docx` 当前不存在；仓库根目录存在同名附件 `G:\Codex\OnTopReplica_recall\OnTopReplica修改要素.docx`，本设计按仓库内同名文件提取需求。
- `AGENTS.md` 是项目级工作规则文件，建议后续提交时纳入版本控制，便于后续执行对话保持一致规则。
- 当前没有 `HANDOFF.md`。
- 当前没有 `docs/superpowers/specs` 目录；本轮已按项目规则创建该目录，并把本设计文档放在这里。

## 项目与源码现状

- 项目类型：C# WinForms 老项目。
- 主工程：`src\OnTopReplica\OnTopReplica.csproj`。
- 目标框架：`.NET Framework 4.7`。
- 依赖管理：`src\OnTopReplica\packages.config`，当前依赖 `Windows-Forms-Aero 3.0.1`。
- 入口：`Program.Main` 初始化平台、语言、启动参数，然后 `Application.Run(_mainForm)` 运行一个 `MainForm`。
- 当前 `MainForm` 同时承担主 UI 和监视窗口职责：它拥有 `ThumbnailPanel`，右键菜单，窗口选择，缩放，锁定位置，区域选择等功能。
- 当前没有单实例控制逻辑，未发现 `Mutex` 或等价的单实例守卫。
- 当前托盘图标在 `NotificationIcon` 中创建，菜单包含“打开、窗口、重置、关闭”，不符合新需求的“显示界面、设置、退出”精简菜单。
- 当前截图范围保存在 `Settings.Default.SavedRegions`，类型是 `StoredRegionArray`，元素是 `StoredRegion`，序列化逻辑在 `StoredRegionArray`。
- 当前窗口大小/位置只保存一份最后状态：`RestoreLastPosition`、`RestoreLastSize`、`RestoreSizeAndPosition`、`RestoreLastShowChrome`，不能满足多个命名位置/大小配置。
- 当前语言列表在 `SidePanels\OptionsPanel.cs` 的 `_languageList`，包含英文、捷克文、丹麦文、德文、西班牙文、意大利文、波兰文、简体中文、繁体中文。

## 从需求文档提取的需求清单

### 内核逻辑

- 程序只允许单开：只能有一个 OnTopReplica 进程实例。
- 单个进程内允许存在多个截屏监视窗口。
- 左键点击监视窗口时，切换到被监视的目标程序。

### 主 UI

- 打开程序后显示常驻主 UI。
- 主 UI 需要标题栏，显示程序名称和版本。
- 主 UI 标题栏或界面上需要：最小化按钮、关闭按钮、新增监视窗口按钮、设置按钮、退出按钮。
- 主 UI 的关闭按钮不退出程序，而是最小化到任务托盘。
- 点击“新增监视窗口”后，显示原来主 UI 右键弹出的选择菜单。
- 新增监视窗口后，主 UI 保持不变，方便继续添加下一个监视窗口。
- 主 UI 和监视窗口右键菜单中的“切换至窗口”彻底删除。

### 托盘菜单

- 增加任务托盘图标。
- 右键托盘图标只显示：显示界面、设置、退出。

### 窗口选择菜单

- 主 UI 新增监视窗口按钮弹出的旧菜单中，“锁定位置”取消。建议在主 UI 里显示为灰色不可用，避免误导。
- 窗口选择菜单里不显示“设置”和“Windows 输入体验”这类系统窗口。
- 已保存的截屏范围配置继续出现在目标窗口的次级菜单中。
- 在已保存的截屏范围配置下方增加“管理监视范围配置文件”。
- “管理监视范围配置文件”需要支持配置改名和删除。

### 监视窗口菜单

- 监视窗口右键菜单保留原有未明确删除的功能。
- 监视窗口右键菜单中的“缩放”下，点击“记录最后的位置和大小”后弹出保存配置对话框，提供命名功能。
- 保存位置/大小配置后，在“记录最后的位置和大小”下方列出已保存配置。
- 已保存位置/大小配置下方增加“管理位置和大小配置文件”。
- “管理位置和大小配置文件”需要支持配置改名和删除。
- 监视窗口右键菜单中的“锁定位置”只保留“打开”和“关闭”，删除左上、右上、居中、左下、右下等选项。

### 设置与语言

- 设置中的语言选择只支持中文和英文。

### UI 美化

- 主 UI 按 EVE ONLINE 方向美化。
- 监视窗口按 EVE ONLINE 方向美化。
- 监视窗口必须包含标题栏，但标题栏不显示任何文字。
- 监视窗口标题栏功能只用于左键拖拽移动窗口位置。
- 监视窗口标题栏高度需要较小。
- 监视窗口需要略有色差的边框，用来分辨不同窗口，也方便调整窗口大小。

## 推荐架构

推荐采用“主控窗体 + 多个监视窗体”的方案。

### 1. `MainForm` 改为主控窗体

`MainForm` 只负责常驻主 UI、托盘入口、设置入口、创建监视窗口和管理全局配置。它不再直接承载 DWM 缩略图，也不再保存“当前被克隆窗口”这种单窗口状态。

主 UI 的新增监视窗口按钮弹出窗口选择菜单。用户选中目标窗口和可选监视范围后，`MainForm` 创建一个新的 `MonitorForm`，并把目标 `WindowHandle` 和 `ThumbnailRegion` 传给它。创建完成后 `MainForm` 保持显示。

### 2. 新增 `MonitorForm`

`MonitorForm` 是真正的监视窗口。它拥有独立的 `ThumbnailPanel`、当前目标窗口、当前截图范围、缩放菜单、位置锁定状态和自己的右键菜单。

这样每个监视窗口互不影响：A 窗口可以监视 Word 的某个范围，B 窗口可以监视资源管理器的某个范围，二者各自有独立大小、位置和菜单状态。

### 3. 抽出菜单选择结果，不再让 `WindowListMenuManager` 直接写回 `MainForm`

当前 `WindowListMenuManager` 直接调用 `_owner.SetThumbnail(...)`。为了支持“选中后创建新监视窗口”，建议改成回调模式：菜单管理器只负责列出窗口和保存区域，选择结果通过事件或委托返回。

推荐接口形态：

- `WindowSelection`：保存目标窗口和可选截图范围。
- `WindowListMenuManager`：继续负责刷新窗口列表和已保存范围。
- `MainForm`：接收 `WindowSelection` 后创建 `MonitorForm`。
- `MonitorForm`：如果未来需要“换监视目标”，也可复用同一个选择菜单，但选择结果应用到自己。

### 4. 保存范围配置继续复用 `SavedRegions`

截图范围配置已经有 `StoredRegion` 和 `StoredRegionArray`，也已经支持 XML 序列化。推荐继续复用这套结构，不重写格式。

需要补充的是管理能力：新增一个简单的管理窗体或侧边面板，支持重命名和删除。保存、删除后调用 `Settings.Default.Save()`，并刷新打开中的菜单。

### 5. 新增独立的位置/大小配置集合

不要把多个位置/大小配置塞进现有 `RestoreLastPosition` 和 `RestoreLastSize`。这两个字段只适合“最后一次状态”，不适合命名配置。

推荐新增：

- `StoredMonitorLayout`：包含 `Name`、`Bounds` 或 `Location + ClientSize`。
- `StoredMonitorLayoutArray`：仿照 `StoredRegionArray` 做 XML 序列化。
- `Settings.Default.SavedMonitorLayouts`：用户级配置集合。

建议保存 `Bounds` 时同时记录屏幕信息，例如 `ScreenDeviceName`。恢复时如果目标屏幕不存在，要把窗口限制回当前可见工作区，避免配置导致窗口跑到屏幕外。

### 6. 单实例控制

在 `Program.Main` 里尽早创建命名 `Mutex`。如果发现已有实例，则通知已运行实例显示主 UI，然后当前进程退出。

“单开”的意思是一个进程实例；多个监视窗口在这个进程内创建，不违反需求。

通知已有实例可以分两步做：

1. 阶段实现先保证第二个进程立即退出，避免多开。
2. 稳定后再补充轻量 IPC 或窗口消息，让第二次启动能唤起已有主 UI。

### 7. 托盘和关闭语义

托盘右键菜单改为三项：

- 显示界面：显示并激活 `MainForm`。
- 设置：显示 `MainForm` 并打开设置面板。
- 退出：关闭所有 `MonitorForm`，保存配置，然后退出程序。

主 UI 关闭按钮只隐藏主 UI 到托盘，不退出程序。退出必须通过主 UI 的“退出”按钮或托盘“退出”。

### 8. EVE ONLINE 风格 UI

不建议新增大型 UI 框架。当前是 WinForms 老项目，推荐用自绘控件、定制 `ToolStripRenderer`、深色背景、细边框和蓝青色高亮完成第一版美化。

主 UI：

- 深色金属/舱内仪表风格背景。
- 顶部标题栏显示 `OnTopReplica` 和版本。
- 按钮使用紧凑图标加中文/英文文本。
- 内容区突出“新增监视窗口”和当前监视窗口列表。

监视窗口：

- `FormBorderStyle.None`。
- 顶部添加小高度拖拽条，不显示文字。
- 外层绘制轻微色差边框。
- 保留可调整大小能力，需要通过边缘命中测试或轻量 resize grip 实现。

## 阶段拆分

### 阶段 2：架构拆分，不做美化

- 加单实例守卫。
- 新增 `MonitorForm`。
- 把 `ThumbnailPanel` 相关监视能力从 `MainForm` 拆到 `MonitorForm`。
- `MainForm` 保持常驻主控 UI。
- 新增监视窗口按钮能创建多个 `MonitorForm`。
- 保留旧菜单功能，先只完成必要删除项：“切换至窗口”删除，主 UI 的锁定位置禁用。

### 阶段 3：配置管理

- 截图范围配置增加管理入口：改名、删除。
- 新增位置/大小配置集合。
- “记录最后的位置和大小”改为命名保存。
- 监视窗口菜单里列出已保存的位置/大小配置，并支持应用到当前监视窗口。
- 位置/大小配置增加管理入口：改名、删除。

### 阶段 4：托盘、语言和窗口过滤

- 托盘菜单精简为“显示界面、设置、退出”。
- 设置语言只保留中文和英文。
- 窗口选择菜单过滤“设置”和“Windows 输入体验”。
- 主 UI 关闭改为隐藏到托盘，退出入口统一保存并关闭。

### 阶段 5：EVE ONLINE 风格 UI

- 主 UI 美化。
- 监视窗口标题栏和边框美化。
- 菜单渲染风格统一。
- 检查高 DPI、不同缩放比例、浅色/深色系统主题下的可读性。

## 涉及文件

预计新增：

- `src\OnTopReplica\MonitorForm.cs`
- `src\OnTopReplica\MonitorForm.Designer.cs`
- `src\OnTopReplica\MonitorForm.resx`
- `src\OnTopReplica\StoredMonitorLayout.cs`
- `src\OnTopReplica\StoredMonitorLayoutArray.cs`
- `src\OnTopReplica\WindowSelection.cs`
- 可能新增 `src\OnTopReplica\ProfileManagerForm.cs` 或对应管理面板，用于改名和删除配置。

预计修改：

- `src\OnTopReplica\Program.cs`：单实例控制、退出流程。
- `src\OnTopReplica\MainForm.cs`：转为主控窗体，管理多个 `MonitorForm`。
- `src\OnTopReplica\MainForm.Designer.cs` / `MainForm.resx`：主 UI 布局和按钮。
- `src\OnTopReplica\MainForm_MenuEvents.cs`：菜单项删除、禁用、创建监视窗口入口。
- `src\OnTopReplica\MainForm_Gui.cs`：主 UI 显示、设置面板和托盘唤起。
- `src\OnTopReplica\NotificationIcon.cs`：托盘菜单精简。
- `src\OnTopReplica\WindowListMenuManager.cs`：选择结果改为事件或回调；过滤系统窗口；增加监视范围管理入口。
- `src\OnTopReplica\SidePanels\RegionPanel.cs`：复用或补充范围改名/删除逻辑。
- `src\OnTopReplica\SidePanels\OptionsPanel.cs`：语言列表只保留中文和英文。
- `src\OnTopReplica\Properties\Settings.settings`、`Settings.Designer.cs`、`app.config`：新增位置/大小配置集合。
- `src\OnTopReplica\OnTopReplica.csproj`：加入新增 C# 文件、窗体资源和必要图片资源。
- `src\OnTopReplica\Strings.resx`、`Strings.zh*.resx`：新增菜单、按钮、对话框文本；后续可考虑清理非中英文资源，但第一版建议先只从 UI 隐藏。

## 菜单/UI 变化

### 主 UI

- 顶部标题栏：`OnTopReplica` + 版本号。
- 按钮：新增监视窗口、设置、最小化、关闭、退出。
- 关闭按钮：隐藏到托盘。
- 退出按钮：真正退出程序。
- 新增监视窗口按钮：弹出窗口选择菜单。

### 主 UI 的窗口选择菜单

- 保留选择窗口和选择范围功能。
- “锁定位置”在主 UI 上灰显或隐藏，推荐灰显。
- 不显示“切换至窗口”。
- 不显示“设置”和“Windows 输入体验”目标窗口。
- 已保存截图范围下方新增“管理监视范围配置文件”。

### 监视窗口右键菜单

- 删除“切换至窗口”。
- “锁定位置”只保留“打开”和“关闭”。
- “缩放”保留原比例项。
- “记录最后的位置和大小”改成保存当前监视窗口位置/大小配置的入口。
- 已保存位置/大小配置显示在保存入口下方。
- 已保存配置下方新增“管理位置和大小配置文件”。

### 托盘菜单

- 显示界面。
- 设置。
- 退出。

## 配置持久化方案

### 截图范围配置

继续使用：

- `Settings.Default.SavedRegions`
- `StoredRegion`
- `StoredRegionArray`
- `ThumbnailRegion`

新增能力：

- 改名：修改 `StoredRegion.Name`。
- 删除：从 `SavedRegions` 移除。
- 保存后调用 `Settings.Default.Save()`。
- 菜单打开时重新读取集合，保证显示最新配置。

### 位置/大小配置

新增用户配置：

- `SavedMonitorLayouts`，类型为 `StoredMonitorLayoutArray`。

推荐结构：

- `Name`：配置名称。
- `Bounds`：窗口位置和大小。
- `ScreenDeviceName`：保存时所在屏幕名称，用于多显示器恢复。

恢复规则：

- 如果屏幕存在且窗口仍在可见区域，按配置恢复。
- 如果屏幕不存在或位置越界，把窗口移动回当前主屏工作区内。
- 不覆盖 `RestoreLastPosition`、`RestoreLastSize` 的旧语义，避免破坏旧启动参数和旧设置迁移。

## 构建验证方案

### 自动验证

- `git status --short --branch`：确认工作树状态。
- `git diff --check`：检查空白错误。
- `nuget restore src\OnTopReplica.sln`：恢复 `packages.config` 依赖。
- `msbuild src\OnTopReplica.sln /p:Configuration=Release /p:Platform="Any CPU"`：编译 Release。

如果本机没有 `nuget` 或 Visual Studio/MSBuild，需要记录为环境阻塞，不应把缺少工具误判为代码失败。

### 编译后检查

- 启动 `src\OnTopReplica\bin\Release\OnTopReplica.exe`。
- 第二次启动同一个 exe，确认没有第二个进程常驻。
- 退出后重新启动，确认用户设置可读，没有配置反序列化异常。

## 实机测试清单

- 启动程序后显示主 UI，软件名仍为 `OnTopReplica`。
- 主 UI 关闭按钮隐藏到托盘，不退出进程。
- 主 UI 退出按钮真正退出，并关闭所有监视窗口。
- 托盘右键只显示“显示界面、设置、退出”。
- 托盘“显示界面”能恢复主 UI。
- 托盘“设置”能打开设置界面。
- 连续新增 2 个以上监视窗口，主 UI 不消失、不被替换成监视窗口。
- 每个监视窗口显示不同目标或不同区域时互不影响。
- 左键点击监视窗口能切换到被监视程序。
- 监视窗口右键菜单没有“切换至窗口”。
- 主 UI 的新增监视窗口菜单里“锁定位置”不可用。
- 监视窗口“锁定位置”只有“打开”和“关闭”。
- 保存一个截图范围配置，确认它出现在目标窗口次级菜单。
- 改名截图范围配置，确认菜单显示新名字。
- 删除截图范围配置，确认菜单不再显示。
- 保存一个位置/大小配置，确认它出现在“记录最后的位置和大小”下方。
- 应用位置/大小配置，确认监视窗口移动并缩放到保存状态。
- 改名和删除位置/大小配置后，菜单刷新正确。
- 设置语言列表只显示中文和英文。
- 中文和英文切换后，重启程序能生效。
- “设置”和“Windows 输入体验”不出现在窗口选择列表。
- 多显示器环境下保存和恢复监视窗口位置，拔掉副屏后窗口不会恢复到屏幕外。
- 125%、150% DPI 缩放下，主 UI、监视窗口边框和菜单不重叠、不裁剪文字。

## 风险与待确认问题

- 左键点击监视窗口切换目标程序，可能和旧的“点击转发”功能冲突。推荐规则：普通左键激活目标窗口；如果用户显式开启点击转发，则继续按旧功能转发点击，同时也保证目标窗口获得前台。
- “锁定位置”的新语义需要确认：推荐把监视窗口里的“打开”解释为锁定当前窗口位置，“关闭”解释为解除锁定；不再使用旧的左上、右上、居中等屏幕锚点。
- UI 美化的 EVE ONLINE 风格需要具体视觉边界。第一版建议只做深色、细边框、蓝青色高亮和紧凑标题栏，不引入复杂贴图或大型新依赖。
- 非中英文资源文件是否物理删除需要单独确认。第一版建议只在设置 UI 中隐藏其他语言，降低资源清理导致编译或回退问题的风险。
- 当前启动参数支持直接克隆窗口。拆成主控窗体后，启动参数应创建一个监视窗口，而不是让主 UI 自己变成监视窗口。
- 单实例第二次启动是否必须唤起已有主 UI，需要确认。推荐先实现“不多开”，再实现“第二次启动唤起主 UI”。
- 当前 `AGENTS.md` 和需求附件都是未跟踪文件。后续如果要提交，需要确认附件是否应纳入仓库；`AGENTS.md` 建议纳入，需求附件可按项目资料管理策略决定。

## 本轮停止点

本轮只完成阶段 0 和阶段 1：确认现状、读取需求、浏览相关源码、产出设计文档。下一步应由用户和总控对话审核本文档；审核通过后再进入实现计划或功能代码修改。
