using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
        #region Q1


// 1.Create a generic Range < T > class that represents a range of values from a minimum value to a maximum value.
//The range should support basic operations such as checking if a value is within the range and determining the length of the range.
//Requirements:
//●	Create a generic class named Range<T> where T represents the type of values.
//●	Implement a constructor that takes the minimum and maximum values to define the range.
//●	Implement a method IsInRange(T value) that returns true if the given  value is within the range, otherwise false.
//●	Implement a method Length() that returns the length of the range (the difference between the maximum and minimum values).
//●	Note: You can assume that the type T used in the Range<T> class implements the IComparable<T> interface to allow for comparisons.



            var range = new Range<int>(10, 20);
            Console.WriteLine("Is 15 in range? " + range.IsInRange(10));
            Console.WriteLine("Range length: " + range.Length());

            // Range for doubles
            var range2 = new Range<double>(5.5, 10.2);
            Console.WriteLine("Is 7.5 in range? " + range2.IsInRange(5.5));
            Console.WriteLine("Range length: " + range2.Length());
        }

        #endregion

        #region Q2

        // مش عارف
        //ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5 };
        

        #endregion

        #region Q3
        //        4.	implement a custom list called FixedSizeList<T> with a predetermined capacity. This list should not allow more elements than its capacity and should provide clear messages if one tries to exceed it or access invalid indices.
        //Requirements:
        //●	Create a generic class named FixedSizeList<T>.
        //●	Implement a constructor that takes the fixed capacity of the list as a parameter.
        //●	Implement an Add method that adds an element to the list, but throws an exception if the list is already full.
        //●	Implement a Get method that retrieves an element at a specific index in the list but throws an exception for invalid indices.

        FixedSizeList<string> list = new FixedSizeList<string>(3);

        list.Add("A");
        

        Console.WriteLine("Element at index 1: " + list.Get(1));
        #endregion

        #region Q5

            Character analyzer = new Character();

            string input = "Youssef";
            int index = analyzer.FirstNonRepeatedCharIndex("Youssef");

            


	#endregion


    }

}
