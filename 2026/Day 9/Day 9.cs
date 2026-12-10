namespace AOC {

    class Program {

        public static void Main(string[] args) {
            List<List<char>> input = File.ReadAllLines(".\\2026\\Day 9\\input.txt").Select(x => x.ToCharArray().ToList()).ToList();
            List<(int x, int y)> undamaged = [];
            //Loop through input grid and update, end loop when nothing changes for all forced changes
            bool changed = true;
            while(changed) {
                changed = false;
                //For each damaged spot on the grid
                for(int y = 0; y < input.Count; y++) {
                    for(int x = 0; x < input[y].Count; x++) {
                        if(input[y][x] == '.') {
                            //See what it can possibly be. If only one option then change it
                            List<char> possible = getPossibleFills(input, (x, y));
                            if(possible.Count == 1) {
                                input[y][x] = possible[0];
                                changed = true;
                            }
                        } else if(input[y][x] != '#') {
                            undamaged.Add((x, y));
                        }
                    }
                }
            }
            string first = getPrintTime(input).ToString();

            //Part 2, same as part 1 but with added adding conditions to check if adding in a trace would cause a loop
           changed = true;
            while(changed) {
                changed = false;
                for(int y = 0; y < input.Count; y++) {
                    for(int x = 0; x < input[y].Count; x++) {
                        //Is damaged
                        if(input[y][x] == '.') {
                            //Find all possible traces for that position
                            List<char> possible = getPossibleFills(input, (x, y));
                            if(possible.Count == 1) {
                                //If forced, then set that value
                                input[y][x] = possible[0];
                                changed = true;
                            } else if(possible.Count > 1) {
                                //If multiple, see where the incoming connection is
                                (int x, int y) previous = (-1, -1);
                                if(y - 1 >= 0 && "|7F".Contains(input[y - 1][x])) {
                                    previous = (x, y - 1);
                                } else if(y + 1 < input.Count && "|JL".Contains(input[y + 1][x])) {
                                    previous = (x, y + 1);
                                } else if(x - 1 >= 0 && "-FL".Contains(input[y][x - 1])) {
                                    previous = (x - 1, y);
                                } else if(x + 1 < input[y].Count && "-7J".Contains(input[y][x + 1])) {
                                    previous = (x + 1, y);
                                }
                                if(previous != (-1, -1)) {
                                    List<char> good = [];
                                    //For each possible trace
                                    foreach(char poss in possible) {
                                        input[y][x] = poss;
                                        //See if putting it there would lead to an immediate loop, if not then it is still valid
                                        if(!isLooping(input, pathNext(poss, (x, y), previous), (x, y))) {
                                            good.Add(poss);
                                        }
                                    }
                                    input[y][x] = '.';
                                    //If only one valid remaining option, change it
                                    if(good.Count == 1) {
                                        input[y][x] = good[0];
                                        changed = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine("Part 1: " + first);
            Console.WriteLine("Part 2: " + getPrintTime(input).ToString());
        }

        public static bool isLooping(List<List<char>> grid, (int x, int y) p, (int x, int y) c) {
            List<(int x, int y)> seen = [];
            (int x, int y) current = c;
            (int x, int y) previous = p;
            //If we haven't gotten back to the start
            while(current != p) {
                if(grid[current.y][current.x] == '.') {
                    //Ends at an empty space so it isn't a loop
                    return false;
                }
                //Add where we are and move to the next spot
                seen.Add(current);
                (int x, int y) next = pathNext(grid[current.y][current.x], current, previous);
                previous = current;
                current = next;
                // Console.WriteLine("Checking {0} at {1},{2} from previous {3},{4}", grid[current.y][current.x], current.x, current.y, previous.x, previous.y);
            }
            //End of loop means that we have gotten back to a start and therefore a loop
            return true;
        }

        public static (int x, int y) pathNext(char trace, (int x, int y) coords, (int x, int y) previous) {
            switch(trace) {
                    case '|': 
                        return (coords.x, (2 * coords.y) - previous.y);
                    case '-':
                        return ((2 * coords.x) - previous.x, coords.y);
                    case 'F':
                        if(coords.x == previous.x) {
                            return (coords.x + 1, coords.y);
                        } else {
                            return (coords.x, coords.y + 1);
                        }
                    case '7':
                        if(coords.x == previous.x) {
                            return (coords.x - 1, coords.y);
                        } else {
                            return (coords.x, coords.y + 1);
                        }
                    case 'L':
                        if(coords.x == previous.x) {
                            return (coords.x + 1, coords.y);
                        } else {
                            return (coords.x, coords.y - 1);
                        }
                    case 'J':
                        if(coords.x == previous.x) {
                            return (coords.x - 1, coords.y);
                        } else {
                            return (coords.x, coords.y - 1);
                        }
                    default:
                        return (-1, -1);
                }
        }

        public static List<char> getPossibleFills(List<List<char>> grid, (int x, int y) coords) {
            //Check in all four ordinal directions if it is blocked, connected or neither
            //If the direction is blocked, remove all connectors from that direction
            //If it has a connection, then keep only those that can connect to it
            List<char> output = new List<char>(){'F','7','L','J','|','-'};
            //Up
            if(coords.y - 1 < 0 || "#-JL".Contains(grid[coords.y - 1][coords.x])) {
                output = output.Except(new List<char>(){'|', 'J', 'L'}).ToList();
            } else if(coords.y - 1 >= 0 && "|7F".Contains(grid[coords.y - 1][coords.x])) {
                output = output.Intersect(new List<char>(){'|', 'J', 'L'}).ToList();
            }
            //Right
            if(coords.x + 1 >= grid[coords.y].Count || "#|FL".Contains(grid[coords.y][coords.x + 1])) {
                output = output.Except(new List<char>(){'-', 'F', 'L'}).ToList();
            } else if(coords.x + 1 < grid[coords.y].Count && "-7J".Contains(grid[coords.y][coords.x + 1])) {
                output = output.Intersect(new List<char>(){'-', 'F', 'L'}).ToList();
            }
            //Down
            if(coords.y + 1 >= grid.Count || "#-7F".Contains(grid[coords.y + 1][coords.x])) {
                output = output.Except(new List<char>(){'|', '7', 'F'}).ToList();
            } else if(coords.y + 1 < grid.Count && "|JL".Contains(grid[coords.y + 1][coords.x])) {
                output = output.Intersect(new List<char>(){'|', '7', 'F'}).ToList();
            }
            //Left
            if(coords.x - 1 < 0 || "#|J7".Contains(grid[coords.y][coords.x - 1])) {
                output = output.Except(new List<char>(){'-', 'J', '7'}).ToList();
            } else if(coords.x - 1 >= 0 && "-FL".Contains(grid[coords.y][coords.x - 1])) {
                output = output.Intersect(new List<char>(){'-', 'J', '7'}).ToList();
            }
            return output;
        }

        public static long getPrintTime(List<List<char>> grid) {
            long total = 0;
            for(int y = 0; y < grid.Count; y++) {
                for(int x = 0; x < grid[y].Count; x++) {
                    long factor = 1 + y + (x * 1000);
                    switch(grid[y][x]) {
                        case '|': total += 2 * factor; break;
                        case '-': total += 3 * factor; break;
                        case 'F': total += 5 * factor; break;
                        case '7': total += 7 * factor; break;
                        case 'L': total += 11 * factor; break;
                        case 'J': total += 13 * factor; break;
                    }
                }
            }
            return total;
        }
    }
}