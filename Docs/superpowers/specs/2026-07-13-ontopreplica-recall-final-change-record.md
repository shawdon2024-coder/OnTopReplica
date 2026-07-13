# OnTopReplica recall-v3.5.1 Final Change Record

日期：2026-07-13

## 改动原因

本次提交汇总 recall-v3.5.1 的阶段性改动：单实例与托盘行为、主控制面板、多监视窗口、菜单与配置管理、EVE 风格 UI，以及代码审查和实机反馈后的回修。

软件可见名称继续保持 `OnTopReplica`。

## 涉及文件范围

主要代码改动：

- `src/OnTopReplica/Program.cs`
- `src/OnTopReplica/MainForm*.cs`
- `src/OnTopReplica/MonitorForm.cs`
- `src/OnTopReplica/MonitorRegionForm.cs`
- `src/OnTopReplica/ThumbnailPanel.cs`
- `src/OnTopReplica/ThumbnailRegionHost.cs`
- `src/OnTopReplica/WindowListMenuManager.cs`
- `src/OnTopReplica/NotificationIcon.cs`
- `src/OnTopReplica/StartupOptions/Options.cs`
- `src/OnTopReplica/MessagePumpProcessors/*.cs`
- `src/OnTopReplica/StoredMonitorLayout*.cs`
- `src/OnTopReplica/EveControlPanelControls.cs`
- `src/OnTopReplica/SidePanels/*.cs`
- `src/OnTopReplica/Native/*.cs`
- `src/OnTopReplica/PlatformSupport.cs`
- `src/OnTopReplica/Platforms/WindowsSeven.cs`
- `src/OnTopReplica/OnTopReplica.csproj`

文档和验证：

- `HANDOFF.md`
- `Docs/superpowers/specs/2026-07-13-ontopreplica-recall-final-change-record.md`
- `Docs/superpowers/plans/2026-07-11-ontopreplica-main-control-eve-redesign-plan.md`
- `Docs/superpowers/specs/2026-07-11-ontopreplica-main-control-eve-redesign.md`
- `tests/MainControlPanelContract.ps1`
- `OnTopReplica修改要素.docx`

## 关键回修

- 修复分组模式反复创建监视窗口的问题。
- 修复目标窗口销毁后监视窗口状态不更新的问题。
- 修复启动位置、尺寸、透明度、穿透、全屏等参数作用到控制面板而不是监视窗口的问题。
- 修复退出时最后监视窗口状态无法正确保存的问题。
- 修复区域选择完成后占位覆盖层遮住画面导致黑屏的问题。
- 移除监视窗口右键菜单中的“显示窗口边缘”入口，默认不显示 Windows 原生窗口边缘。
- 修复最终提交前发现的两个编译错误：
  - `MainForm.CurrentThumbnailWindowHandle` 只读属性被赋值。
  - `MonitorForm` 中 `SetScreenPosition` 扩展方法解析失败，改为显式调用 `ScreenPositionExtensions.SetScreenPosition(...)`。

## 验证命令和结果

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示。

```powershell
rg -n "WatchFrame|ZenCrop|OnTopReplica_recall" src
```

结果：无命中。

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' 'G:\Codex\OnTopReplica_recall\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`。

## 遗留风险

- `.vdproj` 安装项目未通过命令行 MSBuild 验证，需要后续用 Visual Studio Installer Projects 或手动 Visual Studio 构建确认。
- GUI 自动化覆盖不完整，仍建议人工复测托盘、多个监视窗口、区域/布局保存与恢复、DPI、多屏和 EVE 风格视觉细节。
- 当前提交包含较多阶段性改动，后续如果继续优化，建议按问题拆小提交。
