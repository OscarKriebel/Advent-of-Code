using System.Text.RegularExpressions;

namespace AOC {

    class Program {

        class Equation {
            public Dictionary<string, double> variables;
            public (double x, double y) vector;

            public Equation(Dictionary<string, double> variables, (double x, double y) vector) {
                this.variables = variables;
                this.vector = vector;
            }

            public Equation(Dictionary<string, double> variables, List<double> vector) {
                this.variables = variables;
                this.vector = (vector[0], vector[1]);
            }

            public void addEquation(Equation other, double scalar) {
                //Add another equation to this with multiplying the other equation by a scalar
                foreach(string otherKey in other.variables.Keys) {
                    if(this.variables.ContainsKey(otherKey)) {
                        this.variables[otherKey] += other.variables[otherKey] * scalar;
                    } else {
                        this.variables.Add(otherKey, other.variables[otherKey] * scalar);
                    }
                }
                this.vector.x += other.vector.x * scalar;
                this.vector.y += other.vector.y * scalar;
                this.cleanUp();
            }

            public void multiply(double scalar) {
                //Multiply all magnitudes and the vector
                if(scalar != 1) {
                    foreach(string key in this.variables.Keys) {
                        this.variables[key] *= scalar;
                    }
                    this.vector.x *= scalar;
                    this.vector.y *= scalar;
                }
            }

            public void cleanUp() {
                //Remove any 0 magnitude values
                foreach(string key in this.variables.Keys) {
                    if(this.variables[key] == 0) {
                        this.variables.Remove(key);
                    }
                }
            }

            public string toString() {
                string output = "";
                foreach(string key in this.variables.Keys) {
                    output += this.variables[key].ToString() + " * " + key + " + ";
                }
                return output.Substring(0, output.Length - 2) + "= (" + this.vector.x.ToString() + "," + this.vector.y.ToString() + ")";
            }
        }

