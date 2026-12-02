using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace AoC26
{
    public class Helper
    {
        public static List<string> GetListFromFile(string path)
        {
            string input;
            List<string> vals = new List<string>();
            string pathSource = @$"{path}";
            using (FileStream fs = new FileStream(pathSource, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    while ((input = sr.ReadLine()) != null)
                    {
                        vals.Add(input);
                    }
                }
            }
            return vals;
        }

        public static List<int[]> GetSplitIntArrListFromFile(string path, char c)
        {
            string input;
            List<string> vals = new List<string>();
            List<int[]> split = new List<int[]>();
            string pathSource = @$"{path}";
            using (FileStream fs = new FileStream(pathSource, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    while ((input = sr.ReadLine()) != null)
                    {
                        //vals.Add(input);
                        int[] coords = input.Split(c).Select(x => int.Parse(x)).ToArray();
                        split.Add(coords);
                    }
                }
            }
            return split;
        }

        public static List<char[]> GetCharListFromFileDay4(string path)
        {
            string input;
            List<char[]> chars = new List<char[]>();
            string pathSource = @$"{path}";
            using (FileStream fs = new FileStream(pathSource, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    while ((input = sr.ReadLine()) != null)
                    {
                        input = $".{input}.";
                        chars.Add(input.ToCharArray());
                    }
                }
            }
            return chars;
        }

        public static List<string> GetInputFromConsoleRead()
        {
            List<string> list = new();
            while (true)
            {
                string input = Console.ReadLine();
                if (input == "exit")
                {
                    break;
                }
                list.Add(input);
            }
            return list;
        }

        public static List<string> SplitStringReturnList(char c)
        {
            string input;
            List<string> vals = new List<string>();
            string pathSource = @"C:\Users\skyy6\Desktop\aoc25files\aoc256.txt";
            using (FileStream fs = new FileStream(pathSource, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    while ((input = sr.ReadLine()) != null)
                    {
                        vals = input.Split(c).ToList();
                    }
                }
            }
            return vals;
        }

        public static List<List<string>> SplitStringReturnListOfList(char c)
        {
            string input;
            List<List<string>> vals = new();
            string pathSource = @"C:\Users\skyy6\Desktop\aoc25files\aoc256.txt";
            using (FileStream fs = new FileStream(pathSource, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    while ((input = sr.ReadLine()) != null)
                    {
                        vals.Add(input.Split(c).Where(x => x != "").ToList());
                    }
                }
            }
            return vals;
        }

        public static List<long> SplitStringReturnLongList(char c)
        {
            string input;
            List<long> vals = new();
            string pathSource = @"C:\Users\skyy6\Desktop\aoc252.txt";
            using (FileStream fs = new FileStream(pathSource, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    while ((input = sr.ReadLine()) != null)
                    {
                        vals.Add(long.Parse(input.Split(c)[0]));
                        vals.Add(long.Parse(input.Split(c)[1]));
                    }
                }
            }
            return vals;
        }
    }
}
