# OnTopReplica recall-v3.5.3 交接

## 当前状态

- 工作区：`G:\Codex\OnTopReplica_recall`
- 分支：`recall-v3.5.3`
- 阶段性主提交：`996b787e0ec1522e8c7bad9d34a95f8780516485`（`Implement recall v3.5.1 monitor workflow`）
- 上一正式补丁提交：`f1e24f0083a9a3a300be689447cc043137aabd4f`（`Update v3.5.2 package checksum`）
- 软件对外名称：`OnTopReplica`
- 当前补丁版本：关于页面、DWM 抓图路径、右键菜单缩放和菜单资源释放已完成后续修正；程序集和文件版本为 `3.5.3.0`。

上一正式发布页：[recall-v3.5.2](https://github.com/shawdon2024-coder/OnTopReplica/releases/tag/recall-v3.5.2)。本次发布目标为 `recall-v3.5.3` 分支、同名标签和 GitHub Release（发行版），旧分支、旧标签和旧发布保持不动。

仓库默认分支仍为 `recall-v3.5.1`。发布只使用用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。

## recall-v3.5.3 增量改动

- 关于页面：用本地 EVE 分隔控件替代第三方黑字分隔标题，统一使用白色文字；关于图标使用实心圆点清晰显示小写 `i`。
- 抓图路径：移除监视窗口每 100 毫秒执行一次的 `PrintWindow` 连续抓图和相关计时器、位图缓存及窗口状态命令，恢复原版 DWM 缩略图路径。
- 右键菜单：主界面、监视窗口及任务托盘右键菜单使用 Windows 菜单字体的 1.2 倍字号，并由 WinForms 自动调整菜单尺寸；语言选择仍只显示简体中文、繁体中文和英语。
- 资源释放：监视窗口销毁时释放 5 个右键菜单和选中状态计时器；托盘退出时释放托盘菜单；放大的字体随所属菜单一同释放。
- 回归保护：扩展 `tests/MainControlPanelContract.ps1`，覆盖关于页面白字、小写 `i`、DWM 路径、20% 菜单缩放、资源释放和 v3.5.3 版本字段。
- 发布说明：README 的 `recall-v3.5.3 的改动` 只记录相对 `recall-v3.5.2` 的本次增量，不重复旧版本已经发布的功能和修复。

## 本次验证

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

便携包：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.3-portable.zip`

结果：已独立解压并逐文件比对，共 7 个运行文件，与 Release 输出的 SHA-256 全部一致；没有缺失、多余、哈希不一致或禁止文件。ZIP 大小为 412,759 字节，SHA-256 为 `3E84F788AA2B94D619948186BB1AE9698B5B00D836399B67280CA4DB5AB0218B`。

## 发布约定

- 只交付 `OnTopReplica-recall-v3.5.3-portable.zip` 轻量免安装压缩包，不构建或提交 `.vdproj` 安装器。
- 压缩包包含 Release 输出的 EXE、配置文件、依赖 DLL、许可证/鸣谢、`zh` 和 `zh-TW` 资源；英语资源已内置在 EXE 中。排除其他不可选语言、PDB、XML 文档、源码、安装器和中间目录。
- 新分支和 tag（标签）均为 `recall-v3.5.3`；保留现有 `recall-v3.5.1`、`recall-v3.5.2` 分支、标签和发布页。
- 便携 ZIP 保存在仓库外，不提交二进制发布物到 Git。

## 遗留风险

- 静态契约和构建不能替代全部 GUI（图形界面）人工检查；不同 DPI（显示缩放比例）下的菜单实际尺寸仍以用户实机观察为准。
- 恢复 DWM 路径后不再有自定义连续抓图负担，但 DWM 对部分硬件加速窗口的颜色呈现限制仍然存在。
- `.vdproj` 安装项目不是本次目标，未构建也不会被打包。
