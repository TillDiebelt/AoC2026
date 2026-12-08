using System;
using System.IO;
using System.Linq;
using AOCLib;

namespace Solutions
{
    public class SolverDay08 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            //Parse
            string seed = lines[0].Split(' ')[1];
            int start = Convert.ToInt32(lines[1].Split(' ')[2]);
            int length = Convert.ToInt32(lines[2].Split(' ')[2]);

            string all = seed;

            int curIndex = 0;
            int run = 1;
            while(all.Length < start+length)
            {
                all = appendReverse(all, all.Substring(curIndex,run));
                run++;
                curIndex++;
            }

            //Solve
            Console.WriteLine(all.Substring(start-1, length));

            Dictionary<char, int> map = new();
            Dictionary<char, List<int>> counts = new();
            for (int i = 0; i < all.Length; i++)
            { 
                if(!map.ContainsKey(all[i]))
                {
                    map.Add(all[i], map.Count());
                    counts.Add(all[i], new List<int>());
                }
                counts[all[i]].Add(i);
            }

            foreach(var i  in counts)
            {
                Console.Write(i.Key + ": ");
                int cur = 0;
                int lastDiff = 0;
                foreach(var v in i.Value)
                {
                    int diff = v - cur;
                    Console.Write((diff) - lastDiff + ",");
                    cur = v;
                    lastDiff = diff;
                }
                Console.WriteLine();
            }

            long result = 0;
            return result;
        }

        string appendReverse(string a, string b)
        {
            string result = a;
            for (int i = b.Length-1; i >= 0; i--)
            {
                result += b[i];
            }
            return result;
        }

        public long SolvePart2(string[] lines, string text)
        {
            //Parse
            string seed = lines[0].Split(' ')[1];
            long start = Convert.ToInt32(lines[1].Split(' ')[2]) + 100000000000000;
            int length = Convert.ToInt32(lines[2].Split(' ')[2]);

            int seedLength = seed.Length;

            //Solve
            long result = 0;
            return result;
        }
    }
}
