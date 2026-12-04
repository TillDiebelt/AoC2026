using System;
using System.IO;
using System.Linq;
using AOCLib;

namespace Solutions
{
    public class SolverDay04 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            //Parse
            List<string> instructions = lines.ToList();

            //Solve
            long result = 0;

            //o??v???y


            foreach (string key in instructions)
            {
                result += getCost(key);
            }

            return result;
        }

        int getCost(string key)
        {
            List<char> keys = new List<char>() { 'r', 'o', 'y', 'g', 'b', 'v' };
            for (int i = 1; i <= key.Length; i++)
            {
                var perms = getPermutations(ref keys, i);
                foreach (var p in perms)
                {
                    string k = Repeat(p, key.Length);
                    if (matches(key, k))
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        List<string> getPermutations(ref List<char> keys, int length)
        {
            List<string> result = keys.Select(x => x.ToString()).ToList();

            for (int i = 1; i < length; i++)
            {
                List<string> newP = new List<string>();
                foreach(var n in result)
                {
                    foreach(var k in keys)
                    {
                        newP.Add(n + k);
                    }
                }
                result = newP;
            }

            return result;
        }
        string Repeat(string a, int len)
        {
            string s = a;
            while (s.Length < len)
            {
                s += a;
            }
            return s;
        }

        bool matches(string key, string a)
        {
            for (int i = 0; i < key.Length; i++)
            {
                if (key[i] == '?') continue;
                if (key[i] != a[i]) return false;
            }
            return true;
        }

        int GenerateInstructions(List<(char,int)> constraints, ref List<char> Keys)
        {
            int currentLength = 1;
            while(true)
            {
                Dictionary<int, HashSet<char>> posContraints = new();
                for(int i = 0; i < currentLength; i++)
                {
                    posContraints[i] = new HashSet<char>();
                }
                foreach(var c in constraints)
                {
                    posContraints[c.Item2 % currentLength].Add(c.Item1);
                }
                bool finish = true;
                foreach(var k in posContraints)
                {
                    if (k.Value.Count() > 1)
                    {
                        finish = false;
                        break;
                    }
                }
                if (finish)
                    return currentLength;
                currentLength++;
            }
        }

        public long SolvePart2(string[] lines, string text)
        {
            //Parse
            string instruction = text.Replace("\n","");

            List<(char, int)> constraints = new();
            for (int i = 0; i < instruction.Length; i++)
            {
                if (instruction[i] != '?')
                {
                    constraints.Add((instruction[i], i));
                }
            }

            List<char> keys = new List<char>() { 'r', 'o', 'y', 'g', 'b', 'v' };

            //Solve
            long result = GenerateInstructions(constraints, ref keys);

            return result;
        }
    }
}
