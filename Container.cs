using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01S01
{
    internal class Container<T>
    {
        public T Value { get; set; } 
        public void Add(T value)
        {
            Value = value;
        }
        public T Get()
        {
            return Value;
        }


    }
}
