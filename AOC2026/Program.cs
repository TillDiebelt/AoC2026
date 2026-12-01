using System;
using Solutions;

namespace Solutions
{
    class Program
    {
        public static int day = 1;
        public static ISolver solver = new SolverDay01();
        public static string inputPath = "../../../input/inputDay" + day;
        public static string inputPathTest = "../../../input/inputTest";

        static void Main(string[] args)
        {
            string input = File.ReadAllText(inputPath).Replace("\r", "");
            string[] lines = input.Split('\n');

            Console.WriteLine("AOC 2026 Day " + day);
            Console.WriteLine("Solution Part 1:");
            Console.WriteLine(solver.SolvePart1(lines, input));
            Console.WriteLine("Solution Part 2:");
            Console.WriteLine(solver.SolvePart2(lines, input));


            input = File.ReadAllText(inputPathTest).Replace("\r", "");
            lines = input.Split('\n');
            Console.WriteLine("\nTests:");
            var test1 = solver.SolvePart1(lines, input);
            Console.WriteLine(test1);
            if (test1 == 2) Console.WriteLine("test 1 successful"); else Console.WriteLine("test 1 failed");
            var test2 = solver.SolvePart2(lines, input);
            Console.WriteLine(test2);
            if (test2 == 4) Console.WriteLine("test 2 successful"); else Console.WriteLine("test 2 failed");

            Console.WriteLine("\nPress enter to leave:");
            Console.ReadLine();
        }

    }
}
