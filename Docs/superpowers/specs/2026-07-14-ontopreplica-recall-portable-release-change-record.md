# OnTopReplica recall-v3.5.1 便携发布收尾记录

日期：2026-07-14

## 改动原因

`996b787` 汇总阶段性功能后，工作区仍保留经确认的 G 阶段小修复。此次收尾将这些修复连同 README 发布说明、交接和便携发布约定一起纳入提交，目标是只交付免安装压缩包，不制作安装器。

软件对外名称保持 `OnTopReplica`；`recall-v3.5.1` 仅为分支和发布标识。

## 涉及文件

- `src/OnTopReplica/MainForm.cs`、`MainForm_ChildForms.cs`、`Program.cs`：主控面板菜单、位置恢复/保存、语言和资源化文本。
- `src/OnTopReplica/MonitorForm.cs`、`ThumbnailPanel.cs`、`WindowListMenuManager.cs`：监视窗口布局、缩略图坐标和独立菜单。
- `src/OnTopReplica/StoredMonitorLayout*.cs`、`Properties/Settings.*`：布局位置锁定和主控面板位置持久化。
- `src/OnTopReplica/EveControlPanelControls.cs`、`SidePanel*.cs`、`SidePanels/AboutPanel*.cs`：EVE 风格与关于界面回修。
- `src/OnTopReplica/Strings*`、`NotificationIcon.cs`：本地化和托盘菜单整理。
- `tests/MainControlPanelContract.ps1`：新增静态回归契约。
- `README.md`、`HANDOFF.md`、本文件：发布说明、交接和验证记录。

## 验证命令和结果

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示，没有空白错误。

```powershell
tar.exe -a -c -f 'G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.1-portable.zip' --exclude='*.pdb' --exclude='*.xml' -C '.\src\OnTopReplica\bin\Release' .
```

结果：成功生成便携包。使用 `tar.exe -tf` 检查 ZIP 清单并解压到独立验证目录后，确认共有 32 个条目，包含 EXE、配置文件、`WindowsFormsAero.dll`、许可证/鸣谢和语言资源；没有 PDB、XML、安装器或中间目录。

归档实现会给根目录条目加 `./` 前缀；验证时已规范化此前缀后再比对必需文件，避免把真实存在的文件误报为缺失。

便携包位置：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.1-portable.zip`。

## GitHub 发布结果

- 发布仓库：`shawdon2024-coder/OnTopReplica`；官方 `origin` 保持不变，使用新增 `publish` 远端发布。
- 分支和标签：`recall-v3.5.1` 已推送；标签指向 `f8c9b9d65efe17d7a1540241bc829b1dc5a1a0aa`。
- 发布页：[recall-v3.5.1](https://github.com/shawdon2024-coder/OnTopReplica/releases/tag/recall-v3.5.1)。
- 上传资产：`OnTopReplica-recall-v3.5.1-portable.zip`，494,317 字节；GitHub 返回状态为 `uploaded`，SHA-256 为 `AC8564460A53B5F7FB748A4E0FB45A3C027730BA865A794A2A92F40916D03E91`。

## 仓库主页与发布页说明同步

- 仓库默认分支设为 `recall-v3.5.1`，主页不再显示旧 `master` 的上游说明。
- README 顶部增加中英双语重点功能，突出多个独立监视窗口、独立目标选择、布局/主控状态保存与恢复，以及 EVE Online 多开用途。
- README 和 GitHub Release 都明确说明：单击监视窗口可切换到其目标窗口；如果目标已最小化，程序会先恢复目标窗口再切换。
- 仓库简介使用中英双语，搜索标签包含 `eve-online`、`eve-multiboxing`、`window-monitor`、`always-on-top` 等。

## 发布范围和风险

- 只上传 `OnTopReplica-recall-v3.5.1-portable.zip`，不制作或上传 EXE 安装器。
- 便携包会排除 `.pdb`、`.xml`、源码、安装器和中间产物，并保留 `OnTopReplica.exe`、`.config`、`WindowsFormsAero.dll` 与语言资源。
- 不向官方上游 `origin` 推送；后续发布继续使用用户 Fork 的 `publish` 远端。
- GUI 自动化尚未覆盖全部视觉与多屏场景，仍建议人工复测。
