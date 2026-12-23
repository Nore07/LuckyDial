# Contributing · 参与开发

Use Windows x64, PowerShell 5.1 or 7, and the .NET Framework 4.x compiler. The full build requires a local Steam copy of the game with BepInEx 5 installed. Set `GWYF_GAME_DIR` or pass `-GameDir` explicitly. The default is the parent of this repository.

```powershell
$game = 'D:\SteamLibrary\steamapps\common\Gamble With Your Friends'
.\test.ps1 -LogicOnly
.\test.ps1 -GameDir $game
.\build.ps1 -GameDir $game -Install
.\package.ps1 -GameDir $game
.\packaging\bundle.ps1
```

The logic tests run without game files. Omit `-Install` to build without installing. Packaging runs the full tests and produces `artifacts/LuckyDial-win-x64.zip`.

The last command uses that ZIP to build `artifacts/LuckyDial-Full-win-x64.zip`. It downloads the official BepInEx archive, licenses and Doorstop source, checks pinned SHA-256 hashes and verifies the extracted bundle. It requires network access and works independently of the game installation.

Branch from `main`. Keep configuration keys stable, update both languages and add regression tests. Describe the tested versions, machine, hosting scope and any unverified behavior in your pull request. Do not upload game binaries, saves, credentials or unredacted logs.

## 中文开发说明

在 Windows x64 使用 PowerShell 5.1 或 7 以及 .NET Framework 4.x 编译器。完整测试、编译和插件打包需要本机游戏和 BepInEx 5。省略 `-Install` 则只编译。`package.ps1` 生成 `artifacts/LuckyDial-win-x64.zip`。

最后一条命令以插件包为输入，联网下载官方加载器、许可和 Doorstop 源码，校验 SHA-256 并验证解压结果，生成 `artifacts/LuckyDial-Full-win-x64.zip`。此步无需本机游戏。

## 复现问题

先记录游戏版本、插件版本、BepInEx 版本、机台、房间模式和概率设置。在单人房间或所有参与者同意的测试房间复现。请勿上传游戏程序集、存档、完整日志或包含账号信息的截图。

## 修改与验证

从 `main` 新建分支，每次提交聚焦一个改动。概率逻辑放在 `src/Odds.cs`，Unity 和 Harmony 相关逻辑放在 `src/Plugin.cs`。保留已有配置键，避免升级后重置玩家设置。

1. 修改概率逻辑时，在 `tests/LogicTests.cs` 增加固定种子的测试，覆盖 0%、100%、正常获胜和无法补救的情况。
2. 修改机台或游戏接口时，更新 `tests/IntegrationTests.cs` 中的绑定检查，并使用自己的游戏副本完成完整测试。
3. 在拉取请求中说明测试环境、已验证的行为和仍待确认的场景。多人同步需要用不同客户端实测。

```powershell
.\test.ps1 -LogicOnly
.\test.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\Gamble With Your Friends'
```

更新面板时请同步维护两种语言。安装、配置和回退方法见 [中文说明](README.zh-CN.md)。
