# Lucky Dial · 幸运调节器

[English](README.md) · **简体中文** · [下载整合包 · Windows x64](https://github.com/Nore07/LuckyDial/releases/latest/download/LuckyDial-Full-win-x64.zip) · [版本发布](https://github.com/Nore07/LuckyDial/releases)

《梭哈吧朋友》（Gamble With Your Friends）的双语 BepInEx 模组。按 **F8** 打开面板，分别调节 9 种机台的补救概率。按 **F5** 切换中英文。默认仅作用于房主发起的游戏。

适合单人或参与者都同意使用模组的私人房间。共享筹码和同一轮的结算可能影响其他玩家。插件不会直接编辑存档，游戏仍可能保存本局收益。

## 安装与更新

| 选择一个压缩包 | 适用情况 |
| --- | --- |
| **[整合包 · Windows x64](https://github.com/Nore07/LuckyDial/releases/latest/download/LuckyDial-Full-win-x64.zip)** | 首次安装，内含 [BepInEx 5.4.23.6](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6) 和幸运调节器。 |
| [仅插件](https://github.com/Nore07/LuckyDial/releases/latest/download/LuckyDial-win-x64.zip) | 已有 BepInEx 5，或只想更新插件。 |

1. 退出游戏，在 Steam 中浏览本地文件，找到 `Gamble With Your Friends.exe`。
2. 把**整合包内的全部内容**直接解压到游戏 EXE 所在目录。确认 `winhttp.dll` 和 EXE 同级，无需另装加载器。
3. 启动游戏，创建房间，按 **F8** 打开面板。

已有 BepInEx 5 时，从仅插件包中复制 `BepInEx/plugins/LuckyDial/LuckyDial.dll` 到游戏目录下的相同路径，保留原有配置。若其他加载器已占用 `winhttp.dll` 或 `doorstop_config.ini`，请勿覆盖。

## 从源码安装（可选）

需要 Windows x64、Steam 版游戏（Unity Mono）、Windows PowerShell 5.1 或 PowerShell 7，以及 .NET Framework 4.x 自带的 C# 编译器。

1. 退出游戏。若未安装 BepInEx，从 [BepInEx 5.4.23.6](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6) 下载 Windows x64 压缩包，解压到游戏根目录。确认 `BepInEx\core\BepInEx.dll` 存在。
2. [下载源码 ZIP](https://github.com/Nore07/LuckyDial/archive/refs/heads/main.zip) 并解压，或用 Git 克隆仓库。在包含 `build.ps1` 的目录打开 PowerShell，把下面的示例路径换成包含游戏 EXE 的文件夹。
3. 运行以下命令。脚本先编译并执行离线测试，通过后才安装插件。

```powershell
$game = 'D:\SteamLibrary\steamapps\common\Gamble With Your Friends'
.\build.ps1 -GameDir $game -Install
```

启动游戏并创建房间。看到「仅房主 · 生效中」后即可使用。如果只想编译，省略 `-Install`，输出位于 `artifacts\LuckyDial.dll`。仓库不包含游戏文件、BepInEx 或个人配置。

## 游戏内操作

| 按键 | 功能 |
| --- | --- |
| F8 | 显示或隐藏面板，隐藏后设置仍然有效 |
| F7 | 开关全部辅助 |
| F5 | 面板打开时切换简体中文和英文 |
| F6 | 在面板中切换「仅房主」和「全房间」 |
| ↑ / ↓ | 选择机台 |
| ← / → | 每次调整 5 个百分点，设为 0% 可单独停用 |

中文系统首次启动使用简体中文，其他系统默认英文。设置自动保存在 `BepInEx\config\local.gwyf.luckydial.cfg`。退出游戏后改为 `Language = Auto` 可恢复自动识别。请在下注前选择范围，已经生成的结果不会因关闭辅助而撤销。

## 补救概率怎么算

假设猜大小原本的胜率为 50%，补救概率设为 10%，那么约有 5% 的全部回合会从输变赢，最终胜率约为 55%。不同机台受可用结果、倍率和玩家操作影响，100% 补救也不保证盈利。

| 机台 | 触发时的处理 | 首次默认值 |
| --- | --- | ---: |
| 老虎机 | 没有自然连线时，尝试找到可盈利的转轴组合 | 20% |
| 猜大小 | 将猜错的点数移到所押的一侧 | 20% |
| 火箭 | 尝试将过低的爆点延至 2.05～3 倍，仍需自己提现 | 20% |
| 彩色转盘 | 尝试对准所选颜色 | 20% |
| 轮盘赌 | 根据所有押注尝试找到总派彩超过总押注的号码 | 20% |
| 扫雷 | 将踩中的雷移到未翻开的安全格，维持雷数 | 10% |
| 龙塔 | 将点中的龙蛋移到本层其他格 | 10% |
| 过马路 | 每步单独判定，尝试避免本步失败 | 10% |
| 幸运大转盘 | 保留盈利格和重转，尝试改善其他结果 | 10% |

## 开发与验证

[Plugin.cs](src/Plugin.cs) 负责双语面板、房主判断和 Harmony 补丁，[Odds.cs](src/Odds.cs) 实现概率和结果选择。两套测试都可以在 Windows PowerShell 中运行。[更新记录](CHANGELOG.md) · [贡献指南](CONTRIBUTING.md)

| 命令 | 检查内容 | 需要游戏和 BepInEx |
| --- | --- | --- |
| ` .\test.ps1 -LogicOnly ` | 概率边界、房主范围、机台判定及固定种子模拟 | 否 |
| ` .\test.ps1 -GameDir $game ` | 上述检查、插件编译、补丁生成、游戏字段和面板条目 | 是 |

可通过 `-GameDir` 或环境变量 `GWYF_GAME_DIR` 指定游戏目录。若均未指定，脚本会在项目上一级查找游戏。

**1.3.0 已通过离线测试，尚未完成多人实机同步验证。** 游戏更新可能改变方法或字段，升级后建议先重新测试。

## 停用与排查

- 临时关闭用 F7。彻底卸载请退出游戏，移走 `BepInEx\plugins\LuckyDial\LuckyDial.dll`，其他模组不受影响。
- 通过脚本更新已有插件时，上一版会备份到项目的 `artifacts\LuckyDial.previous.bak`。需要回退时先退出游戏，将备份复制回插件目录并改名为 `LuckyDial.dll`。
- 面板没有出现时，在 `BepInEx\LogOutput.log` 中搜索 `Lucky Dial`。[反馈问题](https://github.com/Nore07/LuckyDial/issues/new/choose)时请去掉日志中的账号、路径和房间信息。

本项目为非官方玩家模组，与游戏开发商无隶属关系。
