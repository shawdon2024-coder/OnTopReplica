# OnTopReplica

`recall-v3.5.4.1` 是基于 OnTopReplica v3.5.1 的补丁版本。软件对外名称仍为 **OnTopReplica**。

OnTopReplica 可将任意 Windows 窗口或其中一个区域实时复制为始终置顶的监视窗口，适合监看游戏、工具或后台程序。

## Key features (English)

- Create multiple independent monitor windows and choose a target window for each one.
- Click a monitor window to switch to its target window. If the target is minimized, OnTopReplica restores it first and then brings it to the foreground.
- Save and restore each monitor window's position, size, screen, title, and position-lock state.
- Remember the main control panel location and the most recent monitor-window state.
- Especially useful for EVE Online multiboxing: keep multiple game clients or selected game UI regions visible in independent always-on-top windows.

## 中文重点功能

- 支持多个独立监视窗口，并可分别选择目标窗口。
- 单击监视窗口即可切换到对应目标窗口；如果目标窗口已最小化，程序会先恢复它，再切换到前台。
- 可保存和恢复监视窗口的位置、大小、屏幕、标题及位置锁定状态。
- 会保存主控制面板位置和最近监视窗口状态。
- 特别适合 EVE Online 多开：可将多个游戏客户端或指定游戏界面区域放入独立、始终置顶的监视窗口。

## recall-v3.5.4.1 的改动

- 监视窗口右键菜单的“位置锁定”子菜单会明确显示当前状态：锁定时标记“启用”，解锁时标记“禁用”。
- 状态标记使用无方框、无黑色底块的绿色小圆点，并保持其他右键菜单样式不变。
- 增加静态回归契约，防止 WinForms 自动子菜单重新覆盖绿色圆点渲染器。

## 免安装使用

本分支提供 **portable zip（便携压缩包）**，不提供 EXE 安装程序。

1. 获取 `OnTopReplica-recall-v3.5.4.1-portable.zip`。
2. 完整解压到任意普通文件夹。
3. 直接运行 `OnTopReplica.exe`。

请保留 `OnTopReplica.exe.config`、`WindowsFormsAero.dll`、`zh` 和 `zh-TW` 子目录，它们属于运行所需文件。无需管理员权限安装。

GitHub 源码分支：[recall-v3.5.4.1](https://github.com/shawdon2024-coder/OnTopReplica/tree/recall-v3.5.4.1)。

## 运行要求

- Windows Vista 或更高版本。
- Microsoft .NET Framework 4.0/4.5。
- 已启用桌面组合（Aero）；程序依赖 Windows DWM 缩略图能力。

## 开发与验证

项目是 .NET Framework WinForms（Windows 窗体）项目。Release（发布）构建命令：

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

静态契约测试命令：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

## 许可证

OnTopReplica 使用 [MS-RL（Microsoft Reciprocal License）](https://github.com/LorenzCK/OnTopReplica/blob/master/LICENSE) 许可证。原始项目作者为 Lorenz Cuno Klopfenstein。
