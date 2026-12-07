using System;
using System.IO;
using System.Linq;
using AOCLib;

namespace Solutions
{
    public interface IPosition
    {
        public string Name { get; }
        int X { get; }
        int Y { get; }
        bool IsValid { get; }
        bool TrySolve();
    }

    public class Position : IPosition
    {
        public string Name { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsValid { get; set; }
        public bool CanSolve;
        public IList<IPosition> refs;

        public Position(string name, int x, int y, IList<IPosition> references)
        {
            Name = name;
            X = x;
            Y = y;
            IsValid = true;
            refs = references;
        }

        public bool TrySolve()
        {
            return true;
        }
    }

    public class OffsetPosition : IPosition
    {
        public string Name { get; set; }
        public string Needs { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        private int offsetX;
        private int offsetY;
        public bool IsValid { get; set; }
        public bool CanSolve;
        public IList<IPosition> refs;

        public OffsetPosition(string name, int x, int y, string needs, IList<IPosition> references)
        {
            Name = name;
            Needs = needs;
            offsetX = x;
            offsetY = y;
            refs = references;
            IsValid = false;
        }

        public bool TrySolve()
        {
            if (IsValid)
                return true;
            List<IPosition> needed = refs.Where(x => x.Name == Needs).ToList();
            if(needed.Count == 0) return false;
            foreach (IPosition p in needed)
            { if (!p.IsValid) return false; }
            X = offsetX + needed[0].X;
            Y = offsetY + needed[0].Y;
            IsValid = true;
            return true;
        }
    }

    public class CenterPosition : IPosition
    {
        public string Name { get; set; }
        public string NeedsA { get; set; }
        public string NeedsB { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsValid { get; set; }
        public bool CanSolve;
        public IList<IPosition> refs;

        public CenterPosition(string name, string needsA, string needsB, IList<IPosition> references)
        {
            Name = name;
            NeedsA = needsA;
            NeedsB = needsB;
            refs = references;
            IsValid = false;
        }

        public bool TrySolve()
        {
            if (IsValid)
                return true;
            List<IPosition> needed = refs.Where(x => x.Name == NeedsA || x.Name == NeedsB).ToList();
            if (needed.Count < 2) return false;
            foreach (IPosition p in needed)
            { if (!p.IsValid) return false; }
            X = (needed[0].X + needed[1].X) / 2;
            Y = (needed[0].Y + needed[1].Y) / 2;
            IsValid = true;
            return true;
        }
    }

    public class SolverDay07 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            //Parse
            List<IPosition> positions = new List<IPosition>();
            foreach (string line in lines)
            {
                var splits = line.Split(' ');
                if (line.Contains("at"))
                {
                    var coords = splits[splits.Count() - 1].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    positions.Add(new Position(splits[0], coords[0], coords[1], positions));
                }
                if (line.Contains("between"))
                {
                    positions.Add(new CenterPosition(splits[0], splits[3], splits[splits.Count() - 1].Trim(), positions));
                }
                if (line.Contains("from"))
                {
                    var coords = splits[2].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    positions.Add(new OffsetPosition(splits[0], coords[0], coords[1], splits[splits.Count() - 1].Trim(), positions));
                }
            }

            IPosition goal = positions.Where(x => x.Name == "SHOVEL").First();
            positions.Add(goal);


            //Solve
            int run = 0;
            while (!goal.IsValid)
            {
                foreach (var position in positions)
                {
                    position.TrySolve();
                }
                run++;
            }
            Console.WriteLine(goal.X + "," + goal.Y);
            long result = 0;
            return result;
        }

        public long SolvePart2(string[] lines, string text)
        {
            //Parse
            List<IPosition> positions = new List<IPosition>();
            foreach (string line in lines)
            {
                var splits = line.Split(' ');
                if (line.Contains("at"))
                {
                    var coords = splits[splits.Count() - 1].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    positions.Add(new Position(splits[0], coords[0], coords[1], positions));
                }
                if (line.Contains("between"))
                {
                    positions.Add(new CenterPosition(splits[0], splits[3], splits[splits.Count() - 1].Trim(), positions));
                }
                if (line.Contains("from"))
                {
                    var coords = splits[2].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    positions.Add(new OffsetPosition(splits[0], coords[0], coords[1], splits[splits.Count() - 1].Trim(), positions));
                }
            }

            IPosition? goal = positions.Where(x => x.Name == "X").FirstOrDefault();
            if (goal == null) return -1;
            positions.Add(goal);


            //Solve
            int run = 0;
            while (positions.Any(x => !x.IsValid) && run <= positions.Count() * 2 )
            {
                foreach (var position in positions)
                {
                    position.TrySolve();
                }
                run++;
            }


            Console.WriteLine(goal.X + "," + goal.Y);

            return 0;

            List<IPosition> xes = new List<IPosition>();
            foreach(var p  in positions)
            {
                int count = positions.Where(x => Math.Abs(p.X - x.X) + Math.Abs(p.Y - x.Y) < 1000).Count();
                if(count > 20)
                    xes.Add(p);
            }

            int min = 99999999;
            IPosition best = null;
            foreach (var position in xes)
            {
                int sum = 0;
                foreach(var p in xes)
                {
                    sum += Math.Abs(p.X - position.X) + Math.Abs(p.Y - position.Y);
                }
                if(sum < min)
                {
                    min = sum;
                    best = position;
                }
            }
            Console.WriteLine(best.X + "," + best.Y);

            int minX = 999999;
            int minY = 999999;
            int maxX = -999999;
            int maxY = -999999;

            foreach (var position in xes)
            {
                if (position.IsValid)
                {
                    minX = Math.Min(minX, position.X);
                    minY = Math.Min(minY, position.Y);
                    maxX = Math.Max(maxX, position.X);
                    maxY = Math.Max(maxY, position.Y);
                }
            }

            string[,] map = new string[maxY - minY + 2, maxX - minX + 2];

            foreach (var position in xes)
            {
                if (position.IsValid)
                {
                    map[position.Y - minY, position.X - minX] = position.Name; 
                }
            }



            /*
            for(int y  = 0; y < maxY-minY; y++)
            {
                for(int x = 0; x < maxX-minX; x++)
                {
                    if (map[y, x] != null && map[y, x] != "")
                    {
                        Console.Write(map[y, x]?.Substring(0, 1));
                    }
                    else
                        Console.Write(".");
                }
                Console.WriteLine();
            }*/

            long result = 0;
            return result;
        }
    }
}
