using System.Text.RegularExpressions;

namespace AOC {

    class Program {


        public static void Main(string[] args) {
            List<string> input = File.ReadAllLines(".\\2026\\Day 8\\input.txt").ToList();

            string seed = input[0].Split(": ")[1];
            int start = int.Parse(input[1].Split(": ")[1]);
            int length = int.Parse(input[2].Split(": ")[1]);
            string first = "";
            string second = "";
            //For each character in the final password, recursively find what it is
            for(int i = 0; i < length; i++) {
                first += getPassword(seed, start + i - 1);
                second += getPassword(seed, start + i + 99999999999999);
            }
    
            Console.WriteLine("Part 1: " + first);
            Console.WriteLine("Part 2: " + second);
        }

        //Recursively find what the character is at an index based on the string
        public static string getPassword(string seed, long index) {
            //If provided index is in the seed, then return that character
            if(index < seed.Length) {
                return seed[(int) index].ToString();
            }
            //Based on triangular numbers, find which block the index is after the seed
            long block = (long) Math.Ceiling(((Math.Sqrt((8 * (index - seed.Length + 1)) + 1)) - 1) / 2);
            //Use this to get the index of the character that the provided index is copied from and find its character
            return getPassword(seed, block - 1 + ((long) ((Math.Pow(block, 2) + block) / 2)) + seed.Length - 1 - index);
        }    
    }
}