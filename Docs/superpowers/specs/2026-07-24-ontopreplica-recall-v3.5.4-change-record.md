# OnTopReplica recall-v3.5.4 Change Record

日期：2026-07-24

## 改动原因

用户在三开 EVE Online 后启动 OnTopReplica 时，主控制面板虽然已经显示，但鼠标持续转圈约 10 至 20 秒，“新建窗口”等按钮无法操作。程序日志显示主界面在 `10:16:20` 完成显示，自动更新检查在 `10:16:29` 因失效的 CodePlex 更新源返回 `502`，期间没有创建监视窗口或注册 EVE DWM 缩略图。

启动代码在 WinForms UI（界面）线程的 `Application.Idle` 事件中调用 `HttpWebRequest.BeginGetResponse`。该方法在进入异步阶段前仍可能同步完成 DNS、代理检测和 TCP 连接，因此旧更新源和系统负载会让主界面短时间无法响应。

本次增量使用新的补丁版本 `recall-v3.5.4`，不覆盖已有分支、标签、压缩包或 GitHub Release（发行版）。软件对外名称继续保持 `OnTopReplica`，上游基础版本仍为 OnTopReplica v3.5.1。

## 涉及文件

- `src/OnTopReplica/Program.cs`：取消程序启动时自动调用更新检查。
- `src/OnTopReplica/Properties/AssemblyInfo.cs`、`src/OnTopReplica/OnTopReplica.csproj`：版本更新为 `3.5.4` 系列。
- `tests/MainControlPanelContract.ps1`：禁止启动代码自动联网检查，并更新 v3.5.4 版本契约。
- `README.md`：只记录 v3.5.4 相对 v3.5.3 的增量变化和新便携包名称。
- `HANDOFF.md`、本文件：同步原因、修复范围、验证结果、便携包信息和发布约定。

## 修复方案

- 保留 `UpdateManager` 创建和更新完成事件绑定，保证关于页面现有代码仍可使用更新管理器。
- 删除 `Program.Application_Idle` 中的 `Update.CheckForUpdate()` 调用，使主界面显示后不再自动访问网络。
- 保留关于页面由用户主动触发的手动更新入口；本次不改更新框架、不引入依赖，也不触碰监视窗口、DWM 或菜单路径。
- 增加静态契约，确保启动代码不再出现自动更新调用。

## 验证命令和结果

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

## 便携包

文件：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.4-portable.zip`

- 大小：412,763 字节
- SHA-256：`622464D9F9FC78B0A3D7945549AB4DF7B1358D14F7EE6BA2CCC8C9F90807621B`
- 独立解压文件数：7
- EXE 文件版本和产品版本：`3.5.4.0`
- 校验结果：解压文件与 Release 输出逐一 SHA-256 一致；没有缺失、多余或哈希不一致文件；未包含其他语言、PDB、XML、源码、安装器或中间目录。

## 发布范围和风险

- 新分支和标签使用 `recall-v3.5.4`；保留现有版本的分支、标签和 GitHub Release。
- GitHub 发布说明只记录 v3.5.4 相对 v3.5.3 的增量，并采用英文在前、中文在后的双语格式。
- 代码只推送到用户 Fork（派生仓库）的 `publish` 远端，不向官方上游 `origin` 推送。
- 便携 ZIP 保存在仓库外并作为 GitHub Release 附件上传，不提交到 Git；包内只保留英语主体和 `zh`、`zh-TW` 中文资源。
- 静态契约和构建不能替代三开 EVE 后的 GUI 人工启动检查；未由 Codex 启动桌面程序。
- 关于页面的手动更新检查仍指向上游遗留的 CodePlex 地址，用户主动点击时可能失败；它不会再在程序启动时自动执行。
