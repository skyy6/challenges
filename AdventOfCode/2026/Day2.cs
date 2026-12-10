using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;

namespace AoC26
{
    public class Day2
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

        public static int AddToLimitedInt(int index, int value)
        {
            int val = index + value;
            if (val > 5)
            {
                val = val - 6;
            }
            return val;
        }

        public (char, int) FindBiggestVal(int index, HashSet<char> set, HashSet<char> seen)
        {
            for (int i = 5; i > 0; i--)
            {
                int dictIndex = AddToLimitedInt(index, i);
                char val = dict.Keys.ElementAt(dictIndex);
                if (!set.Contains(val) || seen.Contains(val))
                {
                    continue;
                }
                return (val, i);
            }
            return ('r', 0);
        }

        public void AoC2part1()
        {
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

        public void AoC2part2()
        {
            List<char> charList = vals[0].ToList().Prepend('r').ToList();
            HashSet<char> set = [.. vals[0].Select(x => x)];
            HashSet<char> seen = new();
            while (set.Count > seen.Count)
            {
                if (set.Contains(currentKey) && !seen.Contains(currentKey))
                {
                    int count = charList.Count(x => x == currentKey);
                    if (count > 1)
                    {
                        count = (count * 6) - 6;
                        sum += count;
                    }
                    seen.Add(currentKey);
                }
                else
                {
                    int index = dict[currentKey] - 1;
                    (char c, int val) = FindBiggestVal(index, set, seen);
                    sum += val;
                    currentKey = c;
                }
            }
            Console.WriteLine(sum);
        }
    }
}
