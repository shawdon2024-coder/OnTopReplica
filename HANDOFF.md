# OnTopReplica recall-v3.5.1 Handoff

## 当前状态

- 分支：`recall-v3.5.1`
- 软件名称保持为 `OnTopReplica`。
- A/B/C/D/E 阶段的代码改动已在当前工作区内继续验证，本阶段没有做新的功能代码回修。
- 本阶段补齐了本机缺失的 `.NET Framework 4.7 Developer Pack`，解决了之前 `MSB3644` 和 `MSB3086` 环境阻塞。

## 已完成验证

- `git diff --check`
  - 通过，仅有 Git 换行提示。
- VS 2022 BuildTools MSBuild Debug 构建：
  - 命令：`MSBuild.exe src\OnTopReplica.sln /t:Restore,Build /p:Configuration=Debug /p:Platform="Any CPU" /v:minimal`
  - 结果：exit 0，生成 `src\OnTopReplica\bin\Debug\OnTopReplica.exe` 和 `src\PostInstaller\bin\Debug\PostInstaller.exe`。
  - 遗留警告：`Installer.vdproj` 不受 MSBuild 支持，安装项目未由命令行 MSBuild 构建。
- VS 2022 BuildTools MSBuild Release 构建：
  - 命令：`MSBuild.exe src\OnTopReplica.sln /t:Build /p:Configuration=Release /p:Platform="Any CPU" /v:minimal`
  - 结果：exit 0，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe` 和 `src\PostInstaller\bin\Release\PostInstaller.exe`。
  - 遗留警告同上：`.vdproj` 安装项目不受 MSBuild 支持。
- 运行验证：
  - 启动 Debug 版 `OnTopReplica.exe`。
  - 使用记事本窗口 `SN.txt - Notepad` 做捕获目标。
  - 命令行启动参数 `/windowTitle=SN.txt /visible /position=160,160 /size=420,280 /opacity=255` 成功进入捕获链路。
  - 日志显示 `Creating monitor form for HWND ... of class Notepad`、`Cloning window ...`、`Setting new thumbnail`。
- 单开验证：
  - 已有 OnTopReplica 运行时再次启动同一 exe。
  - 进程列表只保留一个长期运行的 `OnTopReplica` 进程。
  - 短日志记录 `Another OnTopReplica instance is already running; requesting it to show the main form and exiting`。

## 未完全自动验证的项目

当前 Codex 桌面会话里，Windows 应用控制授权两次超时，系统截图 `CopyFromScreen` 返回 `The handle is invalid`。因此以下 GUI 交互项没有被自动化完整验证：

- 托盘右键菜单的“显示界面 / 设置 / 退出”三项。
- 主 UI 的关闭隐藏到托盘、设置按钮和退出按钮。
- 通过主 UI 按钮连续创建多个监视窗口。
- 监视窗口拖动、缩放、右键菜单。
- 保存/应用监视窗口位置和区域配置的完整菜单交互。
- 设置页语言菜单只显示中文和英文的视觉确认。
- EVE 风格 UI 的实际视觉效果、DPI 和多屏显示效果。

## 注意事项

- 当前用户配置中保存过屏外位置：`RestoreLastPosition=898,1249`，并且 `RestoreLastShowChrome=False`。如果手工实机测试看不到主 UI，先用命令行 `/position=120,120 /size=360,260 /opacity=255` 启动，或通过托盘“显示界面”恢复。
- 运行日志里的更新检查失败为外部网络问题：`Unable to check for updates`，不影响本地构建和监视窗口创建验证。
- `Ctrl+Shift+O` 热键注册失败在日志中出现：`Failed to create hotkey on key 79 with modifiers 6`，通常表示热键已被其他程序占用；本阶段未把它判定为 recall 改动导致的代码错误。
- 根目录 `OnTopReplica修改要素.docx` 仍是未跟踪需求附件，本阶段没有把它加入提交范围。
