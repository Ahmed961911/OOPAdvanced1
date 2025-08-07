using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    //1
    public class Range<T> where T :  IComparable<T> , INumber<T>
    {
        public T Maximum { get;  }

        public T Minimum { get; }

     //2-
        public Range(T x, T y)
        {
            if (x.CompareTo(y) == 1)
            {       Maximum = x;
            Minimum = y;
        }
            else {  Maximum = y; Minimum = x; }
        }

     //3-
        public bool IsInRange(T value)
        {
            return value.CompareTo(Minimum) >= 0 && value.CompareTo(Maximum) <= 0;
        }

        //4-
        public T Length()
        {
            return Maximum - Minimum;
        }

    }
}
