using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;

namespace AoC26
{
    public class Day2
    {
        public void AoC2part1()
        {
            List<string> vals = Helper.GetListFromFile(@"C:\Users\skyy6\Desktop\aoc262.txt");

            int sum = 0;

            char currentKey = 'r';

            Dictionary<char, int> dict = new()
            {
                { 'r', 1 },
                { 'o', 2 },
                { 'y', 3 },
                { 'g', 4 },
                { 'b', 5 },
                { 'v', 6 },
            };

            foreach (char c in vals[0])
            {
                if (dict[c] == dict[currentKey])
                {
                    sum += dict.Count;
                }
                else if (dict[c] > dict[currentKey])
                {
                    sum += dict[c] - dict[currentKey];
                }
                else
                {
                    sum += dict[c] - dict[currentKey] + dict.Keys.Count;
                }
                currentKey = c;
            }
            Console.WriteLine(sum);
        }
    }
}
