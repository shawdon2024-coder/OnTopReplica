# OnTopReplica recall-v3.5.1 Handoff

## 当前状态

- 分支：`recall-v3.5.1`
- 基础版本：`v3.5.1`
- 软件名称：继续保持 `OnTopReplica`
- 当前目标：把 recall-v3.5.1 的阶段性改动统一提交。

## 已完成范围

- 单实例启动：第二个实例向已有主窗口发送显示请求后退出。
- 托盘行为：主窗口关闭时隐藏到托盘，托盘保留显示界面、设置、退出。
- 主控制 UI：主窗口改为控制面板，用于新增监视窗口、打开设置、退出程序。
- 多监视窗口：监视内容迁移到独立 `MonitorForm`，支持多个监视窗口。
- 菜单与配置：窗口过滤、区域配置、监视窗口布局配置、配置重命名/删除管理。
- EVE 风格 UI：主控制面板、监视窗口标题栏/边框、菜单深色渲染。
- 回修项：
  - 分组切换复用同一监视窗口，避免反复新建窗口。
  - 目标窗口销毁后分发到监视窗口处理。
  - 启动参数作用到监视窗口，而不是只作用到控制面板。
  - 退出时保存最后监视窗口的位置、尺寸、目标和视觉边框状态。
  - 监视窗口区域选择后避免占位覆盖层遮住画面。
  - 监视窗口默认不显示 Windows 原生窗口边缘，移除右键菜单中的窗口边缘开关。

## 提交前验证

已在当前工作区重新执行：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
git diff --check
```

结果：通过；仅有 Git 的 LF/CRLF 换行提示，没有空白错误。

```powershell
rg -n "WatchFrame|ZenCrop|OnTopReplica_recall" src
```

结果：无命中。

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' 'G:\Codex\OnTopReplica_recall\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`。

## 遗留风险

- 本次提交前只重新验证了主程序项目 `OnTopReplica.csproj` 的 Release 构建；`.vdproj` 安装项目没有通过命令行 MSBuild 验证。
- GUI 自动化验收仍不完整，建议人工复测托盘菜单、多个监视窗口、拖动/缩放、右键菜单、区域保存/应用、布局保存/应用和多屏/DPI 场景。
- `git diff --check` 仍会打印 LF/CRLF 换行提示，这是当前工作区换行策略提示，不是空白错误。
