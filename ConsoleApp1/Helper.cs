using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Helper<T>
    {
        public static void  swap(ref T x, ref T Y)
        {
            T temp = x;
            x = Y;
            Y = temp;
        }

        public static void BubbleSort(int[] Array)
        {
            bool swapped;
            if (Array is not null)
            {
                for (int i = 0; i < Array.Length; i++)
                {
                    swapped=false;
                    for(int j = 0;j < Array.Length-i-1; j++)
                    {
                        if (Array[j]> Array[j + 1])
                        {
                            Helper<int>.swap(ref Array[j], ref Array[j + 1]);
                            swapped=true;
                        }
                    }
                    if (!swapped)
                        break;
                }
            }
        }
    }
}
