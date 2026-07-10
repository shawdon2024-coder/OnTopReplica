# OnTopReplica recall-v3.5.1 Change Record

日期：2026-07-10

## 改动原因

本阶段负责 A/B/C/D/E 阶段之后的构建、实机测试、问题回修和最终提交。目标是确认 `recall-v3.5.1` 的单开、托盘、主 UI、多监视窗口、配置管理和 EVE 风格 UI 改动至少能完成构建，并记录当前机器上可验证和不可验证的范围。

## 涉及文件

本阶段新增文档：

- `HANDOFF.md`
- `Docs/superpowers/specs/2026-07-10-ontopreplica-recall-change-record.md`

本阶段未做新的功能代码回修。代码改动来自前序 A/B/C/D/E 阶段，提交范围以最终 `git status` 和 `git diff --stat` 为准。

## 环境处理

初始构建阻塞：

- VS 2022 BuildTools MSBuild 报 `MSB3644`：缺 `.NETFramework,Version=v4.7` 引用程序集。
- 旧版 Framework MSBuild 可进入 C# 编译阶段，未发现新增语法/类型错误，但最后报 `MSB3086`：缺 `AL.exe`。

处理方式：

- 从微软官方 .NET 下载页确认 `.NET Framework 4.7 Developer Pack` 是用于构建应用的开发包。
- 下载安装 `NDP47-DevPack-KB3186612-ENU.exe`。
- 安装后确认：
  - `C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.7` 存在。
  - `C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.7 Tools\al.exe` 存在。

## 验证命令和结果

### 格式检查

命令：

```powershell
git diff --check
```

结果：通过，仅有 Git 换行提示。

### Debug 构建

命令：

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\bin\MSBuild.exe' 'G:\Codex\OnTopReplica_recall\src\OnTopReplica.sln' /t:Restore,Build /p:Configuration=Debug /p:Platform='Any CPU' /v:minimal
```

结果：exit 0。

生成：

- `src\OnTopReplica\bin\Debug\OnTopReplica.exe`
- `src\PostInstaller\bin\Debug\PostInstaller.exe`

警告：

- `Installer.vdproj` 不受 MSBuild 支持，安装项目没有通过命令行 MSBuild 构建。

### Release 构建

命令：

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\bin\MSBuild.exe' 'G:\Codex\OnTopReplica_recall\src\OnTopReplica.sln' /t:Build /p:Configuration=Release /p:Platform='Any CPU' /v:minimal
```

结果：exit 0。

生成：

- `src\OnTopReplica\bin\Release\OnTopReplica.exe`
- `src\PostInstaller\bin\Release\PostInstaller.exe`

警告：

- `Installer.vdproj` 不受 MSBuild 支持，安装项目没有通过命令行 MSBuild 构建。

### 运行和捕获链路

测试目标：`SN.txt - Notepad`

命令：

```powershell
Start-Process -FilePath 'G:\Codex\OnTopReplica_recall\src\OnTopReplica\bin\Debug\OnTopReplica.exe' -ArgumentList '/windowTitle=SN.txt','/visible','/position=160,160','/size=420,280','/opacity=255'
```

日志证据：

```text
Creating monitor form for HWND 12454312 of class Notepad
Cloning window HWND 12454312 of class Notepad
Setting new thumbnail
```

结果：主程序能启动，能查找记事本窗口，能创建 `MonitorForm` 并进入 DWM 缩略图设置链路。

### 单开逻辑

命令：

```powershell
Start-Process -FilePath 'G:\Codex\OnTopReplica_recall\src\OnTopReplica\bin\Debug\OnTopReplica.exe'
Get-Process -Name OnTopReplica
Get-Content 'C:\Users\Administrator\AppData\Roaming\OnTopReplica\run-10008.log.txt'
```

结果：

- 长期运行的 `OnTopReplica` 进程只有一个。
- 第二次启动的短日志显示：

```text
Another OnTopReplica instance is already running; requesting it to show the main form and exiting
```

## 未完全验证的 GUI 项

当前 Codex 会话内，Windows 应用控制授权超时，系统截图也因 `CopyFromScreen` 返回 `The handle is invalid` 无法使用。因此以下项目没有完成自动化实机验证：

- 托盘右键菜单三项：“显示界面 / 设置 / 退出”。
- 主 UI 关闭隐藏到托盘、设置按钮、退出按钮。
- 通过主 UI 连续创建多个监视窗口。
- 监视窗口拖动、缩放、右键菜单。
- 保存/应用窗口布局和区域配置的完整 GUI 菜单交互。
- 语言菜单只显示中文和英文的视觉确认。
- EVE 风格 UI 视觉效果、DPI、多屏表现。

## 遗留风险

- `.vdproj` 安装项目仍需要 Visual Studio Installer Projects 支持或手工 Visual Studio 构建验证。
- 本机旧用户配置保存了屏外位置和隐藏 chrome：`RestoreLastPosition=898,1249`、`RestoreLastShowChrome=False`。如果主 UI 在手工测试中不可见，应先用命令行位置参数或托盘入口恢复。
- 日志中 `Ctrl+Shift+O` 热键注册失败，可能是本机热键冲突；本阶段没有做代码回修。
- GUI 菜单和视觉项需要在可交互桌面中补做人工验收。
