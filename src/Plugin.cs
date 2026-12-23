using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LuckyDial
{
    [BepInPlugin(Id, "Lucky Dial", Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        const string Id = "local.gwyf.luckydial";
        const string Version = "1.3.0";
        static readonly System.Random rng = new System.Random();
        const int Mines = 5, Tower = 6, Road = 7, Fortune = 8;
        static ConfigEntry<string> language;
        static bool chinese;
        static string L(string en, string zh) { return chinese ? zh : en; }
        static string[] Names { get { return chinese ? PanelText.ChineseNames : PanelText.EnglishNames; } }
        static string[] Notes { get { return chinese ? PanelText.ChineseNotes : PanelText.EnglishNotes; } }
        static readonly string[] keys = { "Slots", "HiLo", "Crash", "MoneyWheel", "Roulette",
            "Minesweeper", "DragonTower", "CrossyRoad", "WheelOfFortune" };
        static readonly ConfigEntry<int>[] chances = new ConfigEntry<int>[keys.Length];
        static readonly bool[] ready = new bool[keys.Length];
        static readonly int[] hits = new int[keys.Length];
        static ConfigEntry<bool> master, wholeRoom;
        static string Scope { get { return wholeRoom.Value ? L("Whole room","全房间") : L("Host only","仅房主"); } }
        static string Title { get { return L("Lucky Dial","幸运调节器"); } }
        static string Status { get { return master.Value ? Scope : L("Off","已关闭"); } }
        static Plugin instance;
        Harmony harmony;
        bool show;
        int selected;
        float until;
        string toast;
        GUIStyle label;
        Font font;

        void Awake()
        {
            instance = this;
            language = Config.Bind("General", "Language", "Auto", new ConfigDescription(
                "F5 switches languages while the panel is open. 面板打开时按 F5 切换语言。",
                new AcceptableValueList<string>("Auto", "English", "Chinese")));
            var system = Application.systemLanguage;
            bool zh = system == SystemLanguage.Chinese || system == SystemLanguage.ChineseSimplified ||
                      system == SystemLanguage.ChineseTraditional;
            chinese = PanelText.UseChinese(language.Value, zh ? "zh" : System.Globalization.CultureInfo.CurrentUICulture.Name);
            master = Config.Bind("General", "Active", true, "Enable assistance as the host. 作为房主时启用辅助。");
            wholeRoom = Config.Bind("General", "WholeRoom", false, "Include other players when hosting. 同时对房间内其他玩家生效。");
            for (int i = 0; i < keys.Length; i++)
                chances[i] = Config.Bind("Chance", keys[i], i < Mines ? 20 : 10, new ConfigDescription(
                    "Assist chance in percent. 补救概率（百分比）。", new AcceptableValueRange<int>(0,100)));
            harmony = new Harmony(Id);
            ready[0] = Hook(typeof(Slots), "StartGame", "OnSlots") &&
                Hook(typeof(SlotReel), "ServerStartScrolling", "OnReel");
            ready[1] = Hook(typeof(HiLoGame), "RpcRollDice", "OnDice");
            ready[2] = Hook(typeof(Crash), "RaiseRoutine", "OnRocket");
            ready[3] = Hook(typeof(Wheel), "RpcSpinWheel", "OnWheel");
            ready[4] = ready[3] && Hook(typeof(RouletteWheel), "RpcSpinBallWheel", "OnBall");
            ready[Mines] = Hook(typeof(Minesweeper), "RevealTile", "OnMine");
            ready[Tower] = Hook(typeof(DragonTower), "OnPressButton", "OnTower");
            ready[Road] = Hook(typeof(CrossyRoad), "StepRoutine", "OnStep");
            ready[Fortune] = ready[3] && AccessTools.Method(typeof(WheelOfFortune), "HandleWheelStopped") != null;
            Logger.LogInfo("Lucky Dial " + Version + " loaded. F8 opens the panel.");
            Notice("F8  " + Title + "    /    " + Status);
        }
        bool Hook(Type type, string method, string prefix)
        {
            try
            {
                harmony.Patch(AccessTools.Method(type, method), prefix: new HarmonyMethod(typeof(Plugin), prefix));
                Logger.LogInfo("Loaded " + type.Name + "." + method);
                return true;
            }
            catch (Exception e) { Logger.LogError(e); return false; }
        }
        static bool Hosting()
        {
            return NetworkServer.active && NetworkServer.activeHost;
        }
        static bool Allow(GameBase game, int id)
        {
            if (!master.Value || !Hosting() || !game) return false;
            var player = (PlayerProfile)AccessTools.Field(typeof(GameBase), "interactingPlayer").GetValue(game);
            return Odds.CanApply(master.Value, NetworkServer.active, NetworkServer.activeHost, game.isServer,
                player != null, player && player.isLocalPlayer, wholeRoom.Value) && Odds.Trigger(chances[id].Value, rng);
        }
        static void Error(int id, Exception e)
        {
            ready[id] = false;
            instance.Logger.LogError(keys[id] + ": " + e);
            instance.Notice(Names[id] + L(" unavailable"," 暂不可用"));
        }
        static void OnMine(Minesweeper __instance, MinesweeperTile __0, List<MinesweeperTile> ___tiles,
            HashSet<int> ____mineIndexes, HashSet<int> ____revealedTiles, bool ____hasEnded)
        {
            try
            {
                if (!ready[Mines] || !__instance.isPlaying || ____hasEnded || !__0 || !Allow(__instance, Mines)) return;
                int pick = ___tiles.IndexOf(__0);
                if (Odds.MoveMine(___tiles.Count, pick, ____mineIndexes, ____revealedTiles, rng)) hits[Mines]++;
            }
            catch (Exception e) { Error(Mines, e); }
        }
        static void OnTower(DragonTower __instance, int __0, int __1, DragonTowerButton __2,
            int ____currentFloor, bool ____hasEnded)
        {
            try
            {
                if (!ready[Tower] || !__instance.isPlaying || ____hasEnded || __0 != ____currentFloor ||
                    !__2 || !Allow(__instance, Tower)) return;
                // Floor is a private nested type. Keep the egg on the same floor for RevealEggs.
                var floors = (System.Collections.IList)AccessTools.Field(typeof(DragonTower), "floors").GetValue(__instance);
                if (__0 < 0 || __0 >= floors.Count) return;
                object floor = floors[__0];
                var buttons = (List<DragonTowerButton>)AccessTools.Field(floor.GetType(), "buttons").GetValue(floor);
                if (!buttons.Contains(__2)) return;
                var egg = AccessTools.Field(floor.GetType(), "eggIndex");
                int old = (int)egg.GetValue(floor);
                int next = Odds.MoveEgg(buttons.Count, __1, old, rng);
                if (next == old || !buttons[next]) return;
                egg.SetValue(floor, next);
                hits[Tower]++;
            }
            catch (Exception e) { Error(Tower, e); }
        }
        static void OnStep(CrossyRoad __instance, int ____currentStep, ref float ____currentCrashChance, bool ____hasEnded)
        {
            try
            {
                if (!ready[Road] || !__instance.isPlaying || ____hasEnded || !Allow(__instance, Road)) return;
                // StepRoutine draws from a fresh per-step stream, then replaces the chance on success.
                var method = AccessTools.Method(typeof(GameBase), "GetSeededRandom");
                var stream = (System.Random)method.Invoke(__instance, new object[] { ____currentStep * 9999 });
                if (!Odds.WouldCrash(____currentCrashChance, stream.NextDouble())) return;
                ____currentCrashChance = 0f;
                hits[Road]++;
            }
            catch (Exception e) { Error(Road, e); }
        }
        static void OnDice(HiLoGame __instance, ref float __0, bool __1, HiLoSlider ___hiLoSlider)
        {
            try
            {
                if (ready[1] && Allow(__instance, 1) && ___hiLoSlider)
                {
                    float roll = Odds.Dice(__0, ___hiLoSlider.currentValue, __1, rng.NextDouble());
                    if (roll != __0) hits[1]++;
                    __0 = roll;
                }
            }
            catch (Exception e) { Error(1, e); }
        }
        static void OnRocket(Crash __instance, ref float __0, float ___maxPoint)
        {
            try
            {
                if (ready[2] && __0 < 2.05f && Allow(__instance, 2))
                {
                    float next = Odds.Rocket(__0, ___maxPoint, rng.NextDouble());
                    if (next > __0) hits[2]++;
                    __0 = next;
                }
            }
            catch (Exception e) { Error(2, e); }
        }
        sealed class Plan
        {
            public int seed, turns, next;
            public Slots machine;
            public bool counted;
            public Plan first;
        }
        static readonly Dictionary<SlotReel,Plan> plans = new Dictionary<SlotReel,Plan>();
        // StartGame starts the reel coroutine immediately. All reels launch before its first yield.
        static void OnSlots(Slots __instance, List<SlotReel> ___reels, List<SlotPattern> ___patterns,
            int ___spinCount, float ___spinDuration, float ___delayBetweenReels)
        {
            plans.Clear();
            try
            {
                if (!ready[0] || !Allow(__instance, 0) || ___spinDuration <= 0) return;
                var values = new List<int>();
                var sizes = new List<int>();
                var models = new List<Odds.Reel>();
                var jobs = new List<Plan>();
                var getRandom = AccessTools.Method(typeof(GameBase), "GetSeededRandom");
                for (int i=0; i<___reels.Count; ++i)
                {
                    var reel = ___reels[i];
                    float duration = ___spinDuration + i * ___delayBetweenReels;
                    int turns = ___spinCount + Mathf.RoundToInt(i * duration / ___spinDuration);
                    if (turns < 2 || reel.symbols.Length < 2 || reel.atlas.Length == 0) return;
                    var stream = (System.Random)getRandom.Invoke(__instance, new object[] { i*10000 });
                    int input = stream.Next(int.MinValue, int.MaxValue);
                    var model = new Odds.Reel(reel.symbols.Length, turns, reel.atlas.Length);
                    models.Add(model);
                    jobs.Add(new Plan { seed = input, turns = turns, next = input, machine = __instance });
                    foreach (int value in model.Read(input)) { values.Add(value); sizes.Add(reel.atlas.Length); }
                }
                var lines = new List<List<int>>();
                var factors = new List<float>();
                foreach (var pattern in ___patterns)
                {
                    lines.Add(pattern.GetPatternIndexes());
                    factors.Add(pattern.multiplier);
                }
                double expected = (double)AccessTools.Property(typeof(GameBase), "EstimatedValue").GetValue(__instance, null);
                var target = Odds.Line(values.ToArray(), sizes.ToArray(), lines, factors, expected, rng);
                if (target == null) return;
                int offset = 0;
                for (int i=0; i<models.Count; i++)
                {
                    int count = ___reels[i].symbols.Length - 1;
                    bool changed = false;
                    for (int j=offset; j<offset+count; j++) changed |= target[j] != values[j];
                    if (changed && !models[i].Find(target, offset, rng, out jobs[i].next)) return;
                    jobs[i].first = jobs[0];
                    offset += count;
                }
                for (int i=0; i<jobs.Count; i++) plans[___reels[i]] = jobs[i];
            }
            catch (Exception e) { plans.Clear(); Error(0,e); }
        }
        static void OnReel(SlotReel __instance, int __1, ref int __2)
        {
            Plan job;
            if (!plans.TryGetValue(__instance, out job)) return;
            plans.Remove(__instance);
            if (!Hosting() || !master.Value || !job.machine || job.seed != __2 || job.turns != __1)
            {
                plans.Clear();
                return;
            }
            if (job.next == __2) return;
            __2 = job.next;
            if (!job.first.counted) { hits[0]++; job.first.counted = true; }
        }
        static WheelResult Closest(WheelResult[] sectors, Vector3 pointer)
        {
            float best = float.MaxValue;
            WheelResult nearest = null;
            foreach (var s in sectors)
            {
                float distance = (s.transform.position - pointer).sqrMagnitude;
                if (distance < best) { best = distance; nearest = s; }
            }
            return nearest;
        }
        static Func<string,bool> Winning(GameBase game)
        {
            if (game is WheelOfFortune)
            {
                double factor = (double)AccessTools.Property(typeof(GameBase), "EstimatedValue").GetValue(game, null);
                return s => Odds.FortunePays(s, factor);
            }
            if (game is MoneyWheel)
            {
                var pick = (string)AccessTools.Field(typeof(MoneyWheel), "_currentBettingOption").GetValue(game);
                return s => !string.IsNullOrEmpty(pick) && pick == s;
            }
            var bets = (Dictionary<string,BigNumber>)AccessTools.Field(typeof(Roulette), "_bets").GetValue(game);
            var check = AccessTools.Method(typeof(Roulette), "CheckBetWin");
            return s =>
            {
                int number;
                if (!int.TryParse(s, out number)) return false;
                double total = 0, payout = 0;
                foreach (var pair in bets)
                {
                    double amount = pair.Value.ToDouble();
                    if (amount <= 0) continue;
                    total += amount;
                    payout += amount * (float)check.Invoke(game, new object[] { pair.Key, number });
                }
                return payout > total && total > 0;
            };
        }
        // Wheel and ball RPCs are emitted back to back by RouletteWheel.SpinTheWheel.
        // Preview the end poses and restore them before the real animation starts.
        static RouletteWheel pending;
        static float wheelAngle;
        static void OnWheel(Wheel __instance, ref float __0, Action<string> ___OnWheelStopped,
            Transform ___wheelTransform, Transform ___resultSelector)
        {
            pending = null;
            if (!master.Value || !Hosting() || ___OnWheelStopped == null) return;
            if (__instance is RouletteWheel)
            {
                pending = (RouletteWheel)__instance;
                wheelAngle = __0;
                return;
            }
            int id = 3;
            try
            {
                foreach (var callback in ___OnWheelStopped.GetInvocationList())
                {
                    var game = callback.Target as GameBase;
                    if (!game || (!(game is MoneyWheel) && !(game is WheelOfFortune))) continue;
                    id = game is WheelOfFortune ? Fortune : 3;
                    if (!ready[id] || !game.isPlaying || !Allow(game, id)) return;
                    var sectors = (WheelResult[])AccessTools.Property(typeof(Wheel), "Results").GetValue(__instance, null);
                    var pointer = ___resultSelector.position;
                    var wins = Winning(game);
                    Transform rotor = ___wheelTransform;
                    if (___resultSelector.IsChildOf(rotor)) return;
                    var previous = rotor.localRotation;
                    try
                    {
                        rotor.localRotation = Quaternion.AngleAxis(-__0, Vector3.forward);
                        var natural = Closest(sectors, pointer);
                        if (!natural || Odds.PreserveWheelResult(id == Fortune, natural.result, wins(natural.result))) return;
                        var choices = new List<WheelResult>();
                        foreach (var s in sectors)
                            if (s.transform.IsChildOf(rotor) && wins(s.result)) choices.Add(s);
                        if (choices.Count == 0) return;
                        var goal = choices[rng.Next(choices.Count)];
                        var from = rotor.InverseTransformPoint(goal.transform.position);
                        var to = rotor.InverseTransformPoint(pointer);
                        float degrees = Odds.TurnDegrees(from.x,from.y,to.x,to.y);
                        float next = __0 - Mathf.DeltaAngle(0,degrees);
                        rotor.localRotation = Quaternion.AngleAxis(-next,Vector3.forward);
                        if (Closest(sectors, pointer) == goal) { __0 = next; hits[id]++; }
                    }
                    finally { rotor.localRotation = previous; }
                    return;
                }
            }
            catch (Exception e) { Error(id, e); }
        }
        static void OnBall(RouletteWheel __instance, ref float __0, Transform ___ballWheel, Transform ___ball)
        {
            if (!ready[4] || pending != __instance) return;
            pending = null;
            try
            {
                var listeners = (Action<string>)AccessTools.Field(typeof(Wheel),"OnWheelStopped").GetValue(__instance);
                if (listeners == null) return;
                foreach (var callback in listeners.GetInvocationList())
                {
                    var game = callback.Target as Roulette;
                    if (!game) continue;
                    if (!Allow(game,4)) return;
                    var rotor = (Transform)AccessTools.Field(typeof(Wheel),"wheelTransform").GetValue(__instance);
                    var pointer = (Transform)AccessTools.Field(typeof(Wheel),"resultSelector").GetValue(__instance);
                    var sectors = (WheelResult[])AccessTools.Property(typeof(Wheel),"Results").GetValue(__instance,null);
                    var wins = Winning(game);
                    var oldRotor = rotor.localRotation;
                    var oldBall = ___ballWheel.localRotation;
                    var oldPosition = ___ball.localPosition;
                    try
                    {
                        rotor.localRotation = Quaternion.AngleAxis(-wheelAngle,Vector3.forward);
                        ___ball.localPosition = new Vector3(0,0.9f,0);
                        var choices = new List<float>();
                        for (int i=0; i<37; i++)
                        {
                            float angle = __0 + (i <= 18 ? i : i-37) * (360f/37);
                            ___ballWheel.localRotation = Quaternion.AngleAxis(-angle,Vector3.forward);
                            var sector = Closest(sectors,pointer.position);
                            if (!sector || !wins(sector.result)) continue;
                            if (i == 0) return;
                            choices.Add(angle);
                        }
                        if (choices.Count > 0) { __0 = choices[rng.Next(choices.Count)]; hits[4]++; }
                    }
                    finally
                    {
                        ___ball.localPosition = oldPosition;
                        ___ballWheel.localRotation = oldBall;
                        rotor.localRotation = oldRotor;
                    }
                    return;
                }
            }
            catch (Exception e) { Error(4,e); }
        }
        void Notice(string message) { toast = message; until = Time.realtimeSinceStartup + 3.5f; }
        void Update()
        {
            var k = Keyboard.current;
            if (k == null || !Application.isFocused) return;
            if (k.f8Key.wasPressedThisFrame) { show = !show; until = 0; }
            if (k.f7Key.wasPressedThisFrame)
            {
                master.Value = !master.Value;
                Notice(Title + "   /   " + Status);
            }
            if (!show) return;
            if (k.f5Key.wasPressedThisFrame)
            {
                chinese = !chinese;
                language.Value = chinese ? "Chinese" : "English";
            }
            if (k.f6Key.wasPressedThisFrame) wholeRoom.Value = !wholeRoom.Value;
            if (k.upArrowKey.wasPressedThisFrame) selected = (selected + keys.Length - 1) % keys.Length;
            if (k.downArrowKey.wasPressedThisFrame) selected = (selected + 1) % keys.Length;
            if (k.leftArrowKey.wasPressedThisFrame) chances[selected].Value = Math.Max(0, chances[selected].Value - 5);
            if (k.rightArrowKey.wasPressedThisFrame) chances[selected].Value = Math.Min(100, chances[selected].Value + 5);
        }
        static readonly Color mint = new Color32(102,232,184,255);
        static readonly Color dim = new Color32(170,185,201,255);
        static readonly Color bg = new Color32(15,23,36,246);
        static void Bar(float x, float y, float w, float h, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        }
        void Text(float x, float y, string s, int size, Color c)
        {
            GUI.color = Color.white;
            label.normal.textColor = c;
            label.fontSize = size;
            GUI.Label(new Rect(x,y,500-x,32),s,label);
        }
        void OnGUI()
        {
            if ((!show && Time.realtimeSinceStartup >= until) || Event.current.type != EventType.Repaint) return;
            if (label == null || !font)
            {
                font = Font.CreateDynamicFontFromOSFont(new string[] {"Microsoft YaHei","SimHei","Segoe UI","Arial"}, 20);
                label = new GUIStyle { font = font, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            }
            var matrix = GUI.matrix;
            var color = GUI.color;
            int depth = GUI.depth;
            try
            {
                GUI.depth = -10001;
                float scale = Mathf.Min(Screen.height / 660f, Screen.width / 544f, Mathf.Clamp(Screen.height / 1000f,0.78f,2.3f));
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
                float footer = 125 + keys.Length*40;
                Bar(24,24,496,show ? footer+115 : 52,bg);
                Bar(24,24,496,3,mint);
                if (!show) { Text(44,34,toast,17,mint); return; }
                bool active = master.Value && Hosting();
                Text(44,40,Title,23,Color.white);
                Text(300,41,!master.Value ? Status : active ? Scope + L(" · Active"," · 生效中") : L("Waiting to host","等待成为房主"),16,active ? mint : dim);
                Text(44,79,L("Machine","机台"),15,dim);
                Text(214,79,chinese ? "已补救 " + hits[selected] + " 次" : "Assists: " + hits[selected],15,dim);
                Text(404,79,L("Assist %","补救概率"),15,dim);
                for (int i=0; i<keys.Length; ++i)
                {
                    float y = 119 + i*40;
                    bool focus = i == selected;
                    if (focus) { Bar(36,y-2,472,36,new Color32(33,61,68,255)); Bar(36,y-2,3,36,mint); }
                    Text(51,y,Names[i],17,focus ? mint : Color.white);
                    Bar(214,y+14,166,5,new Color32(58,75,92,255));
                    int value = chances[i].Value;
                    if (value>0 && ready[i]) Bar(214,y+14,1.66f * value,5,active ? mint : dim);
                    Text(405,y,ready[i] ? value + "%" : L("N/A","不可用"),16,focus ? mint : dim);
                }
                Text(45,footer,Notes[selected],15,mint);
                Text(45,footer+37,L("↑ ↓  Select machine      ← →  Adjust by 5%","↑ ↓  选择机台      ← →  调整 5%"),16,Color.white);
                Text(45,footer+65,L("F6  Scope: ","F6  切换范围    ") + Scope,16,wholeRoom.Value ? (Color)new Color32(255,200,111,255) : mint);
                Text(301,footer+65,L("F5  Language: EN","F5  语言：中文 / EN"),16,dim);
                Text(45,footer+95,L("F7  Toggle assistance","F7  总开关"),16,dim);
                Text(301,footer+95,L("F8  Hide panel","F8  收起面板"),16,dim);
            }
            finally { GUI.matrix = matrix; GUI.color = color; GUI.depth = depth; }
        }
        void OnDestroy()
        {
            if (harmony != null) harmony.UnpatchSelf();
            if (font) Destroy(font);
        }
    }
}
