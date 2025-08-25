using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class Range<T> 
    {
        public T Min { get; private set; }
        public T Max { get; private set; }

        public Range(T min, T max)
        {
         
            Min = min;
            Max = max;
        }


        public bool IsInRange(T value)
        {
            if (value.Equals(Min))
            {
                return false;
            }
            else if (value.Equals(Max))
            {
                return false;
            }
            else
            {
                return true;
            }

        }
                public decimal Length()
                {
                    return (dynamic)Max - (dynamic)Min;
                }


      
    }
}
