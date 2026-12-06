using AOCLib;
using System;
using System.Drawing;
using System.IO;
using System.Linq;

namespace Solutions
{
    public class SolverDay06 : ISolver
    {
        public long SolvePart1(string[] lines, string text)
        {
            //Parse
            Dictionary<int, HashSet<int>> graph = new();

            foreach (string line in lines)
            {
                var left =  Convert.ToInt32(line.Split('-')[0]);
                var right = line.Split("-")[1].Split(',').Select(x => Convert.ToInt32(x)).ToList();
                for (int i = 0; i < right.Count; i++) {
                    if (graph.ContainsKey(left))
                    {
                        graph[left].Add(right[i]);
                    }
                    else
                    {
                        graph.Add(left, new HashSet<int>());
                        graph[left].Add(right[i]);
                    }
                    if (graph.ContainsKey(right[i]))
                    {
                        graph[right[i]].Add(left);
                    }
                    else
                    {
                        graph.Add(right[i], new HashSet<int>());
                        graph[right[i]].Add(left);
                    }
                }
            }

            Dictionary<(int,int), int> costs = new Dictionary<(int,int), int>();
            foreach (var k in graph.Where(x => x.Value.Count() == 2).Select(y => y.Key))
            {
                foreach (var ko in graph.Keys)
                {
                    if (k == ko) continue;
                    Queue<(int c, int d)> todos = new();
                    HashSet<int> seen = new() { k };
                    foreach (var v in graph[k])
                    {
                        seen.Add(v);
                        todos.Enqueue((v,1));
                    }
                    bool done = false;
                    while (!done)
                    {
                        var current = todos.Dequeue();
                        if(current.c == ko)
                        {
                            costs.Add((k, ko), current.d);
                            done = true;
                            break;
                        }
                        else
                        {
                            foreach (var v in graph[current.c])
                            {
                                if(!seen.Contains(v))
                                {
                                    seen.Add(v);
                                    todos.Enqueue((v,current.d + 1));
                                }
                            }
                        }
                    }
                }
            }

            //Solve
            int size = (int)Math.Sqrt(graph.Count()) - 1;

            var cornors = graph.Where(x => x.Value.Count() == 2).ToList();
            long result = graph.Where(x => cornors.All(c => c.Key != x.Key && costs[(c.Key, x.Key)] == size) ).First().Key;
            return result;
        }

        public long SolvePart2(string[] lines, string text)
        {
            //Parse
            Dictionary<int, HashSet<int>> graph = new();

            foreach (string line in lines)
            {
                var left = Convert.ToInt32(line.Split('-')[0]);
                var right = line.Split("-")[1].Split(',').Select(x => Convert.ToInt32(x)).ToList();
                for (int i = 0; i < right.Count; i++)
                {
                    if (graph.ContainsKey(left))
                    {
                        graph[left].Add(right[i]);
                    }
                    else
                    {
                        graph.Add(left, new HashSet<int>());
                        graph[left].Add(right[i]);
                    }
                    if (graph.ContainsKey(right[i]))
                    {
                        graph[right[i]].Add(left);
                    }
                    else
                    {
                        graph.Add(right[i], new HashSet<int>());
                        graph[right[i]].Add(left);
                    }
                }
            }

            //Solve
            Dictionary<int, (int y, int x)> coords = new();

            var cornors = graph.Where(x => x.Value.Count() == 2).ToList();
            var start = cornors[0];


            Queue<(int c, int d)> todos = new();
            HashSet<int> seen = new() { start.Key };
            seen.Add(start.Value.First());
            todos.Enqueue((start.Value.First(), 1));
            coords.Add(start.Key, (0, 0));
            while (todos.Count() > 0)
            {
                var current = todos.Dequeue();
                coords.Add(current.c, (0, current.d));
                foreach (var v in graph[current.c])
                {
                    if(v != start.Key && graph[v].Count() == 2)
                    {
                        seen.Add(v);
                        coords.Add(v, (0, current.d + 1));
                    }
                    else if (graph[v].Count() < 4 && !seen.Contains(v))
                    {
                        seen.Add(v);
                        todos.Enqueue((v, current.d + 1));
                    }
                }
            }

            Queue<(int c, int y, int x)> todosC = new();
            foreach(var s in seen)
            {
                foreach(var v in graph[s])
                {
                    if (!seen.Contains(v))
                    {
                        todosC.Enqueue((v, 1, coords[s].x));
                    }
                }
            }
            foreach(var s in todosC)
            {
                seen.Add(s.c);
            }
            while (todosC.Count() > 0)
            {
                var current = todosC.Dequeue();
                coords.Add(current.c, (current.y, current.x));
                foreach (var v in graph[current.c])
                {
                    if (!seen.Contains(v))
                    {
                        seen.Add(v);
                        todosC.Enqueue((v, current.y + 1, current.x));
                    }
                }
            }

            var coord1 = coords[1];
            var coord2 = coords[2];
            var coord3 = coords[3];

            if (!coords.ContainsKey(2026)) return -1;
            var coord2026 = coords[2026];

            //rotation in other axis is missing
            if (coord2.x < coord1.x)
            {
                coord1.x = -coord1.x;
                coord2.x = -coord2.x;
                coord3.x = -coord3.x;
                coord2026.x = -coord2026.x;
            }

            int diffy = 47 - coord1.y;
            int diffx = 30 - coord1.x;


            coord1.x += diffx;
            coord1.y += diffy;
            coord2.x += diffx;
            coord2.y += diffy;
            coord3.x += diffx;
            coord3.y += diffy;
            coord2026.x += diffx;
            coord2026.y += diffy;

            Console.WriteLine(coord2026.y + "," + coord2026.x);
            long result = coord2026.x;
            return result;
        }
    }
}
