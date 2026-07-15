using System;
using System.Collections.Generic;
using System.Text;

namespace Learn11.Robot
{
    class Robot
    {
        //static - можно обращаться напрямую через имя класса, не создавая его через new

        private string name;
        private int weight;
        private byte[] coordinates;

        public Robot(string _name, int _weight, byte[] _coordinates) { //Спец.Конструктор 
            setInfo(_name, _weight, _coordinates); 
        }

        public Robot() { } //Конструктор по умолчанию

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
