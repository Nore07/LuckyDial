# 参与开发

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

安装、配置和回退方法见 [README](README.md)。
