using System;
using System.Collections.Generic;
using System.Text;

namespace Learn11.Robot
{
   class Robot
   {

        private string name;
        private int weight;
        private byte[] coordinates;

        public void setInfo(string _name, int _weight, byte[] _coordinates)
        {
            name = _name;
            weight = _weight;
            coordinates = _coordinates;
        }

        public void writeInfo()
        {
            Console.Write(name + "; Weight: " + weight + " Coordinates: ");
            foreach (byte b in coordinates)
            {
                Console.WriteLine(b);
            }
        }

    }
}
