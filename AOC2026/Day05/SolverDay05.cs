using System;
using System.IO;
using System.Linq;
using AOCLib;

namespace Solutions
{
    public class SolverDay05 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            List<string> buttons = text.Split(' ').Select(x => x.Replace("[","").Replace("]","")).ToList();

            //Solve
            dyn.Clear();
            long result = dfs(0, 3, ref buttons).Aggregate((long)0, (a,b) => a + b);
            return result;
        }

        public static Dictionary<(long, int), HashSet<long>> dyn = new();

        public HashSet<long> dfs(long current, int depth, ref List<string> buttons)
        {
            if (depth == 0) return new HashSet<long>() { current };
            if (dyn.ContainsKey((current, depth)))
                return dyn[(current, depth)];
            HashSet<long> result = new();
            foreach (var button in buttons)
            {
                var newCurrent = Apply(current, button);
                var d = dfs(newCurrent, depth - 1, ref buttons);
                foreach (var v in d) { result.Add(v); }
            }
            dyn.TryAdd((current, depth), result);
            return result;
        }

        public long Apply(long num, string button)
        {
            if (button.Contains("->"))
            {
                return Convert.ToInt64(num.ToString().Replace(button[0], button[3]));
            }
            if (button.Contains("*"))
            {
                return num * Convert.ToInt64(button.Substring(1));
            }
            if (button.Contains("/"))
            {
                return num / Convert.ToInt64(button.Substring(1));
            }
            if (button == "oct")
            {
                return Convert.ToInt64(Convert.ToString(num, 8));
            }
            if (button == "bksp")
            {
                if (num < 10) return 0;
                return num / 10;
            }
            return num * 10 + Convert.ToInt64(button);
        }

        public long ApplyWithLimit(long num, string button)
        {
            if (button.Contains("->"))
            {
                return Convert.ToInt64(num.ToString().Replace(button[0], button[3]));
            }
            if (button.Contains("*"))
            {
                var result = num * Convert.ToInt64(button.Substring(1));
                if (result < 10000) { return result; } else return num;
            }
            if (button.Contains("/"))
            {
                return num / Convert.ToInt64(button.Substring(1));
            }
            if (button == "oct")
            {
                var resOct = Convert.ToInt64(Convert.ToString(num, 8));
                if (resOct < 10000) { return resOct; } else return num;
            }
            if (button == "bksp")
            {
                if (num < 10) return 0;
                return num / 10;
            }
            var res = num * 10 + Convert.ToInt64(button);
            if (res < 10000) { return res; } else return num;
        }

        public long SolvePart2(string[] lines, string text)
        {
            List<string> buttons = text.Split(' ').Select(x => x.Replace("[", "").Replace("]", "")).ToList();

            //Solve
            HashSet<long> distincts = new HashSet<long>();
            HashSet<long> todo = new HashSet<long>() { 0 };
            int lastCount = -1;
            while(distincts.Count() != lastCount)
            {
                lastCount = distincts.Count();
                HashSet<long> newdistincts = new HashSet<long>(distincts);
                foreach (var d in todo)
                {
                    foreach(var b in buttons)
                    {
                        newdistincts.Add(ApplyWithLimit(d, b));
                    }
                }
                todo = newdistincts;
                foreach (var n in newdistincts) distincts.Add(n);
            }
            return distincts.Aggregate((long)0, (a, b) => a + b);
        }
    }
}
