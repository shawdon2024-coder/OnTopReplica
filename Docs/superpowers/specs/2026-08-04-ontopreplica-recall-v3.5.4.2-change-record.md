# OnTopReplica recall-v3.5.4.2 Change Record

日期：2026-08-04

## 改动原因

OnTopReplica 使用 .NET Framework 默认的 `LocalFileSettingsProvider` 保存用户配置。默认路径包含 EXE 所在位置生成的哈希和程序集版本，因此免安装包换解压目录或版本升级后会生成新的 `user.config`，机器上已经出现多份彼此独立的配置副本。

本次增量使用补丁版本 `recall-v3.5.4.2`，只调整用户配置的存档路径和首次迁移行为，不改变截图范围、窗口布局、语言、窗口状态等配置的含义，也不改监视窗口、DWM 缩略图或菜单行为。软件对外名称继续保持 `OnTopReplica`。

## 涉及文件

- `src/OnTopReplica/AppPaths.cs`：增加固定用户配置路径 `%LOCALAPPDATA%\OnTopReplica\user.config` 并确保目录存在。
- `src/OnTopReplica/FixedPathSettingsProvider.cs`：新增配置提供程序，负责固定路径读写、旧配置选择、首次迁移、防覆盖、XML 兼容和临时文件替换。
- `src/OnTopReplica/Properties/Settings.cs`：通过非生成的 partial class（分部类）为原有 `Settings` 绑定固定路径提供程序，避免直接修改生成器维护的 `Settings.Designer.cs`。
- `src/OnTopReplica/OnTopReplica.csproj`：加入新源码文件、`System.Configuration` 框架引用，并将应用版本更新为 `3.5.4.2`。
- `src/OnTopReplica/Properties/AssemblyInfo.cs`：程序集版本和文件版本更新为 `3.5.4.2`。
- `tests/MainControlPanelContract.ps1`：增加固定路径、迁移范围、提供程序绑定和 v3.5.4.2 版本契约。
- `tests/FixedPathSettingsProviderRoundTrip.ps1`：新增独立配置往返测试。
- `README.md`：只记录 v3.5.4.2 相对 v3.5.4.1 的增量变化和新便携包名称。
- `HANDOFF.md`、本文件：同步原因、修改范围、验证结果、便携包和发布约定。

## 修复方案

- 用户配置统一保存到 `%LOCALAPPDATA%\OnTopReplica\user.config`。在当前机器上解析为 `C:\Users\Administrator\AppData\Local\OnTopReplica\user.config`，属于无需管理员权限的用户可写目录。
- 固定文件不存在时，先检查当前 .NET 旧路径；如果新版本目录尚未生成，则仅扫描旧的 `OnTopReplica.exe_*` 配置目录并选择最后修改的 `user.config`。
- 固定路径已有配置时直接使用，不迁移、不合并也不覆盖。
- 配置仍使用与默认提供程序兼容的 `<configuration><userSettings>` XML 结构。XML 类型保存前移除内部 XML 声明，避免嵌套声明破坏文档。
- 保存时写入同目录临时文件，再使用 `File.Replace` 或首次 `File.Move` 完成替换。

## 验证命令和结果

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\MainControlPanelContract.ps1
```

结果：通过，输出 `Main control EVE UI contract passed.`

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\tests\FixedPathSettingsProviderRoundTrip.ps1
```

结果：通过，输出 `Fixed-path settings provider round-trip passed.`。测试覆盖：

- 旧配置文件复制到固定位置；
- 固定文件存在时禁止覆盖；
- 跨版本、跨 EXE 哈希目录选择最后修改的 OnTopReplica 配置；
- 原有 XML 配置和窗口坐标读取；
- `ApplicationSettingsBase.Save/Reload` 实际往返；
- 更新单个字符串设置时保留已有 XML 设置；
- 测试临时目录自动清理。

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe' '.\src\OnTopReplica\OnTopReplica.csproj' /t:Restore,Clean,Build /p:Configuration=Release /p:Platform='AnyCPU' /v:minimal
```

结果：通过，生成 `src\OnTopReplica\bin\Release\OnTopReplica.exe`；文件版本和产品版本均为 `3.5.4.2`。

```powershell
git diff --check
```

结果：通过；仅有 LF/CRLF 换行提示，没有空白错误。

真实程序集检查：`OnTopReplica.Properties.Settings` 的运行时提供程序为 `OnTopReplica.FixedPathSettingsProvider`；用假设的未来版本路径检查时，选择到当前机器最后修改的 v3.5.4.1 旧配置。

## 便携包

目标文件：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.4.2-portable.zip`

结果：已独立解压并逐文件校验，共 7 个运行文件；与打包目录逐一 SHA-256 一致，没有缺失、多余或哈希不一致文件。ZIP 大小为 416,229 字节，SHA-256 为 `271DE60D40329FF74472A4DDE231A27BC702E9E4E6E7A1D19DFBDC03A4EFB658`。压缩包只保留 EXE、配置、运行依赖、许可证/鸣谢以及 `zh`、`zh-TW` 资源，不包含 PDB、XML 文档、源码、安装器或中间目录。

## 发布范围和风险

- 新分支和标签使用 `recall-v3.5.4.2`，不覆盖已有版本的分支、标签或 GitHub Release（发行版）。
- GitHub 发布说明只记录 v3.5.4.2 相对 v3.5.4.1 的增量，采用英文在前、`---` 分隔、中文在后的双语格式。
- 代码只推送到用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。
- 便携 ZIP 保存在仓库外并作为 GitHub Release 附件上传，不提交二进制发布物到 Git。
- 本轮未启动 GUI；实际固定文件将在用户首次运行 v3.5.4.2 时创建。多份旧配置不会合并，只迁移最后修改的一份。
