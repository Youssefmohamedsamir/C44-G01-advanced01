using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Example01
{
    internal static class Helper<T> where T : IEquatable<T>

    {

        public static int LinerSearch(T[]? Arr, T Value)
        {
            if (Arr is null && Arr?.Length > 0 && Value is null)
            {
                return -1;
            }
            else
            {
                for (int i = 0; i < Arr?.Length; i++)
                {
                    //if (Arr[i] == Value)
                    if (Value.Equals(Arr[i]))
                    
                    {
                        return i;
                    }

                }
                return -1;
            }
        }

        // Generic Method
        // As Generic Type <T> Is Defined On Method Level
        // The Compiler Will Can Automatically Detect The Type Of T Base On The Arguments Passed Parameters

        public static void Swap<T>(ref T X , ref T Y)
        {
            T Temp = X;
             X = Y;
             Y = Temp;

        }
        //Generic Method
   







        //public static void Swap(ref decimal M, ref decimal L)
        //{
        //    decimal Temp = M;
        //    M = L;
        //    L = Temp;

        //}

        //public static void Swap(ref Point M, ref Point L)
        //{
        //    Point Temp = M;
        //    M = L;
        //    L = Temp;

        //}


    }
}
