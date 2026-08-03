# OnTopReplica recall-v3.5.4.1 交接

## 当前状态

- 工作区：`G:\Codex\OnTopReplica_recall`
- 分支：`recall-v3.5.4.1`
- 阶段性主提交：`996b787e0ec1522e8c7bad9d34a95f8780516485`（`Implement recall v3.5.1 monitor workflow`）
- 上一正式补丁提交：`575662ac6bfbc5cde53f53b9b03037b57ad2ada9`（`Release recall v3.5.4 startup responsiveness fix`）
- 软件对外名称：`OnTopReplica`
- 当前补丁版本：监视窗口右键菜单的“位置锁定”状态改用无方框、无黑色底块的绿色小圆点显示；程序集和文件版本为 `3.5.4.1`。

上一正式发布页：[recall-v3.5.4](https://github.com/shawdon2024-coder/OnTopReplica/releases/tag/recall-v3.5.4)。本次发布目标为 `recall-v3.5.4.1` 分支、同名标签和 GitHub Release（发行版），旧分支、旧标签和旧发布保持不动。

仓库默认分支仍为 `recall-v3.5.1`。发布只使用用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。

## recall-v3.5.4.1 增量改动

- 锁定状态：监视窗口“位置锁定”子菜单仍使用现有 `PositionLocked` 状态；锁定时标记“启用”，解锁时标记“禁用”。
- 状态样式：新增仅供该子菜单使用的 `EveGreenDotToolStripRenderer`，用 8 像素绿色实心圆替代系统“勾号＋方框”，并让圆点周围背景与菜单面板一致。
- WinForms 兼容：显式创建 `ToolStripDropDownMenu`，防止自动生成的子菜单覆盖专用渲染器；不改变其他菜单的勾选样式。
- 回归保护：扩展 `tests/MainControlPanelContract.ps1`，覆盖显式子菜单、专用渲染器、绿色圆点和无黑色底块契约，并将版本契约更新为 v3.5.4.1。
- 发布说明：README 和 GitHub Release（发行版）只记录 v3.5.4.1 相对 v3.5.4 的本次增量，GitHub 发布说明采用英文在前、中文在后的双语格式。

## 本次验证

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Clean,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`；文件版本和产品版本均为 `3.5.4.1`。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示，没有空白错误。

便携包：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.4.1-portable.zip`

结果：已独立解压并逐文件比对，共 7 个运行文件，与 Release 输出的 SHA-256 全部一致；没有缺失、多余、哈希不一致或禁止文件。ZIP 大小为 413,105 字节，SHA-256 为 `6EDE42B5A0F48B3D38D7F8C81CC5379513A590B2C85E4C29DADE681BF2EF8FEB`。

## 发布约定

- 只交付 `OnTopReplica-recall-v3.5.4.1-portable.zip` 轻量免安装压缩包，不构建或提交 `.vdproj` 安装器。
- 压缩包包含 Release 输出的 EXE、配置文件、依赖 DLL、许可证/鸣谢、`zh` 和 `zh-TW` 资源；英语资源已内置在 EXE 中。排除其他不可选语言、PDB、XML 文档、源码、安装器和中间目录。
- 新分支和 tag（标签）均为 `recall-v3.5.4.1`；保留现有 `recall-v3.5.1`、`recall-v3.5.2`、`recall-v3.5.3`、`recall-v3.5.4` 分支、标签和发布页。
- 便携 ZIP 保存在仓库外，不提交二进制发布物到 Git。

## 遗留风险

- 静态契约、构建和无窗口像素检查不能完全替代 GUI（图形界面）人工观察，绿色圆点的最终视觉仍以用户实机确认为准。
- 关于页面的手动更新检查仍指向上游遗留的 CodePlex 地址，用户主动点击时可能失败；它不再在程序启动时自动执行。
- `.vdproj` 安装项目不是本次目标，未构建也不会被打包。
