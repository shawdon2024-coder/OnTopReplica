# OnTopReplica recall-v3.5.4 交接

## 当前状态

- 工作区：`G:\Codex\OnTopReplica_recall`
- 分支：`recall-v3.5.4`
- 阶段性主提交：`996b787e0ec1522e8c7bad9d34a95f8780516485`（`Implement recall v3.5.1 monitor workflow`）
- 上一正式补丁提交：`8bf37787ed1c3c64e7e6614a6d4c41446c207815`（`Release recall v3.5.3 follow-up fixes`）
- 软件对外名称：`OnTopReplica`
- 当前补丁版本：已取消程序启动后的自动联网更新检查，避免失效的 CodePlex 更新源阻塞主界面；程序集和文件版本为 `3.5.4.0`。

上一正式发布页：[recall-v3.5.3](https://github.com/shawdon2024-coder/OnTopReplica/releases/tag/recall-v3.5.3)。本次发布目标为 `recall-v3.5.4` 分支、同名标签和 GitHub Release（发行版），旧分支、旧标签和旧发布保持不动。

仓库默认分支仍为 `recall-v3.5.1`。发布只使用用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。

## recall-v3.5.4 增量改动

- 启动联网：删除 `Program.Application_Idle` 中的自动 `Update.CheckForUpdate()` 调用，主控制面板显示后不再自动访问失效的 CodePlex 更新源。
- 兼容范围：保留 `UpdateManager` 初始化、更新完成事件和关于页面的手动检查入口，不改监视窗口、DWM 缩略图或菜单逻辑。
- 回归保护：扩展 `tests/MainControlPanelContract.ps1`，禁止启动代码重新加入自动更新调用，并将版本契约更新为 v3.5.4。
- 发布说明：README 和 GitHub Release（发行版）只记录 v3.5.4 相对 v3.5.3 的本次增量，GitHub 发布说明采用英文在前、中文在后的双语格式。

## 本次验证

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Clean,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`；文件版本和产品版本均为 `3.5.4.0`。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示，没有空白错误。

便携包：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.4-portable.zip`

结果：已独立解压并逐文件比对，共 7 个运行文件，与 Release 输出的 SHA-256 全部一致；没有缺失、多余、哈希不一致或禁止文件。ZIP 大小为 412,763 字节，SHA-256 为 `622464D9F9FC78B0A3D7945549AB4DF7B1358D14F7EE6BA2CCC8C9F90807621B`。

## 发布约定

- 只交付 `OnTopReplica-recall-v3.5.4-portable.zip` 轻量免安装压缩包，不构建或提交 `.vdproj` 安装器。
- 压缩包包含 Release 输出的 EXE、配置文件、依赖 DLL、许可证/鸣谢、`zh` 和 `zh-TW` 资源；英语资源已内置在 EXE 中。排除其他不可选语言、PDB、XML 文档、源码、安装器和中间目录。
- 新分支和 tag（标签）均为 `recall-v3.5.4`；保留现有 `recall-v3.5.1`、`recall-v3.5.2`、`recall-v3.5.3` 分支、标签和发布页。
- 便携 ZIP 保存在仓库外，不提交二进制发布物到 Git。

## 遗留风险

- 静态契约和构建不能替代三开 EVE 后的 GUI（图形界面）人工启动检查，实际启动响应仍以用户实机观察为准。
- 关于页面的手动更新检查仍指向上游遗留的 CodePlex 地址，用户主动点击时可能失败；它不再在程序启动时自动执行。
- `.vdproj` 安装项目不是本次目标，未构建也不会被打包。
