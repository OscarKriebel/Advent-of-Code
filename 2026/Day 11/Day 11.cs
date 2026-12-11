using System.Data;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace AOC {

    class Program {

        public static void Main(string[] args) {
            List<List<string>> input = File.ReadAllLines(".\\2026\\Day 11\\input.txt").Select(x => x.Split(" ").ToList()).ToList();
            //Part 1, go through the instructions in order and follow the acc value
            long acc = 2026;
            foreach(List<string> line in input) {
                if(line.Count <= 5 ? true : line[7] == "<" ? acc < long.Parse(line[8]) : acc > long.Parse(line[8])) {
                    if(line[2] == "acc") {
                        acc += long.Parse(line[4]);
                    } else {
                        acc = long.Parse(line[2]) - acc;
                    }
                }
            }
            //Part 2, go through instructions in reverse and figure out the values within a range
            List<(long min, long max)> current = new List<(long min, long max)>(){(2026, 2026)};
            input.Reverse();
            foreach(List<string> line in input) {
                List<(long min, long max)> next = [];
                foreach((long min, long max) value in current) {
                    (long min, long max) val = (0, 0);
                    if(line[2] == "acc") {
                        val = (value.min - long.Parse(line[4]), value.max - long.Parse(line[4]));
                    } else {
                        val = (long.Parse(line[2]) - value.max, long.Parse(line[2]) - value.min);
                    }
                    if(line.Count <= 5) {
                        //If just add operation, then readd adjusted range
                        next.Add(val);
                    } else {
                        long comp = long.Parse(line[8]);
                        //If there is an if, then see if new range would fall within the condition
                        if(line[7] == ">") {
                            //If within condition then take all valid values in that range to the condition
                            if(val.max > comp) {
                                next.Add((Math.Max(comp - 1, val.min), val.max));
                            }
                            //If parts of the current range would lie outside of the condition, then take those parts
                            if(comp >= value.min) {
                                next.Add((value.min, Math.Min(value.max, comp)));
                            }
                        } else {
                            if(val.min < comp) {
                                next.Add((val.min, Math.Min(comp - 1, val.max)));
                            }
                            if(comp <= value.max) {
                                next.Add((Math.Max(value.min, comp), value.max));
                            }
                        }
                    }
                }
                //Get merged list of ranges
                current = [];
                next = next.OrderBy(x => x.min).ToList();
                (long min, long max) looking = next[0];
                //For each value in the input, which is sorted by minimum value
                for(int i = 1; i < next.Count; i++) {
                    //If there is overlap, then merge
                    if(looking.min <= next[i].max + 1 && looking.max + 1 >= next[i].min) {
                        looking = (Math.Min(looking.min, next[i].min), Math.Max(looking.max, next[i].max));
                    } else {
                        //Otherwise add current range to the new output and take the non-merged range as current
                        current.Add(looking);
                        looking = next[i];
                    }
                }
                //Add final range looked at
                current.Add(looking);
            }

            Console.WriteLine("Part 1: {0}", acc);
            Console.WriteLine("Part 2: {0}", current.Aggregate((long) 0, (a, b) => a + b.max - b.min + 1));
        }

    }
}