namespace AOC {

    class Program {

        public class Calc {
            public int value = 0;
            public List<(int type, int first, int second)> operation = [];

            public Calc(string[] input) {
                //Parse each input to tuplet
                foreach(string oper in input) {
                    if(oper == "bksp") {
                        operation.Add((6, 0, 0));
                    } else if(oper == "oct") {
                        operation.Add((5, 0, 0));
                    } else if(oper.Contains("->")) {
                        operation.Add((4, int.Parse(oper.Split("->")[0]), int.Parse(oper.Split("->")[1])));
                    } else if(oper.StartsWith("/")) {
                        operation.Add((3, int.Parse(oper.Substring(1)), 0));
                    } else if(oper.StartsWith("*")) {
                        operation.Add((2, int.Parse(oper.Substring(1)), 0));
                    } else {
                        operation.Add((1, int.Parse(oper), 0));
                    }
                }
            }

            public void one((int type, int first, int second) oper) {
                if(this.value < 1000) {
                    this.value = this.value * 10 + oper.first;
                }
            }

            public void two((int type, int first, int second) oper) {
                int val = this.value * oper.first;
                if(val < 10000) {
                    this.value = val;
                }
            }

            public void three((int type, int first, int second) oper) {
                int val = decimal.ToInt32(Math.Floor(Convert.ToDecimal(this.value) / Convert.ToDecimal(oper.first)));
                if(val < 10000) {
                    this.value = val;
                }
            }
            
            public void four((int type, int first, int second) oper) {
                this.value = int.Parse(this.value.ToString().Replace(oper.first.ToString(), oper.second.ToString()));
            }

            public void five((int type, int first, int second) oper) {
                int val = int.Parse(Convert.ToString(this.value, 8));
                if(val < 10000) {
                    this.value = val;
                }
            }

            public void six((int type, int first, int second) oper) {
                if(this.value < 10) {
                    this.value = 0;
                } else {
                    this.three((3, 10, 0));
                }
            }

            //Sequence of commands from starting point
            public int calculate(List<int> commands) {
                this.value = 0;
                foreach(int command in commands) {
                    switch(operation[command].type) {
                        case 1:
                            this.one(operation[command]);
                            break;
                        case 2:
                            this.two(operation[command]);
                            break;
                        case 3:
                            this.three(operation[command]);
                            break;
                        case 4:
                            this.four(operation[command]);
                            break;
                        case 5:
                            this.five(operation[command]);
                            break;
                        case 6:
                            this.six(operation[command]);
                            break;
                    }
                }
                return this.value;
            }

            //Single operation calculation
            public int calculate(int command, int start) {
                this.value = start;
                switch(operation[command].type) {
                    case 1:
                        this.one(operation[command]);
                        break;
                    case 2:
                        this.two(operation[command]);
                        break;
                    case 3:
                        this.three(operation[command]);
                        break;
                    case 4:
                        this.four(operation[command]);
                        break;
                    case 5:
                        this.five(operation[command]);
                        break;
                    case 6:
                        this.six(operation[command]);
                        break;
                }
                return this.value;
            }

            public string toString() {
                string output = value.ToString() + ":\n";
                foreach((int type, int first, int second) oper in operation) {
                    output += oper.type.ToString() + ", " + oper.first.ToString() + ", " + oper.second.ToString() + "\n";
                }
                return output;
            }
        } 
        public static void Main(string[] args) {
            string[] input = File.ReadAllLines(".\\2026\\Day 5\\input.txt")[0].Replace("[", "").Replace("]", "").Split(" ");
            Calc calculator = new Calc(input);
            List<int> operations = Enumerable.Range(0, input.Length).ToList();

            //Part 1 - Get each combination of 3 operations (using index of operation) and get set of all values returned
            HashSet<int> values = [];
            foreach(List<int> combo in getCombinations(operations, 3)) {
                values.Add(calculator.calculate(combo));
            }

            //Part 2 - Keep track of all values that can be gotten, then for each operation that hasn't been calculated, see what it outputs
            //Runs until no more changes are made
            Dictionary<(int oper, int input), int> mapping = [];
            //Initial values from starting point
            foreach(int command in operations) {
                mapping.Add((command, 0), calculator.calculate(command, 0));
            }
            bool finished = false;
            while(!finished) {
                finished = true;
                //For each operation
                foreach(int command in operations) {
                    //Check each possible value that can be reach
                    foreach(int value in mapping.Values.ToHashSet()) {
                        //If we have checked what the command leads to from the possible value
                        if(!mapping.ContainsKey((command, value))) {
                            //Calculate new value then we might have new values to check to continue loop
                            if(mapping.Values.Contains(calculator.calculate(command, value))) {
                                finished = false;
                            }
                            mapping.Add((command, value), calculator.calculate(command, value));
                        }
                    }
                }
            }

            Console.WriteLine("Part 1: " + values.Aggregate(0, (a, b) => a + b));
            Console.WriteLine("Part 2: " + mapping.Values.ToHashSet().ToList().Aggregate<int, long>(0, (a, b) => a + (long) b).ToString());
        }

        public static List<List<int>> getCombinations(List<int> values, int times) {
            //Initial set of values in their own lists
            List<List<int>> output = values.Select<int, List<int>>(x => [x]).ToList();
            
            //For the number of combinations wanted
            for(int i = 1; i < times; i++) {
                List<List<int>> newoutput = [];
                //For each current combinations
                foreach(List<int> combo in output) {
                    //Create a new list that is the combination and one of the values provided
                    foreach(int value in values) {
                        newoutput.Add(combo.Concat([value]).ToList());
                    }
                }
                output = newoutput;
            }

            return output;
        }
    
    }
}