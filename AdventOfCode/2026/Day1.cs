using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AoC26
{
    public class Day1
    {
        public void AoC1part1()
        {
            List<string> vals = Helper.GetListFromFile(@"C:\Users\skyy6\Desktop\aoc261.txt");
            List<int> common = new();
            Dictionary<int, int> dict = new Dictionary<int, int>();

            foreach (string val in vals)
            {
                int number = int.Parse(val.Substring(0, val.Length));
                if (dict.ContainsKey(number))
                {
                    dict[number]++;
                }
                else
                {
                    dict.Add(number, 0);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                var test = dict.Values.Max();
                var val = dict.FirstOrDefault(x => x.Value == test);
                common.Add(val.Key);
                Console.WriteLine(val.Key);
                dict.Remove(val.Key);
            }

            Console.WriteLine("Multiplied = " + common.Aggregate((x, y) => x * y));
        }

        public void AoC1part2()
        {
            List<string> vals = Helper.GetListFromFile(@"C:\Users\skyy6\Desktop\aoc261.txt");
            List<int> common = new();
            Dictionary<int, int> dict = new Dictionary<int, int>();

            foreach (string val in vals)
            {
                int number = int.Parse(val.Substring(0, val.Length));
                if (dict.ContainsKey(number))
                {
                    dict[number]++;
                }
                else
                {
                    dict.Add(number, 0);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                var test = dict.Values.Min();
                var val = dict.FirstOrDefault(x => x.Value == test);
                common.Add(val.Key);
                Console.WriteLine(val.Key);
                dict.Remove(val.Key);
            }

            Console.WriteLine("Multiplied = " + common.Aggregate((x, y) => x * y));
        }
    }
}
