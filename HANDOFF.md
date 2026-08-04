# OnTopReplica recall-v3.5.4.2 交接

## 当前状态

- 工作区：`G:\Codex\OnTopReplica_recall`
- 分支：`recall-v3.5.4.2`
- 阶段性主提交：`996b787e0ec1522e8c7bad9d34a95f8780516485`（`Implement recall v3.5.1 monitor workflow`）
- 上一正式补丁提交：`1eabe9c1c4038d248b97f96aec1cab3dd569721b`（`Release recall v3.5.4.1 position-lock indicator`）
- 软件对外名称：`OnTopReplica`
- 当前补丁版本：用户配置改为固定保存在 `%LOCALAPPDATA%\OnTopReplica\user.config`；当前机器对应 `C:\Users\Administrator\AppData\Local\OnTopReplica\user.config`；程序集和文件版本为 `3.5.4.2`。

上一正式发布页：[recall-v3.5.4.1](https://github.com/shawdon2024-coder/OnTopReplica/releases/tag/recall-v3.5.4.1)。本次发布目标为 `recall-v3.5.4.2` 分支、同名标签和 GitHub Release（发行版），旧分支、旧标签和旧发布保持不动。

仓库默认分支仍为 `recall-v3.5.1`。发布只使用用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。

## recall-v3.5.4.2 增量改动

- 固定路径：新增 `FixedPathSettingsProvider`，所有用户配置统一读写 `%LOCALAPPDATA%\OnTopReplica\user.config`，不再随 EXE 解压目录或程序版本生成新副本。
- 旧配置迁移：固定文件不存在时，先使用当前版本旧路径；如果该路径尚未生成，则只在旧的 `OnTopReplica.exe_*` 目录中选择最后修改的 `user.config` 迁移。
- 防覆盖：固定路径已有配置时不执行迁移，不合并或覆盖用户现有文件。
- 格式兼容：继续使用原有 `<userSettings>` XML 结构；字符串、窗口坐标以及 `SavedRegions`、`SavedMonitorLayouts` 等 XML 配置保持兼容。
- 写入安全：保存时先写临时文件，再使用同盘替换，降低程序中断造成配置文件损坏的风险。
- 回归保护：新增 `tests/FixedPathSettingsProviderRoundTrip.ps1`，覆盖旧配置选择、迁移、防覆盖、字符串、坐标、XML 和单项更新保留行为；静态契约同步覆盖固定路径和 v3.5.4.2 版本。
- 发布说明：README 和 GitHub Release（发行版）只记录 v3.5.4.2 相对 v3.5.4.1 的本次增量，GitHub 发布说明采用英文在前、`---` 分隔、中文在后的双语格式。

## 本次验证

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\FixedPathSettingsProviderRoundTrip.ps1
```

结果：通过，输出 `Fixed-path settings provider round-trip passed.`；覆盖迁移、防覆盖和实际 `ApplicationSettingsBase` XML/坐标往返。

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Clean,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`；文件版本和产品版本均为 `3.5.4.2`。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示，没有空白错误。

便携包：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.4.2-portable.zip`

结果：已独立解压并逐文件比对，共 7 个运行文件，与打包目录的 SHA-256 全部一致；没有缺失、多余或哈希不一致文件。ZIP 大小为 416,229 字节，SHA-256 为 `271DE60D40329FF74472A4DDE231A27BC702E9E4E6E7A1D19DFBDC03A4EFB658`。

## 发布约定

- 只交付 `OnTopReplica-recall-v3.5.4.2-portable.zip` 轻量免安装压缩包，不构建或提交 `.vdproj` 安装器。
- 压缩包包含 Release 输出的 EXE、配置文件、依赖 DLL、许可证/鸣谢、`zh` 和 `zh-TW` 资源；排除其他不可选语言、PDB、XML 文档、源码、安装器和中间目录。
- 新分支和 tag（标签）均为 `recall-v3.5.4.2`；保留现有 `recall-v3.5.1` 至 `recall-v3.5.4.1` 的分支、标签和发布页。
- 便携 ZIP 保存在仓库外，不提交二进制发布物到 Git。

## 遗留风险

- 本轮未启动 GUI（图形界面）程序；固定配置文件将在用户首次运行 v3.5.4.2 时创建，并迁移机器上最后使用的旧配置。
- 多份历史配置不会合并，只选择最后修改的一份，避免不同旧副本之间相互覆盖。
- 如果固定路径已存在 `user.config`，程序会保留该文件并跳过迁移；需要恢复其他历史副本时必须由用户手动选择。
- `.vdproj` 安装项目不是本次目标，未构建也不会被打包。
