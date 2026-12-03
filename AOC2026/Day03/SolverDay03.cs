using System;
using System.IO;
using System.Linq;
using AOCLib;

namespace Solutions
{
    public class SolverDay03 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            //Parse
            var map = new int[lines.Length, lines[0].Length];

            int lineNum = 0;
            foreach (var line in lines)
            {
                for (int i = 0; i < line.Length; i++)
                {
                    if (line[i] == '#')
                        map[lineNum,i] = 1;
                }
                lineNum++;
            }

            //Solve
            long result = 0;

            for(int y  = 0; y < map.GetUpperBound(0); y++)
            {
                for (int x = 0; x < map.GetUpperBound(1); x++)
                {
                    for (int i = 1; i + y <= map.GetUpperBound(0) && i + x <= map.GetUpperBound(1); i++)
                    {
                        if (map[y,x] == 1
                            && map[y + i, x] == 1
                            && map[y, x + i] == 1
                            && map[y + i, x + i] == 1)
                        {
                            result++;
                        }
                    }
                }
            }

            return result;
        }

        public long SolvePart2(string[] lines, string text)
        {
            //Parse
            var map = new int[lines.Length, lines[0].Length];

            int lineNum = 0;
            foreach (var line in lines)
            {
                for (int i = 0; i < line.Length; i++)
                {
                    if (line[i] == '#')
                        map[lineNum, i] = 1;
                }
                lineNum++;
            }

            //Solve
            long result = 0;

            for (int y = 0; y < map.GetUpperBound(0); y++)
            {
                for (int x = 0; x < map.GetUpperBound(1); x++)
                {
                    if (map[y, x] == 0)
                        continue;
                    for (int i = 1; i <= map.GetUpperBound(0); i++)
                    {
                        //L
                        for (int j = 0; j < i; j++)
                        {
                            int difY = i - j;
                            int difX = j;
                            (int y, int x) a = (y, x);
                            (int y, int x) b = (a.y + difY, a.x - difX);
                            (int y, int x) c = (b.y + difX, b.x + difY);
                            (int y, int x) d = (c.y - difY, c.x + difX);

                            if(isInBounds(b, map.GetUpperBound(1), map.GetUpperBound(0))
                                && isInBounds(c, map.GetUpperBound(1), map.GetUpperBound(0))
                                && isInBounds(d, map.GetUpperBound(1), map.GetUpperBound(0)))
                            {

                                if (map[b.y, b.x] == 1 && map[c.y, c.x] == 1 && map[d.y, d.x] == 1)
                                {
                                    result++;
                                }
                            }
                        }
                    }
                }
            }

            return result;
        }

        public static bool isInBounds((int y,int x)foo, int y, int x)
        {
            return (foo.y >= 0 && foo.y <= y && foo.x >= 0 && foo.x <= x);
        }
    }
}
