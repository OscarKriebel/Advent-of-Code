using System.Numerics;

namespace AOC {

    class Program {
        public class Item {
            public int id;
            public int count;

            public Item(int id) {
                this.id = id;
                this.count = 1;
            }

            public void counted() {
                count++;
            }

            public String toString() {
                return this.id.ToString() + ": " + this.count.ToString();
            }
        }

        public static void Main(string[] args) {
            String[] input = File.ReadAllLines(".\\2026\\Day 1\\input.txt");
            Dictionary<Int32, Item> values = new Dictionary<int, Item>();


            foreach (String line in input) {
                //Console.WriteLine(line);
                int current = Int32.Parse(line);
                if(values.ContainsKey(current)) {
                    values[current].counted();
                } else {
                    values.Add(current, new Item(current));
                }
            }

            Console.WriteLine("Part 1: " + values.Values.OrderByDescending(x => x.count).Take(3).Select<Item, Int32>(x => x.id).Aggregate(1, (a,b) => a * b).ToString());
            Console.WriteLine("Part 2: " + values.Values.OrderBy(x => x.count).Take(3).Select<Item, Int32>(x => x.id).Aggregate(1, (a,b) => a * b).ToString());
        }
    }
}