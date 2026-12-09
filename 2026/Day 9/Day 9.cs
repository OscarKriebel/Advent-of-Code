namespace AOC {

    class Program {

        public static void Main(string[] args) {
            List<List<char>> input = File.ReadAllLines(".\\2026\\Day 9\\input.txt").ToList().Select(x => x.ToCharArray().ToList()).ToList();
 
            //Loop through input grid and update, end loop when nothing changes for all forced changes
            bool changed = true;
            while(changed) {
                changed = false;
                //For each damaged spot on the grid
                for(int y = 0; y < input.Count; y++) {
                    for(int x = 0; x < input[y].Count; x++) {
                        if(input[y][x] == '.') {
                            //Check in all four ordinal directions if it is blocked, connected or neither
                            //Indexes 0 = up, 1 = right, 2 = down, 3 = left
                            //Values are 0 for not connected or blocked in that direction, 1 if it is blocked, 2 if it is connected
                            List<int> connection = new List<int>(){0, 0, 0, 0};
                            //Up
                            if(y - 1 < 0 || "#-JL".Contains(input[y - 1][x])) {
                                connection[0] = 1;
                            } else if(y - 1 >= 0 && "|7F".Contains(input[y - 1][x])) {
                                connection[0] = 2;
                            }
                            //Right
                            if(x + 1 >= input[y].Count || "#|FL".Contains(input[y][x + 1])) {
                                connection[1] = 1;
                            } else if(x + 1 < input[y].Count && "-7J".Contains(input[y][x + 1])) {
                                connection[1] = 2;
                            }
                            //Down
                            if(y + 1 >= input.Count || "#-7F".Contains(input[y + 1][x])) {
                                connection[2] = 1;
                            } else if(y + 1 < input.Count && "|JL".Contains(input[y + 1][x])) {
                                connection[2] = 2;
                            }
                            //Left
                            if(x - 1 < 0 || "#|J7".Contains(input[y][x - 1])) {
                                connection[3] = 1;
                            } else if(x - 1 >= 0 && "-FL".Contains(input[y][x - 1])) {
                                connection[3] = 2;
                            }

                            if(connection.Aggregate(0, (a,b) => b == 1 ? a + 1 : a) == 2) {
                                //If blocked in two directions, then it must connect the other two
                                changed = true;
                                if(connection[0] == 1) {
                                    if(connection[1] == 1) {
                                        input[y][x] = '7';
                                    } else if(connection[2] == 1) {
                                        input[y][x] = '-';
                                    } else if(connection[3] == 1) {
                                        input[y][x] = 'F';
                                    }
                                } else if(connection[1] == 1) {
                                    if(connection[2] == 1) {
                                        input[y][x] = 'J';
                                    } else if(connection[3] == 1) {
                                        input[y][x] = '|';
                                    }
                                } else if(connection[2] == 1) {
                                    if(connection[3] == 1) {
                                        input[y][x] = 'L';
                                    }
                                } 
                            } else if(connection.Aggregate(0, (a,b) => b == 2 ? a + 1 : a) == 2) {
                                //If connected in two directions, then it must connect those two
                                changed = true;
                                if(connection[0] == 2) {
                                    if(connection[1] == 2) {
                                        input[y][x] = 'L';
                                    } else if(connection[2] == 2) {
                                        input[y][x] = '|';
                                    } else if(connection[3] == 2) {
                                        input[y][x] = 'J';
                                    }
                                } else if(connection[1] == 2) {
                                    if(connection[2] == 2) {
                                        input[y][x] = 'F';
                                    } else if(connection[3] == 2) {
                                        input[y][x] = '-';
                                    }
                                } else if(connection[2] == 2) {
                                    if(connection[3] == 2) {
                                        input[y][x] = '7';
                                    }
                                } 
                            }
                        }
                    }
                }
            }

            // File.WriteAllLines(".\\2026\\Day 9\\output.txt", input.Select(x => new string(x.ToArray())));
            Console.WriteLine("Part 1: " + getPrintTime(input).ToString());
            Console.WriteLine("Part 2: ");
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