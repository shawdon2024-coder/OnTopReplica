# OnTopReplica recall-v3.5.1 交接

## 当前状态

- 工作区：`G:\Codex\OnTopReplica_recall`
- 分支：`recall-v3.5.1`
- 阶段性主提交：`996b787e0ec1522e8c7bad9d34a95f8780516485`（`Implement recall v3.5.1 monitor workflow`）
- 软件对外名称：`OnTopReplica`
- 当前收尾：已补入 G 阶段小修复、README 发布说明、便携压缩包，并完成 GitHub 发布。

GitHub 发布页：[recall-v3.5.1](https://github.com/shawdon2024-coder/OnTopReplica/releases/tag/recall-v3.5.1)。发布标签指向已验证的 `f8c9b9d65efe17d7a1540241bc829b1dc5a1a0aa`。

仓库主页默认分支已切换为 `recall-v3.5.1`，使主页显示本分支的中英双语 README。README 和发布页均明确说明：可建立多个独立监视窗口、分别选择目标、保存/恢复布局和主控状态；单击监视窗口会切换到目标窗口，已最小化的目标会先恢复再切换。两个页面同时强调其适合 EVE Online 多开。

## 本次收尾纳入的回修

- 主控面板：独立的目标选择菜单、菜单越过任务栏时向上定位、位置保存和可见屏幕边界校正、关于入口及资源化文本。
- 监视窗口：自定义标题栏布局修正、默认标题/重命名资源化、布局保存和恢复位置锁定状态。
- 缩略图：将子控件坐标转换到顶级窗体坐标，修复自定义标题栏下 DWM 缩略图的显示偏移。
- 设置与语言：主控面板位置独立持久化；默认语言改为跟随 Windows 显示语言；中英文、简繁中文资源同步。
- 关于面板：EVE 风格边框/标题栏、可见区域和主窗口旁停靠位置修正，保留原作者版权并显示当前维护者信息。
- 回归保护：扩展 `tests/MainControlPanelContract.ps1`，覆盖上述行为的静态契约。

## 本次验证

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

便携包：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.1-portable.zip`

结果：ZIP 清单共 32 项，包含 `OnTopReplica.exe`、`.config`、`WindowsFormsAero.dll`、许可证/鸣谢和语言资源；已解压到独立验证目录，未包含 `.pdb`、`.xml`、安装器或中间目录。

## 发布约定

- 只发布 `OnTopReplica-recall-v3.5.1-portable.zip` 便携压缩包，不构建或上传 `.vdproj` 安装器。
- 压缩包包含 Release 输出的 EXE、配置文件、依赖 DLL、许可证/鸣谢和语言资源；排除 PDB、XML 文档、源码、`obj/bin` 中无关产物和安装器项目。
- 建议新 tag（标签）：`recall-v3.5.1`；发布前必须确认标签未存在。
- 当前 `origin` 仍是 `https://github.com/LorenzCK/OnTopReplica.git`（官方上游）；另设 `publish` 远端指向用户 Fork（派生仓库）`https://github.com/shawdon2024-coder/OnTopReplica.git`。已推送分支和同名标签，并在该 Fork 创建正式 GitHub Release（发行版）。

## 遗留风险

- 静态契约和 Release 构建均通过，但 GUI 自动化仍不完整；发布前或发布后建议人工复测托盘、多个监视窗口、区域/布局保存恢复、DPI 和多屏场景。
- `.vdproj` 安装项目不是本次目标，未构建也不会被打包。
