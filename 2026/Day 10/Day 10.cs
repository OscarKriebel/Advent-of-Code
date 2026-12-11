using System.Data;

namespace AOC {

    class Maze {
        public List<string> grid;
        public (int x, int y) start;
        public (int x, int y) end;
        public  Dictionary<(int x, int y), string> mapping;

        public Maze(List<string> grid) {
            this.grid = grid;
            //Find start and end coordinates from grid
            for(int y = 0; y < grid.Count; y++) {
                for(int x = 0; x < grid[y].Length; x++) {
                    if(grid[y][x] == '@') {
                        this.start = (x, y);
                    } else if(grid[y][x] == 'S') {
                        this.end = (x, y);
                    }
                }
            }
            //Compute route to go from end to all other positions
            this.mapping = this.Dijkstra();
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

        public (int x, int y) getSpot(string movements) {
            //Takes the string and finds out where it is on the grid following the path
            (int x, int y) current = this.start;
            foreach(char direction in movements) {
                (int x, int y) next = (0, 0);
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

    }

    //Equality comparer for list of coordinate tuples for A* map
    class CoordsEqualityComparer : IEqualityComparer<List<(int x, int y)>> {
        public bool Equals(List<(int x, int y)>? first, List<(int x, int y)>? second) {
            if(first == null || second == null || (first.Count != second.Count)) {
                return false;
            } else {
                for(int i = 0; i < first.Count; i++) {
                    if(first[i] != second[i]) {
                        return false;
                    }
                }
                return true;
            }
        }

        public int GetHashCode(List<(int x, int y)> first) {
            return first.Aggregate(0, (a, b) => a + b.GetHashCode());
        }
    }

    class Program {

        public static void Main(string[] args) {
            //Split input into the different groups of mazes
            List<List<string>> regions = File.ReadAllLines(".\\2026\\Day 10\\input.txt").Aggregate(new List<List<string>>(new List<List<string>>(){new List<string>()}), (a,b) => parseRegions(a, b)).ToList();
            List<List<Maze>> groupings = [];
            long first = 1;
            //Split the input into different regions for the series of mazes
            foreach(List<string> r in regions) {
                //Add the first column wall
                List<string> maze = Enumerable.Range(1, r.Count).Select(x => "#").ToList();
                List<Maze> group = [];
                //For each x, check until another wall is found
                for(int x = 1; x < r[0].Length; x++) {
                    bool full = true;
                    for(int y = 0; y < r.Count; y++) {
                        maze[y] += r[y][x].ToString();
                        //If found a gap, then it can't be the wall
                        if(r[y][x] != '#') {
                            full = false;
                        }
                    }
                    //If last column was a wall, create the Maze object and start with the next wall
                    if(full) {
                        //Dijkstra is computed on construction
                        group.Add(new Maze(maze));
                        maze = Enumerable.Range(1, r.Count).Select(x => "#").ToList();
                    }
                }
                //Add group of mazes together
                groupings.Add(group);
                long firstTotal = 0;
                foreach(Maze m in group) {
                    //Distance of path from start to end
                    firstTotal += m.mapping[m.start].Length;
                }
                first *= firstTotal;
            }
            //Part 2 - A* implementation using position of robot in all mazes at the same time
            long second = 1;
            foreach(List<Maze> group in groupings) {
                Dictionary<List<(int x, int y)>, string> distances = new Dictionary<List<(int x, int y)>, string>(new CoordsEqualityComparer());
                distances.Add(group.Select(x => x.start).ToList(), "");
                List<(int x, int y)> ends = group.Select(x => x.end).ToList();
                PriorityQueue<string, int> movements = new PriorityQueue<string, int>();
                movements.Enqueue("", getHeuristic(group, ""));
                //
                while(!distances.ContainsKey(ends)) {
                    //Get best movement
                    string move = movements.Dequeue();
                    //If movement leads to all ending points, then break the loop
                    //Otherwise check with all movements what the next one would look like
                    foreach(string dir in new List<string>(){"U", "D", "L", "R"}) {
                        //See where each robot would end up in their maze
                        List<(int x, int y)> locations = group.Select(x => x.getSpot(move + dir)).ToList();
                        //If combination of locations hasn't been seen before
                        if(!distances.ContainsKey(locations)) {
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
                second *= distances[ends].Length;
            }
            
            Console.WriteLine("Part 1: {0}", first);
            Console.WriteLine("Part 2: {0}", second);
        }

        public static int getHeuristic(List<Maze> mazes, string movement) {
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