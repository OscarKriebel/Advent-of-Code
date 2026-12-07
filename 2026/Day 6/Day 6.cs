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

        public string coordsString() {
            return this.coords.x.ToString() + "," + this.coords.y.ToString();
        }
    }

    class Program {

        public static void Main(string[] args) {
            string[] input = File.ReadAllLines(".\\2026\\Day 6\\input.txt");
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
            //Find the corners, picking one
            int length = (int) Math.Sqrt(lights.Keys.Count());
            List<int> corners = [];
            foreach(Light l in lights.Values) {
                if(l.count() == 2) {
                    corners.Add(l.id);
                }
            }
            int root = corners.First();
            corners.Remove(root);
            //Find the distances from the corner to all other lights
            Dictionary<int, int> rootDistances = BFS(lights, root);
            //Ignore the farthest corner and get the distances for the other lights
            corners.Remove(corners.OrderByDescending(x => rootDistances[x]).First());
            Dictionary<int, int> xRootDistances = BFS(lights, corners.First());
            Dictionary<int, int> yRootDistances = BFS(lights, corners.Last());
            //For each light, using the distances from one corner and its two adjacent corners, its position in the grid can be found
            foreach(Light light in lights.Values) {
                 light.setCoords((int) ((rootDistances[light.id] + xRootDistances[light.id] - length + 1) / 2), (int) ((rootDistances[light.id] + yRootDistances[light.id] - length + 1) / 2));
            }

            //Find transformation for all coords based on provided coords
            //There is definitely a neater way of doing this with matrix transformations but that is not in scope right now
            List<(int id, (int x, int y) coords)> real = [];
            //Add in real coordinates and figure out the difference between two of the points for comparison
            real.Add((1, (47, 30)));
            real.Add((2, (29, 59)));
            real.Add((3, (56, 35)));
            int realX = real[0].coords.x - real[1].coords.x;
            int realY = real[0].coords.y - real[1].coords.y;
            int rootX = lights[real[0].id].coords.x - lights[real[1].id].coords.x;
            int rootY = lights[real[0].id].coords.y - lights[real[1].id].coords.y;
            bool flipped = (Math.Abs(realX) == Math.Abs(rootY));
            int negX = 1;
            int negY = 1;
            if(flipped) {
                if (realX == -1 * rootY) {
                    negX = -1;
                }
                if (realY == -1 * rootX) {
                    negY = -1;
                }
            } else {
                if (realX == -1 * rootX) {
                    negX = -1;
                }
                if (realY == -1 * rootY) {
                    negY = -1;
                }
            }
            int diffX;
            int diffY;
            //Figure out transformation size
            if(flipped) {
                    diffX = real[0].coords.x - (negX * lights[real[0].id].coords.y);
                    diffY = real[0].coords.y - (negY * lights[real[0].id].coords.x);
            } else {
                    diffX = real[0].coords.x - (negX * lights[real[0].id].coords.x);
                    diffY = real[0].coords.y - (negY * lights[real[0].id].coords.y);
            }
            //Apply transformation to all coordinates
            int first = 0;
            foreach(Light light in lights.Values) {
                //Before it is applied, check if it is the middle coordinate for later use
                if(light.coords.x == ((length - 1) / 2) && light.coords.y == ((length - 1) / 2)) {
                    first = light.id;
                }
                int newX;
                int newY;
                if(flipped) {
                    newX = diffX + (negX * light.coords.y);
                    newY = diffY + (negY * light.coords.x);
                } else {
                    newX = diffX + (negX * light.coords.x);
                    newY = diffY + (negY * light.coords.y);
                }
                light.coords.x = newX;
                light.coords.y = newY;
            }

            Console.WriteLine("Part 1: " + first.ToString());
            Console.WriteLine("Part 2: " + lights[2026].coordsString());
        }

        public static Dictionary<int, int> BFS(Dictionary<int, Light> mapping, int start) {
            //Create distance map from a Breadth-first search
            Dictionary<int, int> distances = [];
            //Add starting point and create queue with starting point
            distances.Add(start, 0);
            Queue<int> checking = [];
            checking.Enqueue(start);
            //While there are still more lights to check
            while(checking.Count > 0) {
                //Get next id in queue
                int current = checking.Dequeue();
                //For each light connected to the current id
                foreach(int connection in mapping[current].connections) {
                    //If that light has not been seen, add it to the map as one away from current id and add to queue
                    if(!distances.ContainsKey(connection)) {
                        distances.Add(connection, distances[current] + 1);
                        checking.Enqueue(connection);
                    } else {
                        //If the distance is shorter, then we want to take this as well and recheck
                        //This should never appear since distances of all edges is 1
                        if(distances[connection] > distances[current] + 1) {
                            distances[connection] = distances[current] + 1;
                            checking.Enqueue(connection);
                        }
                    }
                }
            }
            return distances;
        }
    
    }
}