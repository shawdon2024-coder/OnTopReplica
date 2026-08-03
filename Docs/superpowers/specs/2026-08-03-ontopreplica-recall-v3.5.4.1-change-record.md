# OnTopReplica recall-v3.5.4.1 Change Record

日期：2026-08-03

## 改动原因

监视窗口右键菜单中的“位置锁定”虽然已经维护“启用/禁用”的 `Checked` 状态，但此前为了移除菜单图标关闭了图片边栏，导致标准勾选标记不可见。恢复标准勾选栏后，系统绘制的“勾号＋方框”不符合现有 EVE 深色界面；改用绿色圆点时，WinForms 自动生成的子菜单又覆盖了专用渲染器，且默认图标栏背景在圆点周围形成黑色底块。

本次增量使用补丁版本 `recall-v3.5.4.1`，只修正位置锁定状态标记，不改锁定行为、其他右键菜单、DWM 缩略图或窗口生命周期。软件对外名称继续保持 `OnTopReplica`，上游基础版本仍为 OnTopReplica v3.5.1。

## 涉及文件

- `src/OnTopReplica/MonitorForm.cs`：显式创建位置锁定子菜单，保留 `PositionLocked` 状态映射并应用专用绿色圆点渲染器；增加状态绿色配色。
- `src/OnTopReplica/NativeToolStripRenderer.cs`：新增 `EveGreenDotToolStripRenderer`，绘制无方框的绿色实心圆点，并将勾选栏背景融合到菜单面板。
- `src/OnTopReplica/Properties/AssemblyInfo.cs`、`src/OnTopReplica/OnTopReplica.csproj`：版本更新为 `3.5.4.1`。
- `tests/MainControlPanelContract.ps1`：增加显式子菜单、专用渲染器、绿色圆点、无黑色底块及 v3.5.4.1 版本契约。
- `README.md`：只记录 v3.5.4.1 相对 v3.5.4 的增量变化和新便携包名称。
- `HANDOFF.md`、本文件：同步原因、修改范围、验证计划、便携包和发布约定。

## 修复方案

- `Menu_Position_Opening` 继续根据 `PositionLocked` 设置“启用/禁用”的 `Checked` 状态，不改变已有业务逻辑。
- 使用显式 `ToolStripDropDownMenu`，避免 WinForms 自动子菜单强制继承父级渲染器。
- 专用渲染器仅在已选中的位置状态项左侧绘制 8 像素绿色实心圆，不调用标准勾选绘制，因此没有勾号和方框。
- 专用渲染器将勾选栏背景填充为 `EveUiPalette.Panel`，不绘制深黑图标栏和分隔边框；其他菜单继续使用原有渲染方式。

## 验证命令和结果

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

无窗口像素检查：通过；实际渲染器为 `EveGreenDotToolStripRenderer`，检测到 37 个绿色圆点像素、0 个圆点周围深黑图标栏像素和 159 个菜单面板背景像素。

## 便携包

目标文件：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.4.1-portable.zip`

结果：已独立解压并逐文件校验，共 7 个运行文件；与 Release 输出逐一 SHA-256 一致，没有缺失、多余或哈希不一致文件。ZIP 大小为 413,105 字节，SHA-256 为 `6EDE42B5A0F48B3D38D7F8C81CC5379513A590B2C85E4C29DADE681BF2EF8FEB`。压缩包只保留 EXE、配置、运行依赖、许可证/鸣谢以及 `zh`、`zh-TW` 资源，不包含 PDB、XML、源码、安装器或中间目录。

## 发布范围和风险

- 新分支和标签使用 `recall-v3.5.4.1`，不覆盖已有版本的分支、标签或 GitHub Release（发行版）。
- GitHub 发布说明只记录 v3.5.4.1 相对 v3.5.4 的增量，采用英文在前、`---` 分隔、中文在后的双语格式。
- 代码只推送到用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。
- 便携 ZIP 保存在仓库外并作为 GitHub Release 附件上传，不提交二进制发布物到 Git。
- 静态契约、构建和无窗口像素检查不能完全替代 GUI 人工观察；绿色圆点的最终大小、位置和视觉以用户实机确认为准。
