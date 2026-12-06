namespace AOC {

    public class Light {
        public int id;
        public List<int> connections = [];
        public (int x, int y) coords;

        public Light(int id) {
            this.id = id;
        }

        public void addConnection(int other) {
            this.connections.Add(other);
        }

        public void removeConnection(int id) {
            for(int i = 0; i < this.count(); i++) {
                if(this.connections[i] == id) {
                    this.connections.Remove(id);
                    break;
                }
            }
        }

        public int count() {
            return this.connections.Count;
        }

        public void setCoords(int x, int y) {
            this.coords = (x, y);
        }
    }

    class Program {

        public static void Main(string[] args) {
            string[] input = File.ReadAllLines(".\\2026\\Day 6\\test.txt");
            //Build connections
            Dictionary<int, Light> lights = [];
            foreach(string line in input) {
                //Get current connection
                int id = int.Parse(line.Split("-")[0]);
                if(!lights.ContainsKey(id)) {
                    lights.Add(id, new Light(id));   
                }
                //For each light it is connected to
                foreach(int other in line.Split("-")[1].Split(",").Select(x => int.Parse(x)).ToArray()) {
                    //Check if that light already exists, if not then create
                    if(!lights.ContainsKey(other)) {
                        lights.Add(other, new Light(other));
                    }
                    //Then add link between the two
                    lights[id].addConnection(other);
                    lights[other].addConnection(id);
                }
            }


            //Find each corner
            //Pick a corner and find its two adjacent corner
            lights[1].setCoords(11,20);
            lights[2].setCoords(10,22);
            lights[3].setCoords(12,20);



            //Make clone of mapping to remove items from to get first answer
            var first = lights.ToDictionary(entry => entry.Key, entry => entry.Value.Clone());
            //Remove lights until one remains which will be at the middle
            while(first.Count() > 1) {
                //Get list of ids to remove
                List<int> removal = [];
                //Find all lights that aren't connected in all 4 directions
                foreach(Light light in first.Values) {
                    if(light.count() < 4) {
                        removal.Add(light.id);
                    }
                }
                //Remove each light and their connection in all other lights
                foreach(int id in removal) {
                    foreach(int other in first[id].connections) {
                        first[other].removeConnection(id);
                    }
                    first.Remove(id);
                }
            }

            Console.WriteLine("Part 1: " + first.Values.First().id.ToString());
            Console.WriteLine("Part 2: ");
        }
    
    }
}