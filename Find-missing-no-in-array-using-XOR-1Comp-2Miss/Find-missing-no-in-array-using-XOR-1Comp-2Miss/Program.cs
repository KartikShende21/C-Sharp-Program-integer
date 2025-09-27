using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_in_array_using_XOR_1Comp_2Miss
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 3, 4, 5, 6 };
            int[] arr2 = {1,2,4,5,6,7};

            int xorall = 0, xorarr = 0;
            foreach(var num in arr1)
                xorall^=num;
            foreach(var num in arr2)
                xorarr^=num;
            int missing = xorall ^ xorarr;
            Console.WriteLine("Missing no is:"+missing);
        }
    }
}
