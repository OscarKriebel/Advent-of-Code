using System.ComponentModel;
using System.Numerics;

namespace AOC {

    class Program {

        public static void Main(string[] args) {
            string[] input = File.ReadAllLines(".\\2026\\Day 4\\input.txt");

            Console.WriteLine("Part 1: " + input.Aggregate(0, (a,b) => a + getBarcode(b)).ToString());
            Console.WriteLine("Part 2: " + getBarcode(input.Aggregate("", (a,b) => a + b)).ToString());
        }

        public static int getBarcode(string barcode) {
            //For each possible size of barcode
            for(int size = 1; size <= barcode.Length; size++) {
                char[] current = barcode.Substring(0, size).ToCharArray();
                Boolean working = true;
                //For each partition in the whole barcode based on the selected barcode
                for(int partition = 0; partition < Math.Ceiling(Convert.ToDecimal(barcode.Length) / Convert.ToDecimal(size)) && working; partition++) {
                    //For each part of the current selected barcode
                    for(int a = 0; a < current.Length; a++) {
                        //Not outside of index range and the current barcode value isn't a wild card
                        if(((size * partition) + a < barcode.Length) && !(barcode[(size * partition) + a] == '?')) {
                            //If the current matches or is a wild card, it should match with whatever the current partition in the barcode is
                            if (current[a] == '?' || current[a] == barcode[(size * partition) + a]) {
                                current[a] = barcode[(size * partition) + a];
                            } else {
                                working = false;
                            }
                        }
                    }
                }
                //If worked all the way through, then good
                if(working) {
                    return size;
                }
            }
            //Error value
            return -1;
        }
    
    }
}