        public static void Main(string[] args) {
            List<string> input = File.ReadAllLines(".\\2026\\Day 7\\other.txt").ToList();
            List<Equation> equations = [];
            //Parse each line into an equation/matrix
            foreach(string line in input) {
                // Console.WriteLine(line);
                Dictionary<string, double> values = [];
                if(line.Contains(" is at ")) {
                    values.Add(line.Split(" is at ")[0], 1);
                    equations.Add(new Equation(values, line.Split(" is at ")[1].Split(",").Select(x => double.Parse(x)).ToList()));
                } else if(line.Contains(" from ")) {
                    values.Add(line.Split(" is ")[0], 1);
                    values.Add(line.Split(" from ")[1], -1);
                    equations.Add(new Equation(values, line.Split(" ")[2].Split(",").Select(x => x.StartsWith("-") ? -1 * double.Parse(x.Substring(1)) : double.Parse(x.Substring(1))).ToList()));
                } else {
                    values.Add(line.Split(" ")[0], 2);
                    values.Add(line.Split(" ")[3], -1);
                    values.Add(line.Split(" ")[5], -1);
                    equations.Add(new Equation(values, (0, 0)));
                }
            }

            // for(int i = 0; i < equations.Count; i++) {
            //     Console.WriteLine(input[i] + " --- " + equations[i].toString());
            // }
            //Simplify all equations following Gaussian Elimination
            List<string> done = [];
            for(int i = 0; i < equations.Count - 1; i++) {
                //For the current equation, pick the first value that hasn't been seen
                Equation current = equations[i];
                string checking = "";
                //Find that value and set its magnitude to 1
                foreach(string key in equations[i].variables.Keys) {
                    if(!done.Contains(key)) {
                        done.Add(key);
                        checking = key;
                        equations[i].multiply(1 / equations[i].variables[key]);
                    }
                }
                //If we have a new value
                if(checking != "") {
                    //In each following equation, remove the value from the equation
                    for(int j = i + 1; j < equations.Count; j++) {
                        if(equations[j].variables.ContainsKey(checking)) {
                            equations[j].addEquation(equations[i], -1 * equations[j].variables[checking]);
                        }
                    }
                }
            }

            // Console.WriteLine("\n\n");
            for(int i = 0; i < equations.Count; i++) {
                Console.WriteLine(input[i] + " --- " + equations[i].toString());
            }
            // Console.WriteLine("\n\n");
            //Parse the equations, adding found values into a map and solving each equation from there
            Queue<Equation> processing = new Queue<Equation>(equations);
            Dictionary<string, (double x, double y)> positions = [];
            int count = 0;
            while(count < 1000000 && processing.Count > 0) {
                count++;
                Equation current = processing.Dequeue();
                int found = current.variables.Keys.Count;
                string notFound = "";
                foreach(string key in current.variables.Keys) {
                    if(positions.ContainsKey(key)) {
                        found--;
                    } else {
                        notFound = key;
                    }
                }
                // Console.WriteLine(current.toString() + ": " + found.ToString());
                if(found == 1) {
                    (double x, double y) vector = current.vector;
                    foreach(string key in current.variables.Keys) {
                        if(key != notFound) {
                            vector.x -= current.variables[key] * positions[key].x;
                            vector.y -= current.variables[key] * positions[key].y;
                        }
                    }
                    vector.x /= current.variables[notFound];
                    vector.y /= current.variables[notFound];
                    positions.Add(notFound, vector);
                } else if(found > 1) {
                    processing.Enqueue(current);
                }
            }

            Console.WriteLine("Part 1: " + positions["SHOVEL"].x.ToString() + "," + positions["SHOVEL"].y.ToString());
            Console.WriteLine("Part 2: " + positions["X"].x.ToString() + "," + positions["X"].y.ToString());

            //Old Part 1
            // Queue<string> processing = [];
            // Dictionary<string, (int x, int y)> positions = [];
            // foreach(string line in input) {
            //     if(line.Contains(" is at ")) {
            //         List<int> coords = Regex.Matches(line, @"\d+").Select(x => int.Parse(x.Value)).ToList();
            //         positions.Add(line.Split(" is at ")[0], (coords[0], coords[1]));
            //     } else {
            //         processing.Enqueue(line);
            //     }
            // }
            // int count = 0;
            // while(processing.Count > 0 && count < 100000) {
            //     count += 1;
            //     Console.WriteLine(processing.Count.ToString());
            //     string line = processing.Dequeue();
            //     string current = line.Split(" is ")[0];
            //     //A is distance from B
            //     if(!positions.ContainsKey(current)) {
            //         if(line.Contains(" from ")) {
            //             string from = line.Split(" is ")[1].Split(" from ")[1];
            //             //If we don't know A but know B then just do distance from A to B
            //             if(positions.ContainsKey(from)) {
            //                 List<int> values = Regex.Matches(line, @"[-+]\d+").Select(x => x.Value[0] == '-' ? -1 * int.Parse(x.Value.Substring(1)) : int.Parse(x.Value.Substring(1))).ToList();
            //                 positions.Add(current, (positions[from].x + values[0], positions[from].y + values[1]));
            //             //If we don't know B but know A then just do the reverse
            //             } else if(positions.ContainsKey(current)) {
            //                 List<int> values = Regex.Matches(line, @"[-+]\d+").Select(x => x.Value[0] == '-' ? -1 * int.Parse(x.Value.Substring(1)) : int.Parse(x.Value.Substring(1))).ToList();
            //                 positions.Add(from, (positions[current].x - values[0], positions[current].y - values[1]));
            //             } else {
            //                 processing.Enqueue(line);
            //             }
            //         } else {
            //             //A is between B and C
            //             string first = line.Split(" is between ")[1].Split(" and ")[0];
            //             string second = line.Split(" is between ")[1].Split(" and ")[1];
            //             //If we know the B and C then A is in the middle of them
            //             if(positions.ContainsKey(first) && positions.ContainsKey(second)) {
            //                 positions.Add(current, (((positions[first].x + positions[second].x) / 2), ((positions[first].y + positions[second].y) / 2)));
            //                 // Console.WriteLine(current + ", " + positions[current].x.ToString() + ", " + positions[current].y.ToString());
            //             //If we know A and B then we know C is B -> A from A
            //             } else if(positions.ContainsKey(first) && positions.ContainsKey(current)) {
            //                 positions.Add(second, ((positions[current].x * 2) - positions[first].x, (positions[current].y * 2) - positions[first].x));
            //                 //If we know A and C then we know B is C -> A from A
            //             } else if(positions.ContainsKey(second) && positions.ContainsKey(current)) {
            //                 positions.Add(second, ((positions[current].x * 2) - positions[second].x, (positions[current].y * 2) - positions[second].x));
            //             } else {
            //                 processing.Enqueue(line);
            //             }
            //         }
            //     }
            // }
            

            // Console.WriteLine("Part 1: " + positions["SHOVEL"].x.ToString() + "," + positions["SHOVEL"].y.ToString());
            // Console.WriteLine("Part 2: " + positions["X"].x.ToString() + "," + positions["X"].y.ToString());
        }
    
    }
}