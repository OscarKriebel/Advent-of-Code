using System.Data;

namespace AOC {

    class Room {
        public char name;
        public List<string> recursive;
        public Dictionary<(char from, char to), long> distances;

        public Room(char name, List<string> recursive, List<string> maze) {
            this.name = name;
            this.recursive = recursive;
            this.distances = this.Dijkstra(maze);
        }

        //All mazes have an entrace from the middle of each side
        //For each side, figure out which other sides it can reach and how many steps that takes
        //Automatically adds to and from, as well as from and to
        private Dictionary<(char from, char to), long> Dijkstra(List<string> maze) {
            Dictionary<(char from, char to), long> output = [];
            int length = maze[0].Length;
            List<(int x, int y)> sides = new List<(int x, int y)>(){(0, (length - 1) / 2), ((length - 1) / 2, 0), (length - 1, (length - 1) / 2), ((length - 1) / 2, length - 1)};
            foreach((int x, int y) side in sides) {
                Dictionary<(int x, int y), int> distances = [];
                Queue<(int x, int y)> looking = new Queue<(int x, int y)>();
                looking.Enqueue(side);
                distances.Add(side, 0);
                while(looking.Count > 0) {
                    (int x, int y) current = looking.Dequeue();
                    foreach((int x, int y) dir in new List<(int x, int y)>(){(-1, 0), (1, 0), (0, -1), (0, 1)}) {
                        (int x, int y) next = (current.x + dir.x, current.y + dir.y);
                        if(!distances.ContainsKey(next) && next.x >= 0 && next.x < length && next.y >= 0 && next.y < length && maze[next.y][next.x] == '.') {
                            distances.Add(next, distances[current] + 1);
                            looking.Enqueue(next);
                        }
                    }
                }
                foreach((int x, int y) other in sides) {
                    if(other != side && distances.ContainsKey(other)) {
                        output.Add((this.getSide(side, length), this.getSide(other, length)), (long) distances[other]);
                    }
                }
            }
            return output;
        }

        private char getSide((int x, int y) coords, int length) {
            int mid = (int) ((length - 1) / 2);
            if(coords == (0, mid)) {
                return 'L';
            } else if(coords == (mid, 0)) {
                return 'U';
            } else if(coords == (length - 1, mid)) {
                return 'R';
            } else if(coords == (mid, length - 1)) {
                return 'D';
            } else {
                return ' ';
            }
        }
    }
    class Program {

        public static void Main(string[] args) {
            List<List<string>> input = File.ReadAllLines(".\\2026\\Day 12\\test.txt").Aggregate("", (a, b) => a + "\n" + b).Split("\n\n\n").Select(x => x.Split("\n\n").ToList()).ToList();
            Dictionary<char, Room> rooms = [];
            foreach(List<string> group in input) {
                char name = char.Parse(group[0].Split("\"")[1]);
                rooms.Add(name, new Room(name, group[1].Split("\n").ToList(), group[2].Split("\n").ToList()));
            }

            foreach(char key in rooms.Keys) {
                Console.WriteLine("{0}: {1}", rooms[key].name, string.Join(", ", rooms[key].distances.Keys.Select(x => x.from.ToString() + " -> " + x.to.ToString() + " in " + rooms[key].distances[x].ToString())));
            }

            Console.WriteLine("Part 1: ");
            Console.WriteLine("Part 2: ");
        }

    }
}