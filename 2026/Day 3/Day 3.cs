using System.ComponentModel;
using System.Numerics;

namespace AOC {

    class Program {

        public static void Main(string[] args) {
            string[] input = File.ReadAllLines(".\\2026\\Day 3\\input.txt");
            HashSet<(int x, int y)> grid = [];
            int height = input.Length;
            int width = input[0].Length;
            //Keep track of all tree locations, as checking for coordinates is O(1) time
            for(int y = 0; y < height; y++) {
                for(int x = 0; x < width; x++) {
                    if(input[y][x] == '#') {
                        grid.Add((x, y));
                    }
                }
            }

            int first = 0;
            int second = 0;
            foreach((int x, int y) tree in grid) {
                //Check every possible location for the following corner of the square
                //Based on the location and size of the grid, this could be optimized to select only the valid spots for the next corner
                for(int diffy = 0; diffy < height-1-tree.y; diffy++) {
                    for(int diffx = 1; diffx < width-tree.x; diffx++) {
                        if(grid.Contains((tree.x + diffx, tree.y + diffy)) && grid.Contains((tree.x + diffx - diffy, tree.y + diffx + diffy)) && grid.Contains((tree.x - diffy, tree.y + diffx))) {
                            if(diffy == 0) {
                                first++;
                            }
                            second++;
                        }
                    }
                }
            }          

            Console.WriteLine("Part 1: " + first.ToString());
            Console.WriteLine("Part 2: " + second.ToString());
        }
    }
}