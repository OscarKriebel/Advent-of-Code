using System.Text.RegularExpressions;

namespace AOC {

    class Program {

        public static void Main(string[] args) {
            string[] input = File.ReadAllLines(".\\2026\\Day 7\\input.txt");
            Queue<string> processing = [];
            Dictionary<string, (int x, int y)> positions = [];
            foreach(string line in input) {
                if(line.Contains(" is at ")) {
                    List<int> coords = Regex.Matches(line, @"\d+").Select(x => int.Parse(x.Value)).ToList();
                    positions.Add(line.Split(" is at ")[0], (coords[0], coords[1]));
                } else {
                    processing.Enqueue(line);
                }
            }
            int count = 0;
            while(processing.Count > 0 && count < 100000) {
                count += 1;
                Console.WriteLine(processing.Count.ToString());
                string line = processing.Dequeue();
                string current = line.Split(" is ")[0];
                //A is distance from B
                if(!positions.ContainsKey(current)) {
                    if(line.Contains(" from ")) {
                        string from = line.Split(" is ")[1].Split(" from ")[1];
                        //If we don't know A but know B then just do distance from A to B
                        if(positions.ContainsKey(from)) {
                            List<int> values = Regex.Matches(line, @"[-+]\d+").Select(x => x.Value[0] == '-' ? -1 * int.Parse(x.Value.Substring(1)) : int.Parse(x.Value.Substring(1))).ToList();
                            positions.Add(current, (positions[from].x + values[0], positions[from].y + values[1]));
                        //If we don't know B but know A then just do the reverse
                        } else if(positions.ContainsKey(current)) {
                            List<int> values = Regex.Matches(line, @"[-+]\d+").Select(x => x.Value[0] == '-' ? -1 * int.Parse(x.Value.Substring(1)) : int.Parse(x.Value.Substring(1))).ToList();
                            positions.Add(from, (positions[current].x - values[0], positions[current].y - values[1]));
                        } else {
                            processing.Enqueue(line);
                        }
                    } else {
                        //A is between B and C
                        string first = line.Split(" is between ")[1].Split(" and ")[0];
                        string second = line.Split(" is between ")[1].Split(" and ")[1];
                        //If we know the B and C then A is in the middle of them
                        if(positions.ContainsKey(first) && positions.ContainsKey(second)) {
                            positions.Add(current, (((positions[first].x + positions[second].x) / 2), ((positions[first].y + positions[second].y) / 2)));
                            // Console.WriteLine(current + ", " + positions[current].x.ToString() + ", " + positions[current].y.ToString());
                        //If we know A and B then we know C is B -> A from A
                        } else if(positions.ContainsKey(first) && positions.ContainsKey(current)) {
                            positions.Add(second, ((positions[current].x * 2) - positions[first].x, (positions[current].y * 2) - positions[first].x));
                            //If we know A and C then we know B is C -> A from A
                        } else if(positions.ContainsKey(second) && positions.ContainsKey(current)) {
                            positions.Add(second, ((positions[current].x * 2) - positions[second].x, (positions[current].y * 2) - positions[second].x));
                        } else {
                            processing.Enqueue(line);
                        }
                    }
                }
            }
            

            Console.WriteLine("Part 1: " + positions["SHOVEL"].x.ToString() + "," + positions["SHOVEL"].y.ToString());
            Console.WriteLine("Part 2: " + positions["X"].x.ToString() + "," + positions["X"].y.ToString());
        }
    
    }
}