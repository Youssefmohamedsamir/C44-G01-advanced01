using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class Character
    {
        public static int FirstNonRepeatedCharIndex(string str)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in str)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            for (int i = 0; i < str.Length; i++)
            {
                if (freq[str[i]] == 1)
                    return i;
            }

           
            return -1;
        }

       

}
}
