using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class ReverseArray
    {
        public int X { get; set; }
        public int Y { get; set; }
        public void swap<T>(ArrayList [] Arr )
        {
            int Temp = X;
            Y = X;
            X = Temp;
        }

        public override string ToString()
        {
            return $" X is {X} and Y is {Y}";
        }



    }
}
