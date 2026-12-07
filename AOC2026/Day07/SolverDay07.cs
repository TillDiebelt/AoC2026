using AOCLib;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Solutions
{
    public interface IPosition
    {
        public string Name { get; }
        int X { get; }
        int Y { get; }
        bool IsValid { get; }
        IList<IConstraint> contraints { get; }
        bool TrySolve();
        void AddConstraint(IConstraint constraint);
        void CreateAdvancedConstraints();
        void Solve(int x, int y);
    }

    public interface IConstraint
    {
        (bool valid, int x, int y) TryApply(ref IList<IPosition> positions);
    }

    public class Position : IPosition
    {
        public string Name { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsValid { get; set; }
        public IList<IPosition> refs;
        public IList<IConstraint> contraints { get; set; }

        public Position(string name, int x, int y, IList<IPosition> references)
        {
            Name = name;
            X = x;
            Y = y;
            IsValid = true;
            refs = references;
            contraints = new List<IConstraint>();
        }

        public Position(string name, IList<IPosition> references)
        {
            Name = name;
            IsValid = false;
            refs = references;
            contraints = new List<IConstraint>();
        }

        public bool TrySolve()
        {
            if (IsValid)
                return true;
            foreach (IConstraint c in contraints)
            {
                var s = c.TryApply(ref refs);
                if(s.valid)
                {
                    IsValid = true;
                    this.X = s.x; this.Y = s.y;
                    return true;
                }
            }
            return false;
        }

        public void AddConstraint(IConstraint constraint)
        {
            contraints.Add(constraint);
        }

        public void Solve(int x, int y)
        {
            X = x; Y = y;
            IsValid = true;
        }

        public void CreateAdvancedConstraints()
        {
            if(this.contraints.Any(x => x is MiddleConstraint) && this.contraints.Any(x => x is OffsetConstraint))
            {
                var middleConstraints = this.contraints.Where(x => x is MiddleConstraint).ToList();
                var invmiddleConstraints = this.contraints.Where(x => x is MiddleConstraintInverse).ToList();
                var offsetConstraints = this.contraints.Where(x => x is OffsetConstraint).ToList();
                int foo = (middleConstraints.Count() + invmiddleConstraints.Count());
                if(foo >= 2)
                {
                    foreach (var middleConstraint in middleConstraints)
                    {
                        MiddleConstraint mid = middleConstraint as MiddleConstraint;
                        var inter = refs.Where(x => x.Name == mid.A || x.Name == mid.B).ToList();
                        var inter2 = inter.Where(x => x.contraints.Any(y => y is MiddleConstraint)).ToList();
                        foreach(var i in inter2)
                        {
                            foreach(var m in i.contraints)
                            {
                                if(m is MiddleConstraint)
                                {
                                    MiddleConstraint bar = m as MiddleConstraint;
                                    if(bar.A == this.Name)
                                    {
                                        foreach(var i2 in this.contraints)
                                        {
                                            if (i2 is MiddleConstraint)
                                            {
                                                MiddleConstraint bar2 = i2 as MiddleConstraint;
                                                if (bar2.A == i.Name)
                                                {
                                                    TwoThirdConstraint ttC = new TwoThirdConstraint(bar2.B, bar.B);
                                                    this.contraints.Add(ttC);
                                                }
                                                if (bar2.B == i.Name)
                                                {
                                                    TwoThirdConstraint ttC = new TwoThirdConstraint(bar2.A, bar.B);
                                                    this.contraints.Add(ttC);
                                                }
                                            }
                                        }
                                    }

                                    if (bar.B == this.Name)
                                    {
                                        foreach (var i2 in this.contraints)
                                        {
                                            if (i2 is MiddleConstraint)
                                            {
                                                MiddleConstraint bar2 = i2 as MiddleConstraint;
                                                if (bar2.A == i.Name)
                                                {
                                                    TwoThirdConstraint ttC = new TwoThirdConstraint(bar2.B, bar.A);
                                                    this.contraints.Add(ttC);
                                                }
                                                if (bar2.B == i.Name)
                                                {
                                                    TwoThirdConstraint ttC = new TwoThirdConstraint(bar2.A, bar.A);
                                                    this.contraints.Add(ttC);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                foreach(var middleConstraint in middleConstraints)
                {
                    MiddleConstraint mid = middleConstraint as MiddleConstraint;
                    foreach(var offsetConstraint in offsetConstraints)
                    {
                        OffsetConstraint off = offsetConstraint as OffsetConstraint;
                        if (off.A == mid.A)
                        {
                            OffsetConstraint advConst = new OffsetConstraint(mid.B, off.offsetX, off.offsetY);
                            this.contraints.Add(advConst);
                        }
                        if (off.A == mid.B)
                        {
                            OffsetConstraint advConst = new OffsetConstraint(mid.A, off.offsetX, off.offsetY);
                            this.contraints.Add(advConst);
                        }
                    }
                }
            }
        }
    }

    public class MiddleConstraint : IConstraint
    {
        public string A { get; set; }
        public string B { get; set; }

        public MiddleConstraint(string a, string b)
        {
            A = a; B = b;
        }

        public (bool valid, int x, int y) TryApply(ref IList<IPosition> positions)
        {
            var pois = positions.Where(x => x.Name == A || x.Name == B).ToList();
            if (pois.Count() != 2) throw new Exception("WTF");
            if (pois.All(x => x.IsValid))
            {
                int X = (pois[0].X + pois[1].X) / 2;
                int Y = (pois[0].Y + pois[1].Y) / 2;
                return (true, X, Y);
            }
            return (false, 0, 0);
        }
    }

    public class TwoThirdConstraint : IConstraint
    {
        public string Closer { get; set; }
        public string Further { get; set; }

        public TwoThirdConstraint(string close, string far)
        {
            Closer = close; Further = far;
        }

        public (bool valid, int x, int y) TryApply(ref IList<IPosition> positions)
        {
            var farP = positions.Where(x => x.Name == Further).ToList();
            var closeP = positions.Where(x => x.Name == Closer).ToList();
            if (farP.Count() + closeP.Count() != 2) throw new Exception("WTF");
            if (farP.All(x => x.IsValid) && closeP.All(x => x.IsValid))
            {
                int X = (farP[0].X - closeP[0].X) / 3;
                int Y = (farP[0].Y - closeP[0].Y) / 3;

                return (true, closeP[0].X+X, closeP[0].Y + Y);
            }
            return (false, 0, 0);
        }
    }

    public class MiddleConstraintInverse : IConstraint
    {
        public string Middle { get; set; }
        public string Other { get; set; }

        public MiddleConstraintInverse(string middle, string other)
        {
            Middle = middle;
            Other = other;
        }

        public (bool valid, int x, int y) TryApply(ref IList<IPosition> positions)
        {
            var poisMiddle = positions.Where(x => x.Name == Middle).ToList();
            var poisOther = positions.Where(x => x.Name == Other).ToList();
            if (poisMiddle.Count() != 1) throw new Exception("WTF");
            if (poisOther.Count() != 1) throw new Exception("WTF");
            if (poisOther.All(x => x.IsValid) && poisMiddle.All(x => x.IsValid))
            {
                int X = (poisMiddle[0].X - poisOther[0].X) + poisMiddle[0].X;
                int Y = (poisMiddle[0].Y - poisOther[0].Y) + poisMiddle[0].Y;
                return (true, X, Y);
            }
            return (false, 0, 0);
        }
    }


    public class OffsetConstraint : IConstraint
    {
        public string A { get; set; }
        public int offsetX { get; set; }
        public int offsetY { get; set; }

        public OffsetConstraint(string a, int x, int y)
        {
            A = a;
            offsetX = x;
            offsetY = y;
        }

        public (bool valid, int x, int y) TryApply(ref IList<IPosition> positions)
        {
            var pois = positions.Where(x => x.Name == A).ToList();
            if (pois.Count() != 1) throw new Exception("WTF");
            if (pois.All(x => x.IsValid))
            {
                int X = (pois[0].X + offsetX);
                int Y = (pois[0].Y + offsetY);
                return (true, X, Y);
            }
            return (false, 0, 0);
        }
    }

    public class SolverDay07 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            //Parse
            Dictionary<string, IPosition> positionDic = new Dictionary<string, IPosition>();
            List<IPosition> positions = new List<IPosition>();
            foreach (string line in lines)
            {
                var splits = line.Split(' ');
                if (line.Contains("at"))
                {
                    var coords = splits[splits.Count() - 1].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    if (!positionDic.ContainsKey(splits[0]))
                    {
                        Position position = new Position(splits[0], coords[0], coords[1], positions);
                        positionDic.Add(splits[0], position);
                    }
                    else
                    {
                        positionDic[splits[0]].Solve(coords[0], coords[1]);
                    }
                }
                if (line.Contains("between"))
                {
                    string myName = splits[0];
                    string firstOther = splits[3];
                    string secondOther = splits[splits.Count() - 1].Trim();

                    if(!positionDic.ContainsKey(myName))
                    {
                        Position position = new Position(myName, positions);
                        positionDic.Add(myName, position);
                    }
                    MiddleConstraint middleConstraint = new MiddleConstraint(firstOther, secondOther);
                    positionDic[myName].AddConstraint(middleConstraint);

                    if (!positionDic.ContainsKey(firstOther))
                    {
                        Position position = new Position(firstOther, positions);
                        positionDic.Add(firstOther, position);
                    }
                    MiddleConstraintInverse middleConstraintA = new MiddleConstraintInverse(myName, secondOther);
                    positionDic[firstOther].AddConstraint(middleConstraintA);

                    if (!positionDic.ContainsKey(secondOther))
                    {
                        Position position = new Position(secondOther, positions);
                        positionDic.Add(secondOther, position);
                    }
                    MiddleConstraintInverse middleConstraintB = new MiddleConstraintInverse(myName, firstOther);
                    positionDic[secondOther].AddConstraint(middleConstraintB);
                }
                if (line.Contains("from"))
                {
                    var coords = splits[2].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    string myName = splits[0];
                    string otherName = splits[splits.Count() - 1].Trim();

                    if (!positionDic.ContainsKey(myName))
                    {
                        Position position = new Position(myName, positions);
                        positionDic.Add(myName, position);
                    }
                    OffsetConstraint offsetConst = new OffsetConstraint(otherName, coords[0], coords[1]);
                    positionDic[myName].AddConstraint(offsetConst);

                    if (!positionDic.ContainsKey(otherName))
                    {
                        Position position = new Position(otherName, positions);
                        positionDic.Add(otherName, position);
                    }
                    OffsetConstraint offsetConstB = new OffsetConstraint(myName, -coords[0], -coords[1]);
                    positionDic[otherName].AddConstraint(offsetConstB);
                }
            }

            foreach (var v in positionDic.Values)
            {
                v.CreateAdvancedConstraints();
                positions.Add(v);
            }
            IPosition goal = positions.Where(x => x.Name == "SHOVEL").First();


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
            Dictionary<string, IPosition> positionDic = new Dictionary<string, IPosition>();
            List<IPosition> positions = new List<IPosition>();
            foreach (string line in lines)
            {
                var splits = line.Split(' ');
                if (line.Contains("at"))
                {
                    var coords = splits[splits.Count() - 1].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    if (!positionDic.ContainsKey(splits[0]))
                    {
                        Position position = new Position(splits[0], coords[0], coords[1], positions);
                        positionDic.Add(splits[0], position);
                    }
                    else
                    {
                        positionDic[splits[0]].Solve(coords[0], coords[1]);
                    }
                }
                if (line.Contains("between"))
                {
                    string myName = splits[0];
                    string firstOther = splits[3];
                    string secondOther = splits[splits.Count() - 1].Trim();

                    if (!positionDic.ContainsKey(myName))
                    {
                        Position position = new Position(myName, positions);
                        positionDic.Add(myName, position);
                    }
                    MiddleConstraint middleConstraint = new MiddleConstraint(firstOther, secondOther);
                    positionDic[myName].AddConstraint(middleConstraint);

                    if (!positionDic.ContainsKey(firstOther))
                    {
                        Position position = new Position(firstOther, positions);
                        positionDic.Add(firstOther, position);
                    }
                    MiddleConstraintInverse middleConstraintA = new MiddleConstraintInverse(myName, secondOther);
                    positionDic[firstOther].AddConstraint(middleConstraintA);

                    if (!positionDic.ContainsKey(secondOther))
                    {
                        Position position = new Position(secondOther, positions);
                        positionDic.Add(secondOther, position);
                    }
                    MiddleConstraintInverse middleConstraintB = new MiddleConstraintInverse(myName, firstOther);
                    positionDic[secondOther].AddConstraint(middleConstraintB);
                }
                if (line.Contains("from"))
                {
                    var coords = splits[2].Split(",").Select(x => Convert.ToInt32(x.Trim())).ToList();
                    string myName = splits[0];
                    string otherName = splits[splits.Count() - 1].Trim();

                    if (!positionDic.ContainsKey(myName))
                    {
                        Position position = new Position(myName, positions);
                        positionDic.Add(myName, position);
                    }
                    OffsetConstraint offsetConst = new OffsetConstraint(otherName, coords[0], coords[1]);
                    positionDic[myName].AddConstraint(offsetConst);

                    if (!positionDic.ContainsKey(otherName))
                    {
                        Position position = new Position(otherName, positions);
                        positionDic.Add(otherName, position);
                    }
                    OffsetConstraint offsetConstB = new OffsetConstraint(myName, -coords[0], -coords[1]);
                    positionDic[otherName].AddConstraint(offsetConstB);
                }
            }

            foreach (var v in positionDic.Values)
            {
                v.CreateAdvancedConstraints();
                positions.Add(v);
            }
            IPosition goal = positions.Where(x => x.Name == "X").First();

            //Solve
            int run = 0;
            while (!goal.IsValid)
            {
                foreach (var position in positions)
                {
                    position.TrySolve();
                }
                var invalidPs = positions.Where(x => !x.IsValid).ToList();
                run++;
            }
            Console.WriteLine(goal.X + "," + goal.Y);
            long result = 0;
            return result;
        }
    }
}
