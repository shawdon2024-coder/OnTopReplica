# OnTopReplica

`recall-v3.5.2` 是基于 OnTopReplica v3.5.1 的补丁版本。软件对外名称仍为 **OnTopReplica**。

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

## recall-v3.5.2 的改动

- 单实例启动：再次启动时会请求已有主窗口显示，不会重复创建程序实例。
- 托盘与主控面板：关闭主控面板会隐藏到通知区域；托盘菜单提供显示界面和退出；主控面板可新增监视窗口、打开设置或查看关于信息。
- 多监视窗口：每个监视窗口均为独立 `MonitorForm`（监视窗口窗体），可分别选择目标、拖动、缩放和保存布局；单击监视窗口可切换到目标窗口。
- 监视窗口布局：可保存和应用窗口的位置、尺寸、屏幕、标题及位置锁定状态；退出时会保存最近的监视窗口和主控面板位置。
- 菜单与区域：新增独立目标选择菜单；区域选择后会正确显示画面，不再被占位层遮挡。
- 兼容性回修：修复分组切换重复新建窗口、目标销毁后状态残留、启动参数作用对象错误、最小化目标的画面获取，以及自定义标题栏下缩略图坐标偏移等问题。
- 后续问题修复：位置锁定时会在 Windows 开始移动前拦截标题栏拖动，避免强拖产生瞬时残影；单击监视窗口会显示青色选中框，切换到无关程序后自动消失。
- EVE 风格界面：主控面板、监视窗口、设置/关于界面和相关菜单采用深色 EVE 风格；监视窗口默认不显示 Windows 原生边缘。
- 本地化：补充主控面板、监视窗口标题与提示文本的中英文、简体中文、繁体中文资源；默认语言跟随 Windows 显示语言。

## 免安装使用

本分支提供 **portable zip（便携压缩包）**，不提供 EXE 安装程序。

1. 获取 `OnTopReplica-recall-v3.5.2-portable.zip`。
2. 完整解压到任意普通文件夹。
3. 直接运行 `OnTopReplica.exe`。

请保留 `OnTopReplica.exe.config`、`WindowsFormsAero.dll` 和语言子目录，它们属于运行所需文件。无需管理员权限安装。

GitHub 源码分支：[recall-v3.5.2](https://github.com/shawdon2024-coder/OnTopReplica/tree/recall-v3.5.2)。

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
