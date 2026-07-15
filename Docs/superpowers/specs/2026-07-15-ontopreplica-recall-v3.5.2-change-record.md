# OnTopReplica recall-v3.5.2 Change Record

日期：2026-07-15

## 改动原因

用户确认两个后续问题已修复到位：位置锁定后强拖不应产生瞬时残影；点击监视窗口后应显示青色选中框，并在切换到无关程序后消失。

由于 `recall-v3.5.1` 已经作为正式标签和 GitHub Release（发行版）发布，本次用户可见修复使用新的补丁版本 `recall-v3.5.2`，避免覆盖旧标签和旧便携包。软件对外名称继续保持 `OnTopReplica`，上游基础版本仍为 OnTopReplica v3.5.1。

## 涉及文件

- `src/OnTopReplica/MonitorForm.cs`：锁定时阻止原生标题栏拖动；增加单一监视窗口选中状态、青色线框和前台窗口检查。
- `tests/MainControlPanelContract.ps1`：增加锁定拖动和选中框静态契约。
- `src/OnTopReplica/Properties/AssemblyInfo.cs`：程序集和文件版本更新为 `3.5.2.0`。
- `src/OnTopReplica/OnTopReplica.csproj`：应用版本更新为 `3.5.2.*`。
- `README.md`：更新补丁版本、便携包名称和源码分支链接；`recall-v3.5.2 的改动` 只保留相对 `recall-v3.5.1` 新增的两项修复。
- `HANDOFF.md`、本文件：同步交接、验证结果、便携包校验值和发布约定。

## 修复方案

### 锁定拖动

- 在 `WM_NCLBUTTONDOWN` 的 `HT.CAPTION` 路径中先检查 `PositionLocked`，锁定时直接消费消息，不让 Windows 进入原生移动循环。
- 自定义标题栏鼠标按下路径使用相同锁定判断，同时保留 `Ctrl` 快速区域选择。
- 原有 `OnMove` 位置恢复保留为程序化移动兜底，不再承担普通锁定拖动的主要拦截职责。

### 青色选中框

- 点击监视窗口内容或标题栏时，将其设为唯一选中的监视窗口。
- 使用现有 `EveUiPalette.Accent` 青色绘制 2 像素线框，不引入新依赖。
- 仅在选中期间运行 100 毫秒间隔的 WinForms 计时器，检查前台窗口；对应目标窗口及其所属弹窗保持选中，无关窗口会清除选中框。
- 目标被移除或监视窗口关闭时同步清理选中状态和计时器。

## 验证命令和结果

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`；文件版本和产品版本均为 `3.5.2.0`。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示，没有空白错误。

## 便携包

文件：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.2-portable.zip`

- 大小：494,785 字节
- SHA-256：`22BDBDF41EA34CDDE143656A4A85B7CCC1AF51CD1B45E488B0A4D35814134E4F`
- 独立解压文件数：18
- EXE 文件版本：`3.5.2.0`
- 校验结果：解压文件与 Release 输出逐一 SHA-256 一致；没有缺失、多余或哈希不一致文件；未包含 PDB、XML、源码、安装器或中间目录。

## 发布范围和风险

- 新分支和标签使用 `recall-v3.5.2`；保留现有 `recall-v3.5.1` 分支、标签和 GitHub Release。
- 补丁版本说明只记录当前版本相对上一正式版本的增量变化；已有主要功能继续由 README 上方的中英双语重点功能说明承载。
- 代码只推送到用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。
- 便携 ZIP 保存在仓库外，不提交二进制发布物到 Git。
- 用户已确认两个实际问题修复到位；静态契约、Release 构建和便携包校验提供额外回归保护。
