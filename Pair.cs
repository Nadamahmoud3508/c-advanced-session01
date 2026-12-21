using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01S01
{
    internal class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public Pair(TKey first, TValue second)
        {
            Key = first;
            Value = second;
        }
        public void Display()
        {
            Console.WriteLine("Key: " + Key);
            Console.WriteLine("Value: " + Value);
        }


    }
}

