using System;
using System.Collections.Generic;
using System.Globalization;

namespace LuckyDial
{
    internal static class Odds
    {
        public static bool CanApply(bool enabled, bool server, bool host, bool machineOnServer,
            bool hasPlayer, bool localPlayer, bool wholeRoom)
        {
            return enabled && server && host && machineOnServer && hasPlayer && (localPlayer || wholeRoom);
        }

        // Only relocate a mine to an unopened safe cell. The mine total is used for payouts.
        public static bool MoveMine(int count, int pick, HashSet<int> mines, HashSet<int> opened, Random random)
        {
            if (pick < 0 || pick >= count || opened.Contains(pick) || !mines.Contains(pick)) return false;
            int destination = -1, available = 0;
            for (int i = 0; i < count; i++)
                if (!opened.Contains(i) && !mines.Contains(i) && random.Next(++available) == 0)
                    destination = i;
            if (destination < 0 || !mines.Add(destination)) return false;
            mines.Remove(pick);
            return true;
        }

        public static int MoveEgg(int count, int pick, int egg, Random random)
        {
            if (pick != egg || count < 2 || pick < 0 || pick >= count) return egg;
            int alternate = random.Next(count - 1);
            return alternate < pick ? alternate : alternate + 1;
        }

        public static bool WouldCrash(float chance, double draw)
        {
            return chance > 0 && chance <= 1 && (float)draw < chance;
        }

        public static bool FortunePays(string sector, double factor)
        {
            decimal multiplier;
            return decimal.TryParse(sector, NumberStyles.Float, CultureInfo.InvariantCulture, out multiplier)
                && (double)multiplier * factor > 1.0;
        }
        public static bool PreserveWheelResult(bool fortune, string sector, bool pays)
        {
            return pays || (fortune && sector == "Spin");
        }

        // Mirror the last wrap of each cell in SlotReel.UpdateReel. The reel has
        // one hidden cell. Visible rows are ordered by their final Y position.
        internal sealed class Reel
        {
            readonly int[] cycles, cells;
            readonly int size;
            public Reel(int count, int turns, int atlasSize)
            {
                if (count < 2 || turns < 2 || atlasSize < 1) throw new ArgumentException("Invalid reel");
                size = atlasSize;
                cycles = new int[count-1];
                cells = new int[count-1];
                int distance = turns * (count-1);
                for (int row = 0; row < count-1; row++)
                {
                    int cell = (row - distance % count + count) % count;
                    cells[row] = cell;
                    cycles[row] = (distance + cell) / count - 1;
                }
            }
            public int Symbol(int seed, int row)
            {
                unchecked
                {
                    int x = (seed * 31 + cycles[row]) * 31 + cells[row];
                    x = (x ^ (x >> 16)) * 2146121005;
                    x = (x ^ (x >> 15)) * -2073254261;
                    return ((x ^ (x >> 16)) & int.MaxValue) % size;
                }
            }
            public int[] Read(int input)
            {
                int seed = new Random(input).Next();
                int[] result = new int[cells.Length];
                for (int i=0; i<cells.Length; i++) result[i] = Symbol(seed,i);
                return result;
            }
            public bool Find(int[] target, int offset, Random rng, out int input)
            {
                for (int attempt=0; attempt<512; attempt++)
                {
                    int candidate = rng.Next();
                    int seed = new Random(candidate).Next();
                    int i = 0;
                    while (i < cells.Length && Symbol(seed,i) == target[offset+i]) i++;
                    if (i == cells.Length) { input = candidate; return true; }
                }
                input = 0;
                return false;
            }
        }
        public static bool Trigger(int percent, Random random)
        {
            return percent > 0 && random.Next(100) < percent;
        }

        public static float Dice(float roll, float cut, bool over, double sample)
        {
            if (!(cut >= 0 && cut <= 1) || (over ? roll >= cut : roll <= cut)) return roll;
            return over ? (float)(cut + (1.0 - cut) * sample) : (float)(cut * sample);
        }

        public static float Rocket(float point, float max, double sample)
        {
            return Math.Max(point, Math.Min(max, (float)(2.05 + sample * 0.95)));
        }

        public static float TurnDegrees(float x, float y, float px, float py)
        {
            return (float)((Math.Atan2(py, px) - Math.Atan2(y, x)) * 180.0 / Math.PI);
        }

        // The game sorts symbols top to bottom, omitting the hidden cell on each reel.
        // Keep all natural lines. Among affordable fixes, pick one that changes few cells.
        public static int[] Line(int[] board, int[] sizes, List<List<int>> lines,
            List<float> factors, double expected, Random random)
        {
            foreach (var line in lines)
            {
                if (line.Count == 0) return null;
                bool match = true;
                foreach (int i in line)
                    if (i < 0 || i >= board.Length) return null;
                    else if (board[i] != board[line[0]]) match = false;
                if (match) return null;
            }
            int best = int.MaxValue, ties = 0, choice = -1, symbol = 0;
            for (int n = 0; n < lines.Count; n++)
            {
                var line = lines[n];
                for (int s = 0; s <= 3; s++)
                {
                    double payout = (1.75 - 0.5 * s) * factors[n] * expected;
                    if (!(payout > 1)) continue;
                    int edits = 0;
                    foreach (int i in line)
                    {
                        if (s >= sizes[i]) { edits = -1; break; }
                        if (board[i] != s) edits++;
                    }
                    if (edits < 0) continue;
                    int cost = edits * 20 + (int)Math.Min(19, payout * 2);
                    if (cost > best) continue;
                    if (cost < best) ties = 0;
                    if (random.Next(++ties) != 0) continue;
                    best = cost;
                    choice = n;
                    symbol = s;
                }
            }
            if (choice < 0) return null;
            int[] result = (int[])board.Clone();
            foreach (int i in lines[choice]) result[i] = symbol;
            return result;
        }
    }
}
