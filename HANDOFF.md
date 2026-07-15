# OnTopReplica recall-v3.5.2 交接

## 当前状态

- 工作区：`G:\Codex\OnTopReplica_recall`
- 分支：`recall-v3.5.2`
- 阶段性主提交：`996b787e0ec1522e8c7bad9d34a95f8780516485`（`Implement recall v3.5.1 monitor workflow`）
- 软件对外名称：`OnTopReplica`
- 当前补丁版本：已修复锁定窗口强拖残影，并增加监视窗口青色选中框；程序集和文件版本已升为 `3.5.2.0`。

上一正式发布页：[recall-v3.5.1](https://github.com/shawdon2024-coder/OnTopReplica/releases/tag/recall-v3.5.1)。本次代码发布目标为 `recall-v3.5.2` 分支和同名标签，旧分支、旧标签和旧发布保持不动。

仓库当前默认分支仍为 `recall-v3.5.1`；`recall-v3.5.2` 推送后可作为新的补丁版本源码分支。软件对外名称继续保持 `OnTopReplica`。

## recall-v3.5.2 后续修复

- 锁定拖动：位置锁定时在 Windows 进入原生移动循环前拦截标题栏拖动，不再依赖移动后回弹，避免强拖产生瞬时残影。
- 选中框：左键点击监视窗口后绘制青色 EVE 强调线框；切换到对应目标窗口时保留，切换到无关窗口、目标被移除或监视窗口关闭时清除。
- 单选状态：多个监视窗口之间只保留一个青色选中框。
- 回归保护：扩展 `tests/MainControlPanelContract.ps1`，覆盖锁定拖动入口、选中框绘制和前台窗口状态判断。
- 版本：`AssemblyVersion`、`AssemblyFileVersion` 和 `ApplicationVersion` 更新到 `3.5.2` 系列；上游基础版本说明仍保持 OnTopReplica v3.5.1。
- 发布说明：README 的 `recall-v3.5.2 的改动` 只记录相对 `recall-v3.5.1` 新增的两项修复，历史功能保留在上方重点功能中，不在补丁说明里重复。

## 本次验证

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

便携包：`G:\Codex\OnTopReplica_recall-release\OnTopReplica-recall-v3.5.2-portable.zip`

结果：已独立解压并逐文件比对，共 18 个运行文件，与 Release 输出的 SHA-256 全部一致；没有缺失、多余或哈希不一致文件，也未包含 `.pdb`、`.xml`、安装器或中间目录。ZIP 大小为 494,785 字节，SHA-256 为 `22BDBDF41EA34CDDE143656A4A85B7CCC1AF51CD1B45E488B0A4D35814134E4F`。

## 发布约定

- 只交付 `OnTopReplica-recall-v3.5.2-portable.zip` 便携压缩包，不构建或提交 `.vdproj` 安装器。
- 压缩包包含 Release 输出的 EXE、配置文件、依赖 DLL、许可证/鸣谢和语言资源；排除 PDB、XML 文档、源码、`obj/bin` 中无关产物和安装器项目。
- 新 tag（标签）：`recall-v3.5.2`；本地和远端均已确认同名标签不存在。
- 当前 `origin` 仍是 `https://github.com/LorenzCK/OnTopReplica.git`（官方上游）；发布只使用 `publish` 远端 `https://github.com/shawdon2024-coder/OnTopReplica.git`，不向官方上游推送。

## 遗留风险

- 静态契约、Release 构建和便携包逐文件验证均通过；用户已确认本次两个运行问题改到位，但 GUI 自动化仍未覆盖全部 DPI 和多屏场景。
- `.vdproj` 安装项目不是本次目标，未构建也不会被打包。
