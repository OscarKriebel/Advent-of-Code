using System.ComponentModel;
using System.Numerics;

namespace AOC {

    class Program {

        public static void Main(string[] args) {
            //Add r to start as starting position
            string input = "r" + File.ReadAllLines(".\\2026\\Day 2\\input.txt")[0];
            Dictionary<char, int> appearances = [];

            //Create distance mapping between each combination of colors
            Dictionary<(char, char), int> distances = [];
            char[] colors = ['r','o','y','g','b','v'];
            foreach (char a in colors) {
                foreach (char b in colors) {
                    int distance = colors.IndexOf(b) - colors.IndexOf(a);
                    if (distance < 1) {
                        distance = colors.Length + distance;
                    }
                    distances.Add((a, b), distance);
                }
                appearances.Add(a, 0);
            }

            //Get second answer by reorganizing characters in reverse order and recompute
            string reoganized = "";
            foreach (char color in input.ToCharArray()) {
                appearances[color]++;
            }

            //Make string from number of appearances of color in reversed order
            foreach (char color in new char[]{'r', 'v', 'b', 'g', 'y', 'o'}) {
                reoganized += new string(color, appearances[color]);
            }

            Console.WriteLine("Part 1: " + getDistance(input, distances).ToString());
            Console.WriteLine("Part 2: " + getDistance(reoganized, distances).ToString());
        }

        public static int getDistance(string sequence, Dictionary<(char, char), int> mapping) {
            int total = 0;
            for(int i = 0; i < sequence.Length - 1; i++) {
                total += mapping[(sequence[i], sequence[i+1])];
            }
            return total;
        }
    }
}