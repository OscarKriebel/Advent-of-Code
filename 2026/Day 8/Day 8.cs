using System.Text.RegularExpressions;

namespace AOC {

    class Program {


        public static void Main(string[] args) {
            List<string> input = File.ReadAllLines(".\\2026\\Day 8\\input.txt").ToList();

            string seed = input[0].Split(": ")[1];
            int start = int.Parse(input[1].Split(": ")[1]);
            int end = int.Parse(input[2].Split(": ")[1]);
            int pos = 1;
            while(seed.Length < start + end) {
                // Console.WriteLine(seed + " + " + seed.Substring(pos-1,pos).ToCharArray().Reverse().Aggregate("", (a, b) => a + b));
                seed += seed.Substring(pos-1,pos).ToCharArray().Reverse().Aggregate("", (a, b) => a + b);
                pos++;
            }

            Console.WriteLine("Part 1: " + seed.Substring(start-1, end));
            Console.WriteLine("Part 2: ");
        }
    
    }
}