using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using HarmonyLib.Public.Patching;
using MonoMod.Cil;
using MonoMod.Utils;

internal static class IntegrationTests
{
    static void Check(bool ok) { if (!ok) throw new Exception("Assertion failed"); }
    static void Main(string[] dirs)
    {
        AppDomain.CurrentDomain.AssemblyResolve += (sender, args) => {
            foreach (string dir in dirs) {
                string path = Path.Combine(dir, new AssemblyName(args.Name).Name + ".dll");
                if (File.Exists(path)) return Assembly.LoadFrom(path);
            }
            return null;
        };
        LogicTests.Main();
        TestPatch("Slots","StartGame","OnSlots");
        TestPatch("SlotReel","ServerStartScrolling","OnReel");
        TestPatch("HiLoGame","RpcRollDice","OnDice");
        TestPatch("Crash","RaiseRoutine","OnRocket");
        TestPatch("Wheel","RpcSpinWheel","OnWheel");
        TestPatch("RouletteWheel","RpcSpinBallWheel","OnBall");
        TestPatch("Minesweeper","RevealTile","OnMine");
        TestPatch("DragonTower","OnPressButton","OnTower");
        TestPatch("CrossyRoad","StepRoutine","OnStep");
        const BindingFlags access = BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
        var game = Assembly.Load("Assembly-CSharp");
        var floor = game.GetType("DragonTower",true).GetField("floors",access).FieldType.GetGenericArguments()[0];
        Check(!floor.IsValueType && floor.GetField("eggIndex",access).FieldType == typeof(int));
        Check(floor.GetField("buttons",access).FieldType.GetGenericArguments()[0].Name=="DragonTowerButton");
        Check(game.GetType("GameBase",true).GetMethod("GetSeededRandom",access).ReturnType == typeof(Random));
        Check(game.GetType("WheelOfFortune",true).GetMethod("HandleWheelStopped",access).GetParameters()[0].ParameterType == typeof(string));
        var plugin = Assembly.Load("LuckyDial").GetType("LuckyDial.Plugin",true);
        string[] keys = (string[])plugin.GetField("keys",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
        Check(string.Join(",", keys)=="Slots,HiLo,Crash,MoneyWheel,Roulette,Minesweeper,DragonTower,CrossyRoad,WheelOfFortune");
        foreach (var name in new[]{"ready","hits","chances"})
            Check(((Array)plugin.GetField(name,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Length==9);
        var flag = plugin.GetField("chinese", BindingFlags.NonPublic | BindingFlags.Static);
        foreach (bool chinese in new[]{false,true}) {
            flag.SetValue(null,chinese);
            foreach(var prop in new[]{"Names","Notes"}) {
                var rows = (string[])plugin.GetProperty(prop,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null,null);
                Check(rows.Length == keys.Length);
                foreach(var row in rows) Check(!string.IsNullOrWhiteSpace(row));
            }
            var title = plugin.GetProperty("Title", BindingFlags.NonPublic|BindingFlags.Static).GetValue(null,null);
            Check((string)title == (chinese ? "幸运调节器" : "Lucky Dial"));
        }
        Console.WriteLine("Nine machine entries and game field bindings OK.");
    }
    static void TestPatch(string type, string target, string hook)
    {
        var game = Assembly.Load("Assembly-CSharp");
        var plugin = Assembly.Load("LuckyDial");
        var method = game.GetType(type,true).GetMethod(target,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);
        var prefix = plugin.GetType("LuckyDial.Plugin",true).GetMethod(hook,BindingFlags.Static|BindingFlags.NonPublic);
        var info = new HarmonyLib.PatchInfo();
        // HarmonyX 2.9 exposes the patch builder via the compatibility API.
#pragma warning disable 618
        info.AddPrefix(prefix, "test", 400,new string[0],new string[0],false);
#pragma warning restore 618
        using (var copy = new DynamicMethodDefinition(method))
        using (var ctx = new ILContext(copy.Definition))
        {
            ctx.Invoke(il => HarmonyManipulator.Manipulate(method,info,il));
            bool found = false;
            foreach (var i in copy.Definition.Body.Instructions)
                if (i.Operand is Mono.Cecil.MethodReference && ((Mono.Cecil.MethodReference)i.Operand).Name == hook) found = true;
            Check(found);
            Console.WriteLine("Harmony generated " + type + "." + target + " with " + hook);
        }
    }
}
