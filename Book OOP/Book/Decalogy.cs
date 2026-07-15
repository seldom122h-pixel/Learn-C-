using System;
using System.Collections.Generic;
using System.Text;

namespace Learn11.Book
{
    public class Decalogy : Book {
        public int Toms { get; set; } 

        public void WriteToms(){

            Console.WriteLine("Томов: " + Toms);
        }

    }
}
