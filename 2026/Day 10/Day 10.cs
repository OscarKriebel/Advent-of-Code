using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace AOC {

    class Maze {
        public List<string> grid;
        public (int x, int y) start;
        public (int x, int y) end;
        public  Dictionary<(int x, int y), string> mapping;

        public Maze(List<string> grid) {
            this.grid = grid;
            for(int y = 0; y < grid.Count; y++) {
                for(int x = 0; x < grid[y].Length; x++) {
                    if(grid[y][x] == '@') {
                        this.start = (x, y);
                    } else if(grid[y][x] == 'S') {
                        this.end = (x, y);
                    }
                }
            }
            this.mapping = this.Dijkstra();
            // foreach((int x, int y) coord in this.mapping.Keys) {
            //     Console.WriteLine("{0},{1}: {2}", coord.x, coord.y, this.mapping[coord]);
            // }
        }

        public Dictionary<(int x, int y), string> Dijkstra() {
            Dictionary<(int x, int y), string> distances = [];
            distances.Add(this.end, "");
            Queue<(int x, int y)> checking = [];
            checking.Enqueue(this.end);
            bool found = false;
            while(checking.Count > 0) {
                (int x, int y) current = checking.Dequeue();
                foreach((int x, int y) dir in new List<(int x, int y)>(){(-1, 0), (1, 0), (0, -1), (0, 1)}) {
                    if(current.x + dir.x >= 0 && current.x + dir.x < grid[0].Length && current.y + dir.y >= 0 && current.y + dir.y < grid.Count && grid[current.y + dir.y][current.x + dir.x] != '#') {
                        (int x, int y) next = (current.x + dir.x, current.y + dir.y);
                        if(!distances.ContainsKey(next)) {
                            string direction = "";
                            switch(dir) {
                                case (-1, 0): direction = "L"; break;
                                case (1, 0): direction = "R"; break;
                                case (0, -1): direction = "U"; break;
                                case (0, 1): direction = "D"; break;
                            }
                            distances.Add(next, distances[current] + direction);
                            found = next == this.start;
                            checking.Enqueue(next);
                        }
                    }
                }
            } 
            return distances;

        }

        public List<(int x, int y)> findNeighbors((int x, int y) coords) {
            List<(int x, int y)> output = [];
            foreach((int x, int y) dir in new List<(int x, int y)>(){(-1, 0), (1, 0), (0, -1), (0, 1)}) {
                if(coords.x + dir.x >= 0 && coords.x + dir.x < grid[0].Length && coords.y + dir.y >= 0 && coords.y + dir.y < grid.Count && grid[coords.y + dir.y][coords.x + dir.x] != '#') {
                    output.Add((coords.x + dir.x, coords.y + dir.y));
                }
            }
            return output;
        }

        public (int x, int y) getSpot(string movements) {
            //Takes the string and finds out where it is on the grid following the path
            (int x, int y) current = this.start;
            foreach(char direction in movements) {
                (int x, int y) next = current;
                switch(direction) {
                    case 'L': next = (current.x - 1, current.y); break;
                    case 'R': next = (current.x + 1, current.y); break;
                    case 'U': next = (current.x, current.y - 1); break;
                    case 'D': next = (current.x, current.y + 1); break;
                }
                if(grid[next.y][next.x] != '#') {
                    current = next;
                }
            }
            return current;
        }

        public void printGrid() {
            Console.WriteLine(grid.Aggregate("", (a, b) => a + "\n" + b) + "\n-----\n");
        }

        public void printGrid(string movement) {
            (int x, int y) newest = this.getSpot(movement);
            for(int y = 0; y < this.grid.Count; y++) {
                string line = "";
                for(int x = 0; x < this.grid[y].Length; x++) {
                    if(newest == (x, y)) {
                        line += "@";
                    } else if(this.start == (x, y)) {
                        line += ".";
                    } else {
                        line += this.grid[y][x].ToString();
                    }
                }
                Console.WriteLine(line);
            }
            Console.WriteLine("\n-----\n");
        }
    }

    class CoordsEqualityComparer : IEqualityComparer<List<(int x, int y)>> {
        public bool Equals(List<(int x, int y)>? first, List<(int x, int y)>? second) {
            if(first == null || second == null) {
                return false;
            } else {
                return first.All(second.Contains);
            }
        }

        public int GetHashCode(List<(int x, int y)> first) {
            return first.Aggregate(0, (a, b) => a + b.GetHashCode());
        }
    }

    class Program {

        public static void Main(string[] args) {
            List<List<string>> regions = File.ReadAllLines(".\\2026\\Day 10\\test.txt").Aggregate(new List<List<string>>(new List<List<string>>(){new List<string>()}), (a,b) => parseRegions(a, b)).ToList();
            List<List<Maze>> groupings = [];
            long first = 1;
            //Split the input into different regions for the series of mazes
            foreach(List<string> r in regions) {
                List<string> maze = Enumerable.Range(1, r.Count).Select(x => "#").ToList();
                List<Maze> group = [];
                for(int x = 1; x < r[0].Length; x++) {
                    bool full = true;
                    for(int y = 0; y < r.Count; y++) {
                        maze[y] += r[y][x].ToString();
                        if(r[y][x] != '#') {
                            full = false;
                        }
                    }
                    if(full) {
                        group.Add(new Maze(maze));
                        maze = Enumerable.Range(1, r.Count).Select(x => "#").ToList();
                    }
                }
                groupings.Add(group);
                long firstTotal = 0;
                foreach(Maze m in group) {
                    firstTotal += m.mapping[m.start].Length;
                }
                first *= firstTotal;
            }
            foreach((int x, int y) key in groupings[0][2].mapping.Keys) {
                Console.WriteLine("{0},{1} has a path of {2} from end", key.x, key.y, groupings[0][2].mapping[key]);
            }
            for(int i = 0; i < groupings[0].Count; i++) {
                (int x, int y) positiona = groupings[0][i].getSpot("RRRRDLLLLDDDR");
                int heura = getHeuristic(groupings[0], "RRRRDLLLLDDDR");
                (int x, int y) positionb = groupings[0][i].getSpot("RRRRDLLLLDDDD");
                int heurb = getHeuristic(groupings[0], "RRRRDLLLLDDDD");
                Console.WriteLine("A {0},{1} with cost {2}, B {3},{4} with cost {5}", positiona.x, positiona.y, heura, positionb.x, positionb.y, heurb);
            }
            //Part 2
            long second = 1;
            foreach(List<Maze> group in groupings) {
                Dictionary<List<(int x, int y)>, string> distances = new Dictionary<List<(int x, int y)>, string>(new CoordsEqualityComparer());
                distances.Add(group.Select(x => x.start).ToList(), "");
                PriorityQueue<string, int> movements = new PriorityQueue<string, int>();
                HashSet<string> answers = [];
                movements.Enqueue("", getHeuristic(group, ""));
                List<(int x, int y)> ends = group.Select(x => x.end).ToList();
                //Check movement in all directions and where all of the robots end up
                //If it is a new combination of positions, add it to the map and the movements to the queue
                //If it isn't a new combination of positions, check the heuristic value and compare to current value, replace movement if lower
                //Repeat checks until all robots have ended up at their end positions
                //Until answer is found
                bool found = false;
                // int count = 0;
                while(movements.Count > 0 && !found) {
                    // count++;
                    //Get best movement
                    string move = movements.Dequeue();
                    if(group.Select(x => x.getSpot(move)).ToList().All(ends.Contains)) {
                        found = true;
                    }
                    //If movement leads to all ending points, then break the loop
                    //Otherwise check with all movements what the next one would look like
                    foreach(string dir in new List<string>(){"U", "D", "L", "R"}) {
                        //See where each robot would end up in their maze
                        List<(int x, int y)> locations = group.Select(x => x.getSpot(move + dir)).ToList();
                        //If combination of locations hasn't been seen before
                        if(!distances.ContainsKey(locations)) {
                            // group.ForEach(x => x.printGrid(move + dir));
                            // Console.WriteLine("Haven't seen {0} with h_score {1}", move + dir, getHeuristic(group, move + dir));
                            //Add that to the map and add the new movement to the queue
                            distances.Add(locations, move + dir);
                            movements.Enqueue(move + dir, getHeuristic(group, move + dir) + (move + dir).Length);
                        } else {
                            //If it has been seen, then check if current movement is better than old one
                            if(distances[locations].Length > (move + dir).Length) {
                                //If it is, replace and readd to queue
                                // Console.WriteLine("Seen but better {0} with h_score {1}", move + dir, getHeuristic(group, move + dir));
                                distances[locations] = move + dir;
                                movements.Enqueue(move + dir, getHeuristic(group, move + dir) + (move + dir).Length);
                            }
                        }
                    }
                    
                }
                Console.WriteLine("{0}: {1}", distances[ends], distances[ends].Length);
                second *= distances[ends].Length;
            }
            
            Console.WriteLine("Part 1: {0}", first);
            Console.WriteLine("Part 2: {0}", second);
        }

        public static int getHeuristic(List<Maze> mazes, string movement) {
            // mazes.ForEach(x => Console.WriteLine("{0} goes to {1} with cost of {2}", movement, x.getSpot(movement), x.mapping[x.getSpot(movement)]));
            return mazes.Max(x => x.mapping[x.getSpot(movement)].Length);
        }

        public static List<List<string>> parseRegions(List<List<string>> values, string line) {
            //Function for parsing the regions from the input
            if(line.Length == 0) {
                values.Add(new List<string>());
            } else {
                values[values.Count - 1].Add(line);
            }
            return values;
        }

    }
}