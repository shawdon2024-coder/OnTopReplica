# OnTopReplica recall-v3.5.3 Change Record

日期：2026-07-16

## 改动原因

`recall-v3.5.2` 发布后，用户继续确认了四类后续调整：关于页面部分文字和图标在深色界面下不清晰；自定义连续抓图可能导致反复启动后的卡顿；全部右键菜单需要统一放大 20%；新增菜单字体和菜单对象需要补齐释放路径。

本次增量使用新的补丁版本 `recall-v3.5.3`，不覆盖 `recall-v3.5.1`、`recall-v3.5.2` 的分支、标签、压缩包或 GitHub Release（发行版）。软件对外名称继续保持 `OnTopReplica`，上游基础版本仍为 OnTopReplica v3.5.1。

## 涉及文件

- `src/OnTopReplica/EveControlPanelControls.cs`：增加深色主题分隔控件，并使关于图标清晰显示小写 `i`。
- `src/OnTopReplica/SidePanels/AboutPanelContents.Designer.cs`、`AboutPanelContents.cs`：关于页面的四个分隔标题改用白色 EVE 文本。
- `src/OnTopReplica/ThumbnailPanel.cs`：移除自定义 `PrintWindow` 连续抓图、位图缓存和相关计时器，恢复 DWM 缩略图渲染。
- `src/OnTopReplica/MonitorForm.cs`：停止启用自定义抓图；应用 20% 菜单字体缩放；销毁时释放菜单和计时器。
- `src/OnTopReplica/Native/WindowManagerMethods.cs`：删除仅供自定义抓图使用的无激活恢复和最小化命令。
- `src/OnTopReplica/NativeToolStripRenderer.cs`：集中实现右键菜单字体放大和字体释放。
- `src/OnTopReplica/MainForm.cs`、`NotificationIcon.cs`：主界面、监视窗口选择菜单及任务托盘菜单应用统一缩放；托盘退出时释放菜单。
- `src/OnTopReplica/Properties/AssemblyInfo.cs`、`OnTopReplica.csproj`：版本更新为 `3.5.3` 系列。
- `tests/MainControlPanelContract.ps1`：增加关于页面、DWM、菜单缩放、资源释放和版本字段的静态契约。
- `README.md`、`HANDOFF.md`、本文件：同步 v3.5.3 增量说明、验证结果、便携包信息和发布约定。

## 修复方案

### 关于页面

- 继承现有 `WindowsFormsAero.LabeledDivider`，仅接管绘制逻辑，使用 `ForeColor` 绘制标题和 EVE 边框色绘制分隔线。
- 关于导航图标的小写 `i` 圆点改为实心椭圆，避免零长度线段在部分渲染环境中不可见。

### DWM 抓图路径

- 删除监视窗口专用的 100 毫秒 `PrintWindow` 抓图循环、帧缓存和 DWM/位图切换状态。
- 保留多监视窗口所需的目标坐标换算、区域裁剪、点击接收和占位标签控制，最终统一调用原版 DWM 缩略图更新路径。

### 菜单缩放和释放

- 以 `SystemFonts.MenuFont` 为基础，将字号乘以 `1.2f`，保留 Windows 菜单字体和现有 DPI 行为。
- 主界面、监视窗口和任务托盘所有右键菜单统一应用缩放，并保持菜单自动尺寸。
- 每个缩放字体绑定到所属菜单的 `Disposed`（已释放）事件；监视窗口和托盘菜单增加明确的 `Dispose`（释放）路径。

## 验证命令和结果

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Clean,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`；文件版本和产品版本均为 `3.5.3.0`。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示，没有空白错误。

## 便携包

文件：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.3-portable.zip`

- 大小：412,759 字节
- SHA-256：`3E84F788AA2B94D619948186BB1AE9698B5B00D836399B67280CA4DB5AB0218B`
- 独立解压文件数：7
- EXE 文件版本：`3.5.3.0`
- 校验结果：解压文件与 Release 输出逐一 SHA-256 一致；没有缺失、多余或哈希不一致文件；未包含其他语言、PDB、XML、源码、安装器或中间目录。

## 发布范围和风险

- 新分支和标签使用 `recall-v3.5.3`；保留现有版本的分支、标签和 GitHub Release。
- README 和 GitHub 发布说明只记录 v3.5.3 相对 v3.5.2 的增量变化。
- 代码只推送到用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。
- 便携 ZIP 保存在仓库外并作为 GitHub Release 附件上传，不提交到 Git；包内只保留英语主体和 `zh`、`zh-TW` 中文资源，不包含程序界面不可选的其他语言卫星文件。
- 未启动 GUI（图形界面）做自动化检查；不同 DPI 下的菜单尺寸和 DWM 对部分硬件加速窗口的颜色限制仍需实机观察。
