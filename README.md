# Lucky Dial · 幸运调节器

**English** · [简体中文](README.zh-CN.md) · [Download with BepInEx · Windows x64](https://github.com/Nore07/LuckyDial/releases/latest/download/LuckyDial-Full-win-x64.zip) · [Releases](https://github.com/Nore07/LuckyDial/releases)

A bilingual BepInEx mod for **Gamble With Your Friends**. Adjust the assist chance for nine machines from one in-game panel. Host a game, open the panel with **F8**, and press **F5** to switch between English and Simplified Chinese.

Use in single player or private rooms where everyone agrees. The default scope is **Host only**. Shared balances and round results may still affect other players.

## Install or update

| Choose one ZIP | When to use it |
| --- | --- |
| **[Full package · Windows x64](https://github.com/Nore07/LuckyDial/releases/latest/download/LuckyDial-Full-win-x64.zip)** | First install. Includes [BepInEx 5.4.23.6](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6) and Lucky Dial. |
| [Plugin only](https://github.com/Nore07/LuckyDial/releases/latest/download/LuckyDial-win-x64.zip) | BepInEx 5 is already installed or you are updating Lucky Dial. |

1. Exit the game. In Steam, browse the game's local files.
2. Extract the **contents** of the full ZIP directly into the folder containing `Gamble With Your Friends.exe`. Check that `winhttp.dll` is next to the EXE. No separate loader download is needed.
3. Start the game, host a room and press **F8**.

If you already have BepInEx 5, copy only `BepInEx/plugins/LuckyDial/LuckyDial.dll` from the plugin ZIP to that same relative path. Keep your configuration. If another loader uses `winhttp.dll` or `doorstop_config.ini`, do not overwrite those files.

## Controls

| Key | Action |
| --- | --- |
| F8 | Show or hide the panel |
| F7 | Enable or disable all assists |
| F5 | Switch English / 简体中文 while the panel is open |
| F6 | Switch Host only / Whole room while the panel is open |
| ↑ / ↓ | Select a machine |
| ← / → | Change its chance by 5 percentage points. Set to 0% to disable it. |

On first launch, Chinese system locales select Simplified Chinese. Other locales use English. F5 saves your preference in `BepInEx/config/local.gwyf.luckydial.cfg`. Set `Language = Auto` while the game is closed to restore automatic selection.

## What the percentage means

In Hi-Lo, a 10% assist on a 50/50 bet changes the expected win rate to about 55%. A 100% setting cannot guarantee profit on every machine. Adjust the settings before betting. Disabling assists cannot reverse a result already generated.

| Machine | What an assist does | Default |
| --- | --- | ---: |
| Slots | Tries to form a profitable line if no natural line landed | 20% |
| Hi-Lo | Moves a losing roll to your chosen side | 20% |
| Crash | Can delay an early crash to 2.05–3×. Cash out manually. | 20% |
| Money Wheel | Tries to match your chosen color | 20% |
| Roulette | Looks for a number that pays more than your total bets | 20% |
| Minesweeper | Moves a mine to an unopened safe tile, keeping the mine count | 10% |
| Dragon Tower | Moves the egg to another tile on the same floor | 10% |
| Crossy Road | Gives each losing step its own chance to succeed | 10% |
| Wheel of Fortune | Tries to improve losing spins while preserving profits and free spins | 10% |

## Troubleshooting

- If F8 does nothing, try Fn + F8. Check `BepInEx/LogOutput.log` for `Lucky Dial` and make sure there is only one copy of the plugin.
- To uninstall, exit the game and remove `BepInEx/plugins/LuckyDial/LuckyDial.dll`. The game may have saved previous winnings.
- Offline tests cover logic and game bindings. Multiplayer synchronization still needs live testing. [Report issues](https://github.com/Nore07/LuckyDial/issues/new/choose) with redacted logs.

[Build and test](CONTRIBUTING.md) · [Changelog](CHANGELOG.md) · [Source](src)

Unofficial community mod for the Steam Windows x64 Mono build. Not affiliated with the game's developers.
