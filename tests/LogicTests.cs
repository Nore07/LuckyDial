using System;
using System.Collections.Generic;
using LuckyDial;

internal static class LogicTests
{
    static void Check(bool ok, [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
    {
        if (!ok) throw new Exception("Logic test failed at line " + line);
    }

    public static void Main()
    {
        Check(PanelText.UseChinese("Auto", "zh-CN"));
        Check(PanelText.UseChinese("Auto", "zh-Hant"));
        Check(!PanelText.UseChinese("Auto", "en-GB"));
        Check(!PanelText.UseChinese("Auto", "de-DE"));
        Check(!PanelText.UseChinese("English", "zh-CN"));
        Check(PanelText.UseChinese("Chinese", "en-US"));
        Check(!PanelText.UseChinese("Auto", null));
        foreach (var rows in new[] {PanelText.ChineseNotes, PanelText.ChineseNames, PanelText.EnglishNotes, PanelText.EnglishNames}) {
            Check(rows.Length == 9);
            foreach(var row in rows) Check(!string.IsNullOrWhiteSpace(row));
        }
        Console.WriteLine("Chinese and English panel, locale detection and overrides OK.");
        var rng = new Random(108);
        Check(Odds.CanApply(true,true,true,true,true,true,false));
        Check(!Odds.CanApply(true,true,true,true,true,false,false));
        Check(Odds.CanApply(true,true,true,true,true,false,true));
        Check(!Odds.CanApply(true,false,false,true,true,true,true));
        Check(!Odds.CanApply(true,true,false,true,true,true,true));
        Check(!Odds.CanApply(false,true,true,true,true,true,true));
        Check(!Odds.CanApply(true,true,true,true,false,false,true));
        Check(!Odds.CanApply(true,true,true,false,true,true,true));
        Console.WriteLine("Host, remote, shared, disabled and missing-player scope OK.");
        ExtraMachines();
        for(int turns=2; turns<32; turns++)
        {
            var reel = new Odds.Reel(4,turns,4);
            int candidate;
            var goal = new int[]{1,2,3};
            Check(reel.Find(goal,0,rng,out candidate));
            int[] drawn = reel.Read(candidate);
            int[] visible = Simulate(candidate,turns);
            for(int r=0; r<3; r++) Check(goal[r]==drawn[r] && visible[r]==drawn[r]);
        }
        Console.WriteLine("Reel outcome matches independent step simulation.");
        rng = new Random(108);
        int wins = 0;
        for (int i=0; i<100000; i++)
        {
            Check(!Odds.Trigger(0, rng) && Odds.Trigger(100, rng));
            var x = (float)rng.NextDouble();
            var y = rng.NextDouble();
            var high = Odds.Dice(x, .5f, true, y);
            var low = Odds.Dice(x, .5f, false, y);
            Check(high >= .5f && low <= .5f);
            Check(x >= .5f ? high == x : low == x);
            if ((Odds.Trigger(20, rng) ? high : x) >= .5f) wins++;
            float f = Odds.Rocket(1.01f, 100, y);
            Check(f >= 2.05f && f <= 3 && Odds.Rocket(4,100,y) == 4 && Odds.Rocket(1.1f,1.5f,y) == 1.5f);
        }
        Check(wins >= 59500 && wins <= 60500);
        Console.WriteLine("Dice wins at 20%: " + wins + "/100000. Probability bounds and Crash OK.");
        var lines = new List<List<int>> { new List<int>{0,3,6}, new List<int>{1,4,7} };
        var factors = new List<float>{1,2};
        var board = new int[]{0,2,3,0,0,1,3,1,0};
        var sizes = new int[]{4,4,4,4,4,4,4,4,4};
        var result = Odds.Line(board, sizes, lines, factors, .9, rng);
        Check(result[0] == result[3] && result[0] == result[6] && board[6] == 3);
        Check(Odds.Line(result, sizes, lines, factors, .9, rng) == null);
        Check(Odds.Line(board, sizes, lines, factors, .01, rng) == null);
        lines[0].Add(900);
        Check(Odds.Line(board, sizes, lines, factors, .9, rng) == null);
        Console.WriteLine("Slots OK.");
        for (int i=0; i<37; i++)
        for (int j=0; j<37; j++)
        {
            double a = 2*Math.PI*i/37, b = 2*Math.PI*j/37;
            float turn = Odds.TurnDegrees((float)Math.Cos(a),(float)Math.Sin(a),
                (float)Math.Cos(b),(float)Math.Sin(b));
            Check(Math.Cos(a + turn*Math.PI/180 - b) > 0.999999);
        }
        Console.WriteLine("1369 wheel angle checks OK.");
    }
    static void ExtraMachines()
    {
        var rng = new Random(415);
        for(int mask=0;mask<256;mask++)
        for(int pick=0;pick<8;pick++)
        {
            var mines = new HashSet<int>();
            var opened = new HashSet<int>();
            for(int i=0;i<8;i++)
                if ((mask & (1<<i))!=0) mines.Add(i);
                else if (i%3==0) opened.Add(i);
            var original = new HashSet<int>(mines);
            bool expected = mines.Contains(pick) && mines.Count+opened.Count<8;
            Check(Odds.MoveMine(8,pick,mines,opened,rng)==expected);
            Check(mines.Count==original.Count && !mines.Overlaps(opened));
            if (expected) { Check(!mines.Contains(pick)); original.Remove(pick); Check(mines.IsSupersetOf(original)); }
            else Check(mines.SetEquals(original));
        }
        Console.WriteLine("2048 mine layouts and picks OK.");
        for(int i=0;i<4;i++)
        for(int egg=0;egg<4;egg++)
        for(int attempt=0;attempt<100;attempt++)
        {
            int next=Odds.MoveEgg(4,i,egg,rng);
            Check(next>=0 && next<4 && next!=i && (i==egg || next==egg));
        }
        Check(Odds.MoveEgg(1,0,0,rng)==0);
        Check(!Odds.WouldCrash(0,0) && !Odds.WouldCrash(.4f,.4f) && Odds.WouldCrash(.4f,.39));
        int bad = 0, saved = 0;
        for(int i=0; i<100000; i++)
        {
            bool assist = Odds.Trigger(10,rng);
            double draw = rng.NextDouble();
            if(!Odds.WouldCrash(.25f,draw)) continue;
            bad++;
            if(assist) saved++;
        }
        Check(saved>bad*.09 && saved<bad*.11);
        Console.WriteLine("Tower and Crossy Road checks OK. Simulated saves: "+saved+" / "+bad+" losing steps.");
        Check(Odds.FortunePays("2.5",.85) && !Odds.FortunePays("1.0",.9));
        Check(!Odds.FortunePays("Spin",1) && !Odds.FortunePays("0",1));
        Check(Odds.PreserveWheelResult(true,"Spin",false));
        Check(Odds.PreserveWheelResult(true,"10",true));
        Check(!Odds.PreserveWheelResult(true,"0",false));
        Console.WriteLine("Fortune prizes, re-spins and losses OK.");
    }
    static int[] Simulate(int input,int turns)
    {
        int[] values = new int[4], output = new int[4];
        int seed = new Random(input).Next();
        for(int tick=0;tick<=turns*3*10;tick++)
        for(int i=0;i<4;i++)
        {
            int pos = 10*i + tick%40;
            if(pos>30)
            {
                pos -= 40;
                int h = unchecked((seed*31 + tick/40)*31 + i);
                h = unchecked((h ^ (h>>16))*2146121005);
                h = unchecked((h ^ (h>>15))*(-2073254261));
                values[i] = ((h ^ (h>>16)) & int.MaxValue)%4;
            }
            if(tick==turns*30) output[pos/10]=values[i];
        }
        return output;
    }
}
