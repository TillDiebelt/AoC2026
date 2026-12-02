using AOCLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Solutions
{
    public class SolverDay02 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            //Parse
            string map = "roygbv";
            Dictionary<(char, char), int> costs = new()
            {
                { ('r','o'), 1 },
                { ('r','y'), 2 },
                { ('r','g'), 3 },
                { ('r','b'), 4 },
                { ('r','v'), 5 },

                { ('o','r'), 5 },
                { ('o','y'), 1 },
                { ('o','g'), 2 },
                { ('o','b'), 3 },
                { ('o','v'), 4 },

                { ('y','o'), 5 },
                { ('y','r'), 4 },
                { ('y','g'), 1 },
                { ('y','b'), 2 },
                { ('y','v'), 3 },

                { ('g','o'), 4 },
                { ('g','y'), 5 },
                { ('g','r'), 3 },
                { ('g','b'), 1 },
                { ('g','v'), 2 },

                { ('b','o'), 3 },
                { ('b','y'), 4 },
                { ('b','g'), 5 },
                { ('b','r'), 2 },
                { ('b','v'), 1 },

                { ('v','o'), 2 },
                { ('v','y'), 3 },
                { ('v','g'), 4 },
                { ('v','b'), 5 },
                { ('v','r'), 1 },
            };

            //Solve
            char last = 'r';
            long result = 0;
            foreach(var c in text)
            {
                if(c == last)
                {
                    result += 6;
                }
                else
                {
                    result += costs[(last, c)];
                }
                last = c;
            }

            return result;
        }

        public long SolvePart2(string[] lines, string text)
        {
            Dictionary<(char, char), int> costs = new()
            {
                { ('r','o'), 1 },
                { ('r','y'), 2 },
                { ('r','g'), 3 },
                { ('r','b'), 4 },
                { ('r','v'), 5 },

                { ('o','r'), 5 },
                { ('o','y'), 1 },
                { ('o','g'), 2 },
                { ('o','b'), 3 },
                { ('o','v'), 4 },

                { ('y','o'), 5 },
                { ('y','r'), 4 },
                { ('y','g'), 1 },
                { ('y','b'), 2 },
                { ('y','v'), 3 },

                { ('g','o'), 4 },
                { ('g','y'), 5 },
                { ('g','r'), 3 },
                { ('g','b'), 1 },
                { ('g','v'), 2 },

                { ('b','o'), 3 },
                { ('b','y'), 4 },
                { ('b','g'), 5 },
                { ('b','r'), 2 },
                { ('b','v'), 1 },

                { ('v','o'), 2 },
                { ('v','y'), 3 },
                { ('v','g'), 4 },
                { ('v','b'), 5 },
                { ('v','r'), 1 },
            };

            Dictionary<char, int> insts = new();
            foreach (var c in text)
            {
                if(!insts.ContainsKey(c))
                    insts.Add(c, 0);
                insts[c]++;
            }

            char last = 'r';
            long result = 0;
            while (insts.Count > 0)
            {
                if(insts.ContainsKey(last))
                {
                    insts[last]--;
                    if(insts[last] == 0)
                    {
                        insts.Remove(last);
                    }
                    result += 6;
                }
                else
                {
                    int maxD = 0;
                    char max = last;
                    foreach(var inst in insts)
                    {
                        if (costs[(last, inst.Key)] > maxD)
                        {
                            maxD = costs[(last, inst.Key)];
                            max = inst.Key;
                        }
                    }
                    result += maxD; insts[max]--;
                    if (insts[max] == 0)
                    {
                        insts.Remove(max);
                    }
                    last = max;
                }
            }

            //Solve
            return result;
        }
    }
}
