using System;
using System.IO;
using System.Linq;
using AOCLib;

namespace Solutions
{
    public class SolverDay01 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            long result = lines.Select(y => Convert.ToInt64(y)).Select(x => x).GroupBy(z => z).OrderByDescending(k => k.Count()).Select(f => f.Key).Take(3).Aggregate((long)1, (a, b) => a * b);
            return result;
        }

        public long SolvePart2(string[] lines, string text)
        {
            long result = lines.Select(y => Convert.ToInt64(y)).Select(x => x).GroupBy(z => z).OrderBy(k => k.Count()).Select(f => f.Key).Take(3).Aggregate((long)1, (a,b) => a * b);

            return result;
        }
    }
}
