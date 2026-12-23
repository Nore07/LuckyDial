Lucky Dial 1.3.0 | 幸运调节器
Windows x64 · Gamble With Your Friends · BepInEx 5.4.23.6
https://github.com/Nore07/LuckyDial

English
1. Close the game. In Steam, browse the game's local files.
2. Extract the contents of LuckyDial-Full-win-x64.zip directly next to
   Gamble With Your Friends.exe. No separate BepInEx download is needed.
3. Check that winhttp.dll is next to the EXE and the plugin is at the path below.
4. Start the game, host a room and press F8. With the panel open, F5 switches
   languages and F6 changes scope. F7 toggles assists. Use the arrow keys to adjust.

Already have BepInEx 5? Copy only the plugin DLL to the path below.
If another loader uses winhttp.dll or doorstop_config.ini, do not overwrite it.
To remove Lucky Dial, close the game and remove only the plugin DLL.
Use in solo play or private rooms with everyone's agreement. Multiplayer sync
still needs live testing.

简体中文
1. 退出游戏，在 Steam 中浏览本地文件。
2. 把整合包内的全部内容直接解压到 Gamble With Your Friends.exe 所在目录。
   无需另装 BepInEx，也不要多套一层与压缩包同名的文件夹。
3. 确认 winhttp.dll 和游戏 EXE 同级，插件位于下方路径。
4. 启动游戏并创建房间。按 F8 打开面板，F5 切换语言，F6 切换作用范围，
   F7 开关辅助，上下键选择机台，左右键调整数值。

已有 BepInEx 5 时只需复制下方插件 DLL。若其他加载器已占用 winhttp.dll
或 doorstop_config.ini，请勿覆盖。卸载本插件时请退出游戏，仅移走插件 DLL。
请在单人或全员同意的私人房间使用。多人同步仍待实机验证。

Plugin / 插件路径
BepInEx/plugins/LuckyDial/LuckyDial.dll

Third-party notices / 第三方组件
https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6
LuckyDial-Licenses/ contains the licenses for the bundled dependencies and
the corresponding source for the unmodified UnityDoorstop 4.6.0 (winhttp.dll).
LuckyDial-Licenses/ 包含依赖许可和原版 UnityDoorstop 4.6.0 对应源码。
https://github.com/NeighTools/UnityDoorstop/tree/v4.6.0
