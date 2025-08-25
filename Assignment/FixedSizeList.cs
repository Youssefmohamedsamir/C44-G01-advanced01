using System;

namespace Assignment
{
    public class FixedSizeList<T>
    {
        private T[] items;
        private int count;

        public int Capacity { get; }
        public int Count => count;

        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            items = new T[capacity];
            count = 0;
        }

        public bool Add(T item)
        {
            if (count >= Capacity)
            {
                Console.WriteLine("  Cannot add elements.");
                return false; 
            }

            items[count] = item;
            count++;
            return true;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine(" Returning default value.");
                return default(T); 
            }

            return items[index];
        }
    }
}